import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../models/product_models.dart';
import '../../widgets/network_image.dart';
import '../../providers/auth_provider.dart';
import '../../providers/product_provider.dart';
import '../chat/chat_screen.dart';

class ProductDetailModal extends StatefulWidget {
  final Producto producto;

  const ProductDetailModal({
    Key? key,
    required this.producto,
  }) : super(key: key);

  @override
  State<ProductDetailModal> createState() => _ProductDetailModalState();
}

class _ProductDetailModalState extends State<ProductDetailModal> {
  void _mostrarDialogoEliminar(BuildContext context) {
    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('¿Eliminar producto?'),
        content: const Text('Esta acción no se puede deshacer'),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(context),
            child: const Text('Cancelar'),
          ),
          ElevatedButton(
            onPressed: () async {
              Navigator.pop(context);

              final (exito, mensaje) =
              await productProvider.productService.eliminarProducto(
                widget.producto.idProducto,
                authProvider.userId!,
              );

              if (context.mounted) {
                if (exito) {
                  ScaffoldMessenger.of(context).showSnackBar(
                    SnackBar(
                      content: Text('✅ $mensaje'),
                      backgroundColor: Colors.green,
                    ),
                  );
                  Navigator.pop(context);
                } else {
                  ScaffoldMessenger.of(context).showSnackBar(
                    SnackBar(
                      content: Text('❌ $mensaje'),
                      backgroundColor: Colors.red,
                    ),
                  );
                }
              }
            },
            style:
            ElevatedButton.styleFrom(backgroundColor: Colors.red),
            child: const Text('Eliminar',
                style: TextStyle(color: Colors.white)),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final authProvider = Provider.of<AuthProvider>(context);

    return DraggableScrollableSheet(
      initialChildSize: 0.85,
      minChildSize: 0.5,
      maxChildSize: 0.95,
      expand: false,
      builder: (context, scrollController) {
        return Container(
          decoration: const BoxDecoration(
            borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
            color: Colors.white,
          ),
          child: Column(
            children: [
              // Indicador de arrastre
              Container(
                margin: const EdgeInsets.only(top: 12),
                width: 40,
                height: 4,
                decoration: BoxDecoration(
                  color: Colors.grey[300],
                  borderRadius: BorderRadius.circular(2),
                ),
              ),
              const SizedBox(height: 16),
              // Contenido del modal
              Expanded(
                child: ListView(
                  controller: scrollController,
                  padding: const EdgeInsets.all(16),
                  children: [
                    // Galería de imágenes
                    _buildImageGallery(),
                    const SizedBox(height: 16),

                    // Categoría y estado
                    Row(
                      children: [
                        Container(
                          padding: const EdgeInsets.symmetric(
                            horizontal: 12,
                            vertical: 4,
                          ),
                          decoration: BoxDecoration(
                            color: Colors.orange[100],
                            borderRadius: BorderRadius.circular(16),
                          ),
                          child: Text(
                            widget.producto.categoriaNombre,
                            style: TextStyle(
                              fontSize: 12,
                              color: Colors.orange[800],
                            ),
                          ),
                        ),
                        const SizedBox(width: 8),
                        Container(
                          padding: const EdgeInsets.symmetric(
                            horizontal: 12,
                            vertical: 4,
                          ),
                          decoration: BoxDecoration(
                            color: widget.producto.isDisponible
                                ? Colors.green[50]
                                : Colors.red[50],
                            borderRadius: BorderRadius.circular(16),
                          ),
                          child: Text(
                            widget.producto.isDisponible
                                ? 'Disponible'
                                : 'Agotado',
                            style: TextStyle(
                              fontSize: 12,
                              color: widget.producto.isDisponible
                                  ? Colors.green[700]
                                  : Colors.red[700],
                            ),
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 12),

                    // Nombre del producto
                    Text(
                      widget.producto.nombre,
                      style: const TextStyle(
                        fontSize: 22,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                    const SizedBox(height: 8),

                    // Precio
                    Text(
                      widget.producto.precioFormateado,
                      style: TextStyle(
                        fontSize: 24,
                        fontWeight: FontWeight.bold,
                        color: Colors.green[700],
                      ),
                    ),
                    const SizedBox(height: 8),

                    // Existencias
                    if (widget.producto.existencias > 0)
                      Text(
                        'Stock disponible: ${widget.producto.existencias} unidades',
                        style: TextStyle(
                          fontSize: 12,
                          color: Colors.grey[600],
                        ),
                      ),
                    const SizedBox(height: 16),

                    // Descripción
                    if (widget.producto.descripcion != null &&
                        widget.producto.descripcion!.isNotEmpty) ...[
                      const Divider(),
                      const Text(
                        'Descripción',
                        style: TextStyle(
                          fontSize: 16,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      const SizedBox(height: 8),
                      Text(
                        widget.producto.descripcion!,
                        style: const TextStyle(
                          fontSize: 14,
                          height: 1.5,
                        ),
                      ),
                    ],

                    const Divider(),

                    // Información del vendedor
                    const Text(
                      'Información del vendedor',
                      style: TextStyle(
                        fontSize: 16,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                    const SizedBox(height: 8),
                    Row(
                      children: [
                        CircleAvatar(
                          backgroundColor: Colors.grey[300],
                          child: const Icon(Icons.person, color: Colors.grey),
                        ),
                        const SizedBox(width: 12),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                widget.producto.vendedorNombre,
                                style: const TextStyle(
                                  fontWeight: FontWeight.bold,
                                ),
                              ),
                              Text(
                                'Vendedor',
                                style: TextStyle(
                                  fontSize: 12,
                                  color: Colors.grey[600],
                                ),
                              ),
                            ],
                          ),
                        ),
                      ],
                    ),

                    const SizedBox(height: 24),

                    // Botones de acción
                    Row(
                      children: [
                        Expanded(
                          child: OutlinedButton.icon(
                            onPressed: () => Navigator.pop(context),
                            icon: const Icon(Icons.close),
                            label: const Text('Cerrar'),
                            style: OutlinedButton.styleFrom(
                              padding:
                              const EdgeInsets.symmetric(vertical: 12),
                            ),
                          ),
                        ),
                        const SizedBox(width: 12),
                        // Botón Contactar (para clientes)
                        if (!(authProvider.userId != null &&
                            widget.producto.vendedorId ==
                                authProvider.userId &&
                            authProvider.userRole == 2))
                          Expanded(
                            child: ElevatedButton.icon(
                              onPressed: widget.producto.isDisponible
                                  ? () {
                                Navigator.pop(context);
                                Navigator.push(
                                  context,
                                  MaterialPageRoute(
                                    builder: (_) => ChatScreen(
                                      otroUsuarioId:
                                      widget.producto.vendedorId,
                                      otroUsuarioNombre:
                                      widget.producto.vendedorNombre,
                                      otroUsuarioRol: 2,
                                    ),
                                  ),
                                );
                              }
                                  : null,
                              icon: const Icon(Icons.chat_bubble_outline),
                              label: const Text('Contactar'),
                              style: ElevatedButton.styleFrom(
                                backgroundColor: Colors.blue,
                                foregroundColor: Colors.white,
                                padding:
                                const EdgeInsets.symmetric(vertical: 12),
                              ),
                            ),
                          ),
                        // Botón Eliminar (solo para el dueño/vendedor)
                        if (authProvider.userId != null &&
                            widget.producto.vendedorId ==
                                authProvider.userId &&
                            authProvider.userRole == 2)
                          Expanded(
                            child: ElevatedButton.icon(
                              onPressed: () =>
                                  _mostrarDialogoEliminar(context),
                              icon: const Icon(Icons.delete),
                              label: const Text('Eliminar'),
                              style: ElevatedButton.styleFrom(
                                backgroundColor: Colors.red,
                                foregroundColor: Colors.white,
                                padding:
                                const EdgeInsets.symmetric(vertical: 12),
                              ),
                            ),
                          ),
                      ],
                    ),
                    const SizedBox(height: 16),
                  ],
                ),
              ),
            ],
          ),
        );
      },
    );
  }

  Widget _buildImageGallery() {
    if (widget.producto.imagenes.isEmpty) {
      return NetworkImageWidget(
        imageUrl: null,
        height: 250,
        width: double.infinity,
        borderRadius: 12,
      );
    }

    if (widget.producto.imagenes.length == 1) {
      return NetworkImageWidget(
        imageUrl: widget.producto.imagenes[0].url,
        height: 250,
        width: double.infinity,
        borderRadius: 12,
      );
    }

    return SizedBox(
      height: 250,
      child: PageView.builder(
        itemCount: widget.producto.imagenes.length,
        itemBuilder: (context, index) {
          final imagen = widget.producto.imagenes[index];
          return Padding(
            padding: const EdgeInsets.symmetric(horizontal: 4),
            child: NetworkImageWidget(
              imageUrl: imagen.url,
              height: 250,
              width: double.infinity,
              borderRadius: 12,
            ),
          );
        },
      ),
    );
  }
}