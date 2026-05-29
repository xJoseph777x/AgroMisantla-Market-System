import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/auth_provider.dart';
import '../../providers/chat_provider.dart';
import '../../models/chat_models.dart';
import '../../widgets/report_dialog.dart';

class ChatScreen extends StatefulWidget {
  final int otroUsuarioId;
  final String otroUsuarioNombre;
  final int otroUsuarioRol;

  const ChatScreen({
    Key? key,
    required this.otroUsuarioId,
    required this.otroUsuarioNombre,
    required this.otroUsuarioRol,
  }) : super(key: key);

  @override
  State<ChatScreen> createState() => _ChatScreenState();
}

class _ChatScreenState extends State<ChatScreen> {
  final TextEditingController _mensajeController = TextEditingController();
  final ScrollController _scrollController = ScrollController();
  int _previousMessageCount = 0;

  @override
  void initState() {
    super.initState();
    print('🔧 ChatScreen.initState()');
    print('   - otroUsuarioId: ${widget.otroUsuarioId}');
    print('   - otroUsuarioNombre: ${widget.otroUsuarioNombre}');

    // Limpiar datos anteriores
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);
    chatProvider.mensajesActuales.clear();

    _cargarConversacion();
  }

  @override
  void dispose() {
    _mensajeController.dispose();
    _scrollController.dispose();
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);
    chatProvider.clearConversacionActual();
    super.dispose();
  }

  Future<void> _cargarConversacion() async {
    print('📥 _cargarConversacion() iniciado');
    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);

    print('👤 authProvider.userId: ${authProvider.userId}');

    if (authProvider.userId != null) {
      print('🔄 Llamando loadConversacionCon(${authProvider.userId}, ${widget.otroUsuarioId})');
      try {
        await chatProvider.loadConversacionCon(
          authProvider.userId!,
          widget.otroUsuarioId,
          widget.otroUsuarioNombre,
        );
        print('✅ loadConversacionCon() completado');
        print('📝 Mensajes cargados: ${chatProvider.mensajesActuales.length}');
        _previousMessageCount = chatProvider.mensajesActuales.length;
        _scrollToBottom();
      } catch (e) {
        print('❌ Error en loadConversacionCon(): $e');
      }
    } else {
      print('❌ userId es null');
    }
  }

  void _scrollToBottom() {
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (_scrollController.hasClients) {
        _scrollController.animateTo(
          _scrollController.position.maxScrollExtent,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeOut,
        );
      }
    });
  }

  Future<void> _enviarMensaje() async {
    final mensaje = _mensajeController.text.trim();
    if (mensaje.isEmpty) return;

    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);

    _mensajeController.clear();

    final exito = await chatProvider.enviarMensaje(
      authProvider.userId!,
      widget.otroUsuarioId,
      mensaje,
    );

    if (exito) {
      _scrollToBottom();
    } else {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(chatProvider.errorMessage ?? 'Error al enviar mensaje'),
          backgroundColor: Colors.red,
        ),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final chatProvider = Provider.of<ChatProvider>(context);

    // Detectar nuevos mensajes y hacer scroll
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (chatProvider.mensajesActuales.length > _previousMessageCount) {
        _previousMessageCount = chatProvider.mensajesActuales.length;
        _scrollToBottom();
      }
    });

    return Scaffold(
      appBar: AppBar(
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              widget.otroUsuarioNombre,
              style: const TextStyle(fontSize: 16),
            ),
            if (chatProvider.chatService.isConnected)
              const Text(
                'Tu estas en línea',
                style: TextStyle(fontSize: 11, color: Colors.green),
              )
            else
              const Text(
                'Desconectado',
                style: TextStyle(fontSize: 11, color: Colors.red),
              ),
          ],
        ),
        centerTitle: false,
        leading: IconButton(
          icon: const Icon(Icons.arrow_back),
          onPressed: () => Navigator.pop(context),
        ),
        actions: [
          IconButton(
            icon: const Icon(Icons.flag),
            tooltip: 'Reportar usuario',
            onPressed: () {
              showDialog(
                context: context,
                builder: (context) => ReportDialog(
                  vendedorId: widget.otroUsuarioId,
                  vendedorNombre: widget.otroUsuarioNombre,
                  esVendedor: widget.otroUsuarioRol == 2,
                ),
              );
            },
          ),
        ],
      ),
      body: Column(
        children: [
          // Lista de mensajes
          Expanded(
            child: _buildMensajesList(chatProvider),
          ),
          // Input de mensaje
          _buildMessageInput(),
        ],
      ),
    );
  }

  Widget _buildMensajesList(ChatProvider chatProvider) {
    if (chatProvider.isLoading) {
      return const Center(
        child: CircularProgressIndicator(),
      );
    }

    if (chatProvider.mensajesActuales.isEmpty) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(
              Icons.chat_bubble_outline,
              size: 60,
              color: Colors.grey[400],
            ),
            const SizedBox(height: 16),
            Text(
              'No hay mensajes aún',
              style: TextStyle(
                fontSize: 16,
                color: Colors.grey[600],
              ),
            ),
            const SizedBox(height: 8),
            Text(
              'Envía un mensaje para comenzar la conversación',
              style: TextStyle(
                fontSize: 14,
                color: Colors.grey[500],
              ),
            ),
          ],
        ),
      );
    }

    return ListView.builder(
      controller: _scrollController,
      padding: const EdgeInsets.all(16),
      itemCount: chatProvider.mensajesActuales.length,
      itemBuilder: (context, index) {
        // Validación adicional
        if (index >= chatProvider.mensajesActuales.length) {
          print('⚠️ Index $index out of bounds');
          return const SizedBox.shrink();
        }

        final mensaje = chatProvider.mensajesActuales[index];
        final authProvider = Provider.of<AuthProvider>(context, listen: false);
        final esMensajePropio = mensaje.remitenteId == authProvider.userId;

        return _buildMensajeBubble(mensaje, esMensajePropio);
      },
    );
  }

  Widget _buildMensajeBubble(Mensaje mensaje, bool esPropio) {
    return Align(
      alignment: esPropio ? Alignment.centerRight : Alignment.centerLeft,
      child: Container(
        margin: const EdgeInsets.only(bottom: 12),
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
        constraints: BoxConstraints(
          maxWidth: MediaQuery.of(context).size.width * 0.75,
        ),
        decoration: BoxDecoration(
          color: esPropio ? Colors.blue : Colors.grey[200],
          borderRadius: BorderRadius.circular(16),
        ),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.end,
          children: [
            Text(
              mensaje.contenido,
              style: TextStyle(
                fontSize: 14,
                color: esPropio ? Colors.white : Colors.black87,
              ),
            ),
            const SizedBox(height: 4),
            Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                Text(
                  mensaje.exactTime,
                  style: TextStyle(
                    fontSize: 10,
                    color: esPropio ? Colors.white70 : Colors.grey[600],
                  ),
                ),
                if (esPropio) ...[
                  const SizedBox(width: 4),
                  Icon(
                    mensaje.leido ? Icons.done_all : Icons.done,
                    size: 14,
                    color: mensaje.leido ? Colors.blue[100] : Colors.white70,
                  ),
                ],
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildMessageInput() {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
      decoration: BoxDecoration(
        color: Colors.white,
        border: Border(
          top: BorderSide(
            color: Colors.grey[200]!,
            width: 1,
          ),
        ),
      ),
      child: Row(
        children: [
          Expanded(
            child: TextField(
              controller: _mensajeController,
              decoration: InputDecoration(
                hintText: 'Escribe un mensaje...',
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(24),
                  borderSide: BorderSide.none,
                ),
                filled: true,
                fillColor: Colors.grey[100],
                contentPadding: const EdgeInsets.symmetric(
                  horizontal: 16,
                  vertical: 10,
                ),
              ),
              maxLines: null,
              textCapitalization: TextCapitalization.sentences,
            ),
          ),
          const SizedBox(width: 8),
          Consumer<ChatProvider>(
            builder: (context, chatProvider, child) {
              return CircleAvatar(
                backgroundColor: Colors.blue,
                child: IconButton(
                  icon: Icon(
                    chatProvider.isSending ? Icons.hourglass_empty : Icons.send,
                    color: Colors.white,
                    size: 18,
                  ),
                  onPressed: chatProvider.isSending ? null : _enviarMensaje,
                ),
              );
            },
          ),
        ],
      ),
    );
  }
}