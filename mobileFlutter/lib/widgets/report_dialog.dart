import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../providers/auth_provider.dart';
import '../providers/chat_provider.dart';

class ReportDialog extends StatefulWidget {
  final int vendedorId;        // ID del otro usuario (vendedor o cliente)
  final String vendedorNombre; // Nombre del otro usuario
  final bool esVendedor;       // true = el otro es vendedor, false = el otro es cliente

  const ReportDialog({
    Key? key,
    required this.vendedorId,
    required this.vendedorNombre,
    this.esVendedor = false,
  }) : super(key: key);

  @override
  State<ReportDialog> createState() => _ReportDialogState();
}

class _ReportDialogState extends State<ReportDialog> {
  final TextEditingController _motivoController = TextEditingController();
  final TextEditingController _descripcionController = TextEditingController();
  bool _isLoading = false;

  @override
  void dispose() {
    _motivoController.dispose();
    _descripcionController.dispose();
    super.dispose();
  }

  Future<void> _enviarReporte() async {
    if (_motivoController.text.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('El motivo es obligatorio')),
      );
      return;
    }

    setState(() => _isLoading = true);

    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final chatProvider = Provider.of<ChatProvider>(context, listen: false);
    final motivo = _motivoController.text;
    final descripcion = _descripcionController.text.isEmpty
        ? null
        : _descripcionController.text;

    bool exito;

    if (widget.esVendedor) {
      // Cliente reporta a vendedor — endpoint existente
      exito = await chatProvider.chatService.crearReporte(
        widget.vendedorId,
        authProvider.userId!,
        motivo,
        descripcion,
      );
    } else {
      // Vendedor reporta a cliente — endpoint nuevo
      exito = await chatProvider.chatService.crearReporteCliente(
        widget.vendedorId,   // clienteId
        authProvider.userId!, // reportadoPorId (el vendedor logueado)
        motivo,
        descripcion,
      );
    }

    setState(() => _isLoading = false);

    if (mounted) {
      Navigator.pop(context);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(
            exito ? 'Reporte enviado exitosamente' : 'Error al crear el reporte',
          ),
          backgroundColor: exito ? Colors.green : Colors.red,
        ),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: const Text('Reportar usuario'),
      content: SingleChildScrollView(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Reportando a: ${widget.vendedorNombre}',
              style: const TextStyle(fontSize: 12, color: Colors.grey),
            ),
            const SizedBox(height: 16),
            TextField(
              controller: _motivoController,
              decoration: InputDecoration(
                labelText: 'Motivo *',
                hintText: 'Ej: Conducta inapropiada',
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(8),
                ),
                contentPadding: const EdgeInsets.symmetric(
                  horizontal: 12,
                  vertical: 10,
                ),
              ),
              enabled: !_isLoading,
            ),
            const SizedBox(height: 16),
            TextField(
              controller: _descripcionController,
              decoration: InputDecoration(
                labelText: 'Descripción (opcional)',
                hintText: 'Detalles adicionales...',
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(8),
                ),
                contentPadding: const EdgeInsets.symmetric(
                  horizontal: 12,
                  vertical: 10,
                ),
              ),
              maxLines: 3,
              enabled: !_isLoading,
            ),
          ],
        ),
      ),
      actions: [
        TextButton(
          onPressed: _isLoading ? null : () => Navigator.pop(context),
          child: const Text('Cancelar'),
        ),
        ElevatedButton(
          onPressed: _isLoading ? null : _enviarReporte,
          child: _isLoading
              ? const SizedBox(
            width: 16,
            height: 16,
            child: CircularProgressIndicator(strokeWidth: 2),
          )
              : const Text('Enviar reporte'),
        ),
      ],
    );
  }
}