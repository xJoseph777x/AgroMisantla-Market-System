import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/auth_provider.dart';
import '../../providers/product_provider.dart';
import '../../models/product_models.dart';
import 'create_product_screen.dart';

class MyProductsScreen extends StatefulWidget {
  const MyProductsScreen({Key? key}) : super(key: key);

  @override
  State<MyProductsScreen> createState() => _MyProductsScreenState();
}

class _MyProductsScreenState extends State<MyProductsScreen> {
  bool _isLoading = false;

  @override
  void initState() {
    super.initState();
    _cargarProductos();
  }

  Future<void> _cargarProductos() async {
    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    if (authProvider.userId != null) {
      await productProvider.loadMisProductos(authProvider.userId!);
    }
  }

  Future<void> _eliminarProducto(Producto producto) async {
    // Confirmar eliminación
    final confirm = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Eliminar producto'),
        content: Text('¿Estás seguro de eliminar "${producto.nombre}"?'),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(context, false),
            child: const Text('Cancelar'),
          ),
          TextButton(
            onPressed: () => Navigator.pop(context, true),
            style: TextButton.styleFrom(foregroundColor: Colors.red),
            child: const Text('Eliminar'),
          ),
        ],
      ),
    );

    if (confirm != true) return;

    setState(() => _isLoading = true);

    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    final result = await productProvider.productService.eliminarProducto(
      producto.idProducto,
      authProvider.userId!,
    );

    setState(() => _isLoading = false);

    if (mounted) {
      if (result.$1) {
        // Recargar la lista
        await productProvider.refreshMisProductos(authProvider.userId!);

        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('✅ ${result.$2}'),
            backgroundColor: Colors.green,
          ),
        );
      } else {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('❌ ${result.$2}'),
            backgroundColor: Colors.red,
          ),
        );
      }
    }
  }

  Future<void> _cambiarDisponibilidad(Producto producto) async {
    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    final nuevoEstado = producto.isDisponible ? "agotado" : "disponible";

    setState(() => _isLoading = true);

    final requestData = {
      'nombre': producto.nombre,
      'descripcion': producto.descripcion,
      'precio': producto.precio,
      'existencias': producto.existencias,
      'categoriaId': productProvider.getCategoriaIdByNombre(producto.categoriaNombre),
      'activo': nuevoEstado,
      'imagenes': producto.imagenes.map((img) => {
        'url': img.url,
        'orden': img.orden,
        'principal': img.principal,
      }).toList(),
    };

    final result = await productProvider.productService.updateProduct(
      producto.idProducto,
      authProvider.userId!,
      requestData,
    );

    setState(() => _isLoading = false);

    if (mounted) {
      if (result.$1) {
        await productProvider.refreshMisProductos(authProvider.userId!);

        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('✅ Producto ${nuevoEstado == "disponible" ? "disponible" : "agotado"}'),
            backgroundColor: Colors.green,
          ),
        );
      } else {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('❌ ${result.$2}'),
            backgroundColor: Colors.red,
          ),
        );
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final productProvider = Provider.of<ProductProvider>(context);
    final misProductos = productProvider.misProductos;
    final isLoading = productProvider.isLoadingMisProductos;
    final error = productProvider.misProductosError;

    return Scaffold(
      appBar: AppBar(
        title: const Text('Mis Productos'),
        centerTitle: true,
        actions: [
          IconButton(
            onPressed: _cargarProductos,
            icon: const Icon(Icons.refresh),
            tooltip: 'Actualizar',
          ),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: _cargarProductos,
        child: _buildBody(isLoading, error, misProductos),
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: () {
          Navigator.push(
            context,
            MaterialPageRoute(
              builder: (_) => const CreateProductScreen(),
            ),
          ).then((_) => _cargarProductos());
        },
        child: const Icon(Icons.add),
        tooltip: 'Nuevo producto',
      ),
    );
  }

  Widget _buildBody(bool isLoading, String? error, List<Producto> productos) {
    if (isLoading && productos.isEmpty) {
      return const Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            CircularProgressIndicator(),
            SizedBox(height: 16),
            Text('Cargando tus productos...'),
          ],
        ),
      );
    }

    if (error != null && productos.isEmpty) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(Icons.error_outline, size: 64, color: Colors.grey[400]),
            const SizedBox(height: 16),
            Text(
              error,
              style: TextStyle(color: Colors.grey[600]),
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 16),
            ElevatedButton(
              onPressed: _cargarProductos,
              child: const Text('Reintentar'),
            ),
          ],
        ),
      );
    }

    if (productos.isEmpty) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(Icons.shopping_bag_outlined, size: 64, color: Colors.grey[400]),
            const SizedBox(height: 16),
            Text(
              'No tienes productos publicados',
              style: TextStyle(color: Colors.grey[600], fontSize: 16),
            ),
            const SizedBox(height: 8),
            Text(
              'Toca el botón + para crear tu primer producto',
              style: TextStyle(color: Colors.grey[500]),
            ),
          ],
        ),
      );
    }

    return ListView.builder(
      padding: const EdgeInsets.all(12),
      itemCount: productos.length,
      itemBuilder: (context, index) {
        final producto = productos[index];
        return _ProductoCard(
          producto: producto,
          onEdit: () {
            Navigator.push(
              context,
              MaterialPageRoute(
                builder: (_) => CreateProductScreen(productoToEdit: producto),
              ),
            ).then((_) => _cargarProductos());
          },
          onDelete: () => _eliminarProducto(producto),
          onToggleDisponibilidad: () => _cambiarDisponibilidad(producto),
        );
      },
    );
  }
}

// Widget para cada tarjeta de producto
class _ProductoCard extends StatelessWidget {
  final Producto producto;
  final VoidCallback onEdit;
  final VoidCallback onDelete;
  final VoidCallback onToggleDisponibilidad;

  const _ProductoCard({
    required this.producto,
    required this.onEdit,
    required this.onDelete,
    required this.onToggleDisponibilidad,
  });

  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.only(bottom: 12),
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Row(
          children: [
            // Imagen
            ClipRRect(
              borderRadius: BorderRadius.circular(8),
              child: producto.imagenPrincipal != null
                  ? Image.network(
                      producto.imagenPrincipal!,
                      width: 70,
                      height: 70,
                      fit: BoxFit.cover,
                      errorBuilder: (_, __, ___) => Container(
                        width: 70,
                        height: 70,
                        color: Colors.grey[200],
                        child: const Icon(Icons.image_not_supported),
                      ),
                    )
                  : Container(
                      width: 70,
                      height: 70,
                      color: Colors.grey[200],
                      child: const Icon(Icons.image),
                    ),
            ),
            const SizedBox(width: 12),

            // Información
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    producto.nombre,
                    style: const TextStyle(
                      fontWeight: FontWeight.bold,
                      fontSize: 16,
                    ),
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                  const SizedBox(height: 4),
                  Text(
                    producto.precioFormateado,
                    style: TextStyle(
                      color: Colors.green[700],
                      fontWeight: FontWeight.bold,
                      fontSize: 16,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Row(
                    children: [
                      Container(
                        padding: const EdgeInsets.symmetric(
                          horizontal: 8,
                          vertical: 2,
                        ),
                        decoration: BoxDecoration(
                          color: producto.isDisponible ? Colors.green[100] : Colors.red[100],
                          borderRadius: BorderRadius.circular(12),
                        ),
                        child: Text(
                          producto.disponibilidadTexto,
                          style: TextStyle(
                            fontSize: 10,
                            color: producto.isDisponible ? Colors.green[800] : Colors.red[800],
                            fontWeight: FontWeight.w500,
                          ),
                        ),
                      ),
                      const SizedBox(width: 8),
                      Text(
                        'Stock: ${producto.existencias}',
                        style: TextStyle(
                          fontSize: 11,
                          color: Colors.grey[600],
                        ),
                      ),
                    ],
                  ),
                ],
              ),
            ),

            // Botones de acción
            Column(
              children: [
                IconButton(
                  onPressed: onEdit,
                  icon: const Icon(Icons.edit, color: Colors.blue),
                  tooltip: 'Editar',
                ),
                IconButton(
                  onPressed: onToggleDisponibilidad,
                  icon: Icon(
                    producto.isDisponible ? Icons.pause_circle_outline : Icons.play_circle_outline,
                    color: producto.isDisponible ? Colors.orange : Colors.green,
                  ),
                  tooltip: producto.isDisponible ? 'Marcar como agotado' : 'Marcar como disponible',
                ),
                IconButton(
                  onPressed: onDelete,
                  icon: const Icon(Icons.delete, color: Colors.red),
                  tooltip: 'Eliminar',
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}