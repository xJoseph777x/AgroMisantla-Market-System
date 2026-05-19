import 'package:flutter/material.dart';
import '../models/product_models.dart';
import '../widgets/network_image.dart';
import '../screens/chat/chat_screen.dart';  // NUEVO - Importar ChatScreen

class ProductDetailCard extends StatelessWidget {
  final Producto producto;
  final VoidCallback onTap;
  final VoidCallback onContactTap;

  const ProductDetailCard({
    Key? key,
    required this.producto,
    required this.onTap,
    required this.onContactTap,
  }) : super(key: key);

  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
      elevation: 2,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(12),
      ),
      child: InkWell(
        onTap: onTap,
        borderRadius: BorderRadius.circular(12),
        child: Padding(
          padding: const EdgeInsets.all(12),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // Imagen del producto
              NetworkImageWidget(
                imageUrl: producto.imagenPrincipal,
                width: 100,
                height: 100,
                borderRadius: 8,
              ),
              const SizedBox(width: 12),
              // Información del producto
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    // Categoría
                    Container(
                      padding: const EdgeInsets.symmetric(
                        horizontal: 8,
                        vertical: 2,
                      ),
                      decoration: BoxDecoration(
                        color: Colors.orange[100],
                        borderRadius: BorderRadius.circular(12),
                      ),
                      child: Text(
                        producto.categoriaNombre,
                        style: TextStyle(
                          fontSize: 10,
                          color: Colors.orange[800],
                          fontWeight: FontWeight.w500,
                        ),
                      ),
                    ),
                    const SizedBox(height: 8),
                    // Nombre
                    Text(
                      producto.nombre,
                      style: const TextStyle(
                        fontWeight: FontWeight.bold,
                        fontSize: 16,
                      ),
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                    ),
                    const SizedBox(height: 4),
                    // Precio
                    Text(
                      producto.precioFormateado,
                      style: TextStyle(
                        color: Colors.green[700],
                        fontWeight: FontWeight.bold,
                        fontSize: 18,
                      ),
                    ),
                    const SizedBox(height: 8),
                    // Botón Contactar
                    SizedBox(
                      width: double.infinity,
                      child: ElevatedButton.icon(
                        onPressed: producto.isDisponible
                            ? () {
                          // Navegar directamente al chat
                          Navigator.push(
                            context,
                            MaterialPageRoute(
                              builder: (_) => ChatScreen(
                                otroUsuarioId: producto.vendedorId,
                                otroUsuarioNombre: producto.vendedorNombre,
                                otroUsuarioRol: 2,
                              ),
                            ),
                          );
                        }
                            : null,
                        icon: const Icon(Icons.chat_bubble_outline, size: 16),
                        label: const Text('Contactar al vendedor'),
                        style: ElevatedButton.styleFrom(
                          backgroundColor: Colors.blue,
                          foregroundColor: Colors.white,
                          padding: const EdgeInsets.symmetric(vertical: 8),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(8),
                          ),
                        ),
                      ),
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}