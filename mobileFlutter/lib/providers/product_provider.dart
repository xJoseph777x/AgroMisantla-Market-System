import 'package:flutter/material.dart';
import '../services/product_service.dart';
import '../models/product_models.dart';

class ProductProvider extends ChangeNotifier {
  final ProductService productService;

  ProductProvider({required this.productService});

  // ============================================================
  // Estados
  // ============================================================

  // Lista de productos actual
  List<Producto> _productos = [];
  List<Producto> get productos => _productos;

  // Producto seleccionado (para detalle)
  Producto? _productoSeleccionado;
  Producto? get productoSeleccionado => _productoSeleccionado;

  // Estado de carga
  bool _isLoading = false;
  bool get isLoading => _isLoading;

  // Mensaje de error
  String? _errorMessage;
  String? get errorMessage => _errorMessage;

  // Filtros actuales
  ProductoFiltros _filtrosActuales = ProductoFiltros();
  ProductoFiltros get filtrosActuales => _filtrosActuales;

  // Productos destacados para el home
  List<Producto> _productosDestacados = [];
  List<Producto> get productosDestacados => _productosDestacados;

  // Productos por categoría (para los accesos rápidos del home)
  Map<String, List<Producto>> _productosPorCategoria = {};
  Map<String, List<Producto>> get productosPorCategoria => _productosPorCategoria;

  // Categorías disponibles
  List<String> get categorias => Categorias.lista;

  // ============================================================
  // Métodos de carga de datos
  // ============================================================

  /// Cargar todos los productos
  Future<void> loadAllProducts() async {
    _setLoading(true);
    _errorMessage = null;

    final productos = await productService.getAllProducts();

    if (productos.isNotEmpty) {
      _productos = productos;
      _filtrosActuales.clear();
    } else {

    }

    _setLoading(false);
  }

  /// Cargar productos destacados (4 más recientes)
  Future<void> loadProductosDestacados() async {
    final destacados = await productService.getProductosDestacados();
    _productosDestacados = destacados;

    notifyListeners();
  }

  /// Cargar productos por categoría (solo los 4 más recientes)
  Future<void> loadProductosRecientesPorCategoria(String categoria) async {
    final productos = await productService.getProductosRecientesPorCategoria(categoria);
    _productosPorCategoria[categoria] = productos;

    notifyListeners();
  }

  /// Cargar todas las categorías rápidas para el home
  Future<void> loadAllCategoriasRapidas() async {
    for (final categoria in categorias.take(4)) {
      await loadProductosRecientesPorCategoria(categoria);
    }
  }

  /// Cargar producto por ID
  Future<Producto?> loadProductById(int id) async {
    _setLoading(true);
    _errorMessage = null;

    final producto = await productService.getProductById(id);

    if (producto != null) {
      _productoSeleccionado = producto;

    } else {

    }

    _setLoading(false);
    return producto;
  }

  // ============================================================
  // Métodos de búsqueda y filtros
  // ============================================================

  /// Buscar productos por nombre
  Future<void> searchProducts(String query) async {
    if (query.isEmpty) {
      await loadAllProducts();
      return;
    }

    _setLoading(true);
    _errorMessage = null;

    final productos = await productService.searchProductsByName(query);
    _productos = productos;
    _filtrosActuales.nombre = query;

    if (productos.isEmpty) {

    }


    _setLoading(false);
  }

  /// Filtrar productos por categoría
  Future<void> filterByCategory(String? categoria) async {
    _setLoading(true);
    _errorMessage = null;

    if (categoria == null || categoria.isEmpty) {
      await loadAllProducts();
      _filtrosActuales.categoria = null;
    } else {
      final productos = await productService.getProductsByCategory(categoria);
      _productos = productos;
      _filtrosActuales.categoria = categoria;

      if (productos.isEmpty) {

      }
    }

    _setLoading(false);
  }

  /// Filtrar productos por ubicación
  Future<void> filterByLocation({
    String? municipio,
    String? ciudad,
    String? estado,
  }) async {
    _setLoading(true);
    _errorMessage = null;

    final productos = await productService.getProductsByLocation(
      municipio: municipio,
      ciudad: ciudad,
      estado: estado,
    );

    _productos = productos;
    _filtrosActuales.municipio = municipio;
    _filtrosActuales.ciudad = ciudad;
    _filtrosActuales.estado = estado;

    if (productos.isEmpty) {
      _errorMessage = 'No hay productos en esta ubicación';
    }

    _setLoading(false);
  }

  /// Aplicar múltiples filtros combinados
  Future<void> applyFilters(ProductoFiltros filtros) async {
    _setLoading(true);
    _errorMessage = null;

    final productos = await productService.getProductsWithFilters(filtros);
    _productos = productos;
    _filtrosActuales = filtros;

    if (productos.isEmpty) {

    }

    _setLoading(false);
  }

  /// Limpiar todos los filtros
  Future<void> clearFilters() async {
    _filtrosActuales.clear();
    await loadAllProducts();
  }

  // ============================================================
  // Métodos auxiliares
  // ============================================================

  /// Obtener productos de una categoría específica (los guardados en caché)
  List<Producto> getProductosDeCategoria(String categoria) {
    return _productosPorCategoria[categoria] ?? [];
  }

  /// Verificar si hay filtros activos
  bool get hasActiveFilters => _filtrosActuales.hasFilters;

  /// Limpiar producto seleccionado
  void clearSelectedProduct() {
    _productoSeleccionado = null;
    notifyListeners();
  }

  /// Actualizar existencias de un producto después de una compra/contacto
  void updateProductExistencias(int productId, int nuevasExistencias) {
    final index = _productos.indexWhere((p) => p.idProducto == productId);
    if (index != -1) {
      _productos[index] = Producto(
        idProducto: _productos[index].idProducto,
        nombre: _productos[index].nombre,
        descripcion: _productos[index].descripcion,
        precio: _productos[index].precio,
        existencias: nuevasExistencias,
        activo: _productos[index].activo,
        categoriaNombre: _productos[index].categoriaNombre,
        vendedorNombre: _productos[index].vendedorNombre,
        vendedorId: _productos[index].vendedorId,
        imagenes: _productos[index].imagenes,
      );
      notifyListeners();
    }
  }

  // ============================================================
  // Métodos privados
  // ============================================================

  void _setLoading(bool value) {
    _isLoading = value;
    notifyListeners();
  }
}