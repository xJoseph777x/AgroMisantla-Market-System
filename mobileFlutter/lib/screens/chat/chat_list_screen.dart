import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/auth_provider.dart';
import '../../providers/chat_provider.dart';
import '../../models/chat_models.dart';
import 'chat_screen.dart';

class ChatListScreen extends StatefulWidget {
  const ChatListScreen({Key? key}) : super(key: key);

  @override
  State<ChatListScreen> createState() => _ChatListScreenState();
}

class _ChatListScreenState extends State<ChatListScreen> {
  int? _lastUserId;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();

    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final currentUserId = authProvider.userId;

    print('🔄 didChangeDependencies() - userId: $currentUserId, lastUserId: $_lastUserId');

    // Solo cargar si el usuario cambió
    if (currentUserId != null && currentUserId != _lastUserId) {
      print('👤 Usuario cambió, cargando conversaciones...');
      _lastUserId = currentUserId;
      _cargarConversaciones();
    }
  }

  Future<void> _cargarConversaciones() async {
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);

    print('🔌 Llamando a init()...');
    await chatProvider.init(_lastUserId!);
    print('✅ init() completado');
  }

  Future<void> _refreshConversaciones() async {
    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);

    if (authProvider.userId != null) {
      await chatProvider.loadConversaciones(authProvider.userId!);
      await chatProvider.loadMensajesNoLeidos(authProvider.userId!);
    }
  }

  @override
  Widget build(BuildContext context) {
    final chatProvider = Provider.of<ChatProvider>(context);
    final authProvider = Provider.of<AuthProvider>(context);

    return Scaffold(
      appBar: AppBar(
        title: const Text('Mensajes'),
        centerTitle: true,
        actions: [
          Container(
            margin: const EdgeInsets.only(right: 16),
            child: Row(
              children: [
                Icon(
                  chatProvider.chatService.isConnected
                      ? Icons.wifi
                      : Icons.wifi_off,
                  size: 18,
                  color: chatProvider.chatService.isConnected
                      ? Colors.green
                      : Colors.red,
                ),
                const SizedBox(width: 4),
                Text(
                  chatProvider.chatService.isConnected ? 'Conectado' : 'Desconectado',
                  style: TextStyle(
                    fontSize: 12,
                    color: chatProvider.chatService.isConnected
                        ? Colors.green
                        : Colors.red,
                  ),
                ),
              ],
            ),
          ),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: _refreshConversaciones,
        child: _buildBody(chatProvider, authProvider.userId ?? 0),
      ),
    );
  }

  Widget _buildBody(ChatProvider chatProvider, int usuarioId) {
    if (chatProvider.isLoading) {
      return const Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            CircularProgressIndicator(),
            SizedBox(height: 16),
            Text('Cargando conversaciones...'),
          ],
        ),
      );
    }

    if (chatProvider.conversaciones.isEmpty) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(
              Icons.chat_bubble_outline,
              size: 80,
              color: Colors.grey[400],
            ),
            const SizedBox(height: 16),
            Text(
              'No hay mensajes',
              style: TextStyle(
                fontSize: 18,
                color: Colors.grey[600],
              ),
            ),
            const SizedBox(height: 8),
            Text(
              'Cuando contactes a un vendedor,\naparecerán tus conversaciones aquí',
              textAlign: TextAlign.center,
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
      padding: const EdgeInsets.symmetric(vertical: 8),
      itemCount: chatProvider.conversaciones.length,
      itemBuilder: (context, index) {
        if (index >= chatProvider.conversaciones.length) {
          return const SizedBox.shrink();
        }

        final conversacion = chatProvider.conversaciones[index];
        return _buildConversacionTile(
          conversacion,
          usuarioId,
          chatProvider,
        );
      },
    );
  }

  Widget _buildConversacionTile(
      Conversacion conversacion,
      int usuarioId,
      ChatProvider chatProvider,
      ) {
    // Validar que la conversación tenga datos válidos
    if (conversacion.otroUsuarioNombre.isEmpty) {
      print('⚠️ Conversación con nombre vacío');
      return const SizedBox.shrink();
    }

    return InkWell(
      onTap: () {
        Navigator.push(
          context,
          MaterialPageRoute(
            builder: (_) => ChatScreen(
              otroUsuarioId: conversacion.otroUsuarioId,
              otroUsuarioNombre: conversacion.otroUsuarioNombre,
              otroUsuarioRol: conversacion.otroUsuarioRol,
            ),
          ),
        ).then((_) {
          _refreshConversaciones();
        });
      },
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
        decoration: BoxDecoration(
          border: Border(
            bottom: BorderSide(
              color: Colors.grey[200]!,
              width: 1,
            ),
          ),
        ),
        child: Row(
          children: [
            CircleAvatar(
              radius: 28,
              backgroundColor: Color(0xFF2FA084),
              child: Text(
                _getInitials(conversacion.otroUsuarioNombre),
                style: const TextStyle(
                  fontWeight: FontWeight.bold,
                  fontSize: 16,
                ),
              ),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      Expanded(
                        child: Text(
                          conversacion.otroUsuarioNombre,
                          style: const TextStyle(
                            fontWeight: FontWeight.bold,
                            fontSize: 16,
                          ),
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                      const SizedBox(width: 8),
                      Text(
                        conversacion.formattedLastTime,
                        style: TextStyle(
                          fontSize: 11,
                          color: Colors.grey[500],
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 4),
                  Row(
                    children: [
                      Expanded(
                        child: Text(
                          conversacion.ultimoMensaje,
                          style: TextStyle(
                            fontSize: 13,
                            color: conversacion.noLeidos > 0
                                ? Colors.black
                                : Colors.grey[600],
                            fontWeight: conversacion.noLeidos > 0
                                ? FontWeight.w500
                                : FontWeight.normal,
                          ),
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                      if (conversacion.noLeidos > 0) ...[
                        const SizedBox(width: 8),
                        Container(
                          padding: const EdgeInsets.all(4),
                          decoration: const BoxDecoration(
                            color: Colors.blue,
                            shape: BoxShape.circle,
                          ),
                          constraints: const BoxConstraints(
                            minWidth: 20,
                            minHeight: 20,
                          ),
                          child: Text(
                            '${conversacion.noLeidos}',
                            style: const TextStyle(
                              color: Colors.white,
                              fontSize: 10,
                              fontWeight: FontWeight.bold,
                            ),
                            textAlign: TextAlign.center,
                          ),
                        ),
                      ],
                    ],
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  String _getInitials(String nombre) {
    if (nombre.isEmpty) return '?';

    final partes = nombre.trim().split(' ');
    if (partes.isEmpty) return '?';
    if (partes.length == 1) {
      return partes[0].isEmpty ? '?' : partes[0][0].toUpperCase();
    }

    final first = partes[0].isEmpty ? '?' : partes[0][0].toUpperCase();
    final second = partes[1].isEmpty ? '?' : partes[1][0].toUpperCase();
    return '$first$second';
  }
}