import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/product_provider.dart';
import '../../models/product_models.dart';
import '../../models/categoria_model.dart';
import '../../widgets/product_detail_card.dart';
import '../../widgets/search_bar.dart';
import '../../widgets/category_chip.dart';
import '../../widgets/loading_widget.dart';
import '../../widgets/empty_state.dart';
import '../product_detail/product_detail_screen.dart';
import '../../providers/auth_provider.dart';

class ProductsScreen extends StatefulWidget {
  final String? initialSearch;
  final String? initialCategory;

  const ProductsScreen({
    Key? key,
    this.initialSearch,
    this.initialCategory,
  }) : super(key: key);

  @override
  State<ProductsScreen> createState() => _ProductsScreenState();
}

class _ProductsScreenState extends State<ProductsScreen> {
  final TextEditingController _searchController = TextEditingController();
  Categoria? _selectedCategory;
  bool _showFilters = false;

  // Filtros de ubicación
  final TextEditingController _municipioController = TextEditingController();
  final TextEditingController _ciudadController = TextEditingController();
  final TextEditingController _estadoController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _initializeScreen();
  }

  @override
  void dispose() {
    _searchController.dispose();
    _municipioController.dispose();
    _ciudadController.dispose();
    _estadoController.dispose();
    super.dispose();
  }

  Future<void> _initializeScreen() async {
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    // Cargar categorías primero si es necesario
    if (productProvider.categorias.isEmpty) {
      await productProvider.loadCategorias();
    }

    if (widget.initialSearch != null && widget.initialSearch!.isNotEmpty) {
      _searchController.text = widget.initialSearch!;
      await productProvider.searchProducts(widget.initialSearch!);
    } else if (widget.initialCategory != null && widget.initialCategory!.isNotEmpty) {
      // Buscar la categoría por nombre
      final categoriaEncontrada = productProvider.categorias.firstWhere(
            (c) => c.nombre == widget.initialCategory,
        orElse: () => Categoria(idCategoria: 0, nombre: widget.initialCategory!),
      );
      if (categoriaEncontrada.idCategoria != 0) {
        setState(() {
          _selectedCategory = categoriaEncontrada;
        });
      }
      await productProvider.filterByCategory(widget.initialCategory!);
    } else {
      await productProvider.loadAllProducts();
    }
  }

  void _onSearch() async {
    final query = _searchController.text.trim();
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    if (query.isEmpty) {
      if (_selectedCategory != null) {
        await productProvider.filterByCategory(_selectedCategory!.nombre);
      } else {
        await productProvider.loadAllProducts();
      }
    } else {
      await productProvider.searchProducts(query);
    }
  }

  void _onCategoryTap(Categoria category) async {
    setState(() {
      _selectedCategory = category;
      _searchController.clear();
    });

    final productProvider = Provider.of<ProductProvider>(context, listen: false);
    await productProvider.filterByCategory(category.nombre);

    setState(() {});
  }

  void _clearCategoryFilter() async {
    setState(() {
      _selectedCategory = null;
      _searchController.clear();
    });

    final productProvider = Provider.of<ProductProvider>(context, listen: false);
    await productProvider.loadAllProducts();
  }

  void _applyLocationFilters() async {
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    await productProvider.filterByLocation(
      municipio: _municipioController.text.trim().isNotEmpty
          ? _municipioController.text.trim()
          : null,
      ciudad: _ciudadController.text.trim().isNotEmpty
          ? _ciudadController.text.trim()
          : null,
      estado: _estadoController.text.trim().isNotEmpty
          ? _estadoController.text.trim()
          : null,
    );

    setState(() {
      _showFilters = false;
    });
  }

  void _clearAllFilters() async {
    _municipioController.clear();
    _ciudadController.clear();
    _estadoController.clear();
    _searchController.clear();

    setState(() {
      _selectedCategory = null;
    });

    final productProvider = Provider.of<ProductProvider>(context, listen: false);
    await productProvider.clearFilters();
  }

  void _onProductTap(Producto producto) {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
      ),
      builder: (context) => ProductDetailModal(producto: producto),
    );
  }

  @override
  Widget build(BuildContext context) {
    final authProvider = Provider.of<AuthProvider>(context);
    final productProvider = Provider.of<ProductProvider>(context);

    return Scaffold(
      appBar: AppBar(
        title: const Text('Productos'),
        centerTitle: true,
        actions: [
          if (productProvider.hasActiveFilters)
            IconButton(
              icon: const Icon(Icons.clear_all),
              onPressed: _clearAllFilters,
              tooltip: 'Limpiar filtros',
            ),
          if (authProvider.userRole == 2) // rol 2 = vendedor
            IconButton(
              icon: const Icon(Icons.add),
              tooltip: 'Publicar producto',
              onPressed: () {
                Navigator.pushNamed(context, '/create-product');
              },
            ),
        ],
      ),
      body: Column(
        children: [
          // Barra de búsqueda con filtro
          CustomSearchBar(
            controller: _searchController,
            onSearch: _onSearch,
            onFilterTap: () {
              setState(() {
                _showFilters = !_showFilters;
              });
            },
            showFilter: true,
          ),

          // Panel de filtros
          if (_showFilters)
            Container(
              padding: const EdgeInsets.all(16),
              margin: const EdgeInsets.all(16),
              decoration: BoxDecoration(
                color: Colors.grey[100],
                borderRadius: BorderRadius.circular(12),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Text(
                    'Filtrar por ubicación',
                    style: TextStyle(
                      fontWeight: FontWeight.bold,
                      fontSize: 16,
                    ),
                  ),
                  const SizedBox(height: 12),
                  TextField(
                    controller: _municipioController,
                    decoration: const InputDecoration(
                      labelText: 'Municipio',
                      border: OutlineInputBorder(),
                      isDense: true,
                    ),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _ciudadController,
                    decoration: const InputDecoration(
                      labelText: 'Ciudad',
                      border: OutlineInputBorder(),
                      isDense: true,
                    ),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _estadoController,
                    decoration: const InputDecoration(
                      labelText: 'Estado',
                      border: OutlineInputBorder(),
                      isDense: true,
                    ),
                  ),
                  const SizedBox(height: 16),
                  Row(
                    children: [
                      Expanded(
                        child: OutlinedButton(
                          onPressed: () {
                            setState(() {
                              _showFilters = false;
                            });
                          },
                          child: const Text('Cancelar'),
                        ),
                      ),
                      const SizedBox(width: 12),
                      Expanded(
                        child: ElevatedButton(
                          onPressed: _applyLocationFilters,
                          child: const Text('Aplicar'),
                        ),
                      ),
                    ],
                  ),
                ],
              ),
            ),

          // Categorías horizontales
          if (productProvider.isLoadingCategorias)
            const Padding(
              padding: EdgeInsets.symmetric(vertical: 12),
              child: Center(child: CircularProgressIndicator()),
            )
          else if (productProvider.categoriasError != null)
            Padding(
              padding: const EdgeInsets.symmetric(vertical: 12),
              child: Center(
                child: Column(
                  children: [
                    Text(
                      productProvider.categoriasError!,
                      style: const TextStyle(color: Colors.red),
                    ),
                    const SizedBox(height: 8),
                    TextButton(
                      onPressed: () => productProvider.loadCategorias(),
                      child: const Text('Reintentar'),
                    ),
                  ],
                ),
              ),
            )
          else
            SizedBox(
              height: 50,
              child: ListView.separated(
                scrollDirection: Axis.horizontal,
                padding: const EdgeInsets.symmetric(horizontal: 16),
                itemCount: productProvider.categorias.length,
                separatorBuilder: (_, __) => const SizedBox(width: 8),
                itemBuilder: (context, index) {
                  final category = productProvider.categorias[index];
                  return CategoryChip(
                    category: category.nombre,
                    isSelected: _selectedCategory?.idCategoria == category.idCategoria,
                    onTap: () => _onCategoryTap(category),
                  );
                },
              ),
            ),

          // Indicador de filtros activos
          if (productProvider.hasActiveFilters)
            Padding(
              padding: const EdgeInsets.all(16),
              child: Container(
                padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                decoration: BoxDecoration(
                  color: Colors.blue[50],
                  borderRadius: BorderRadius.circular(8),
                ),
                child: Row(
                  children: [
                    Icon(Icons.filter_alt, size: 16, color: Colors.blue[700]),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Text(
                        'Filtros activos',
                        style: TextStyle(
                          fontSize: 12,
                          color: Colors.blue[700],
                        ),
                      ),
                    ),
                    GestureDetector(
                      onTap: _clearAllFilters,
                      child: Text(
                        'Limpiar',
                        style: TextStyle(
                          fontSize: 12,
                          color: Colors.blue[700],
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                    ),
                  ],
                ),
              ),
            ),

          // Lista de productos
          Expanded(
            child: _buildProductList(productProvider),
          ),
        ],
      ),
    );
  }

  Widget _buildProductList(ProductProvider productProvider) {
    if (productProvider.isLoading) {
      return const LoadingWidget();
    }

    if (productProvider.productos.isEmpty) {
      return EmptyState(
        title: 'No hay productos',
        message: productProvider.errorMessage ?? 'No se encontraron productos con los filtros aplicados',
        icon: Icons.search_off,
        onAction: _clearAllFilters,
        actionText: 'Limpiar filtros',
      );
    }

    return ListView.builder(
      padding: const EdgeInsets.symmetric(vertical: 8),
      itemCount: productProvider.productos.length,
      itemBuilder: (context, index) {
        final producto = productProvider.productos[index];
        return ProductDetailCard(
          producto: producto,
          onTap: () => _onProductTap(producto),
          onContactTap: () {
            ScaffoldMessenger.of(context).showSnackBar(
              SnackBar(
                content: Text('Contactando a ${producto.vendedorNombre}'),
              ),
            );
          },
        );
      },
    );
  }
}