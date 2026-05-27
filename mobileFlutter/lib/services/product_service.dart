import 'package:dio/dio.dart';
import '../config/api_client.dart';
import '../models/product_models.dart';
import 'package:http/http.dart' as http;
import 'dart:convert';
import '../models/product_models.dart';
import '../models/categoria_model.dart';

class ProductService {
  final ApiClient _apiClient;
  final String baseUrl;
  final String? token;

  ProductService(
      this._apiClient, {
        required this.baseUrl,
        this.token,
      });

  /// Obtener todos los productos disponibles
  Future<List<Producto>> getAllProducts() async {
    try {
      print('Obteniendo todos los productos...');
      final response = await _apiClient.dio.get('/Producto');

      if (response.statusCode == 200) {
        final List<dynamic> data = response.data;
        final productos = data.map((json) => Producto.fromJson(json)).toList();
        return productos;
      }

      return [];
    } on DioException catch (e) {
      return [];
    } catch (e) {
      return [];
    }
  }

  /// Obtener un producto por ID
  Future<Producto?> getProductById(int id) async {
    try {
      print('Obteniendo producto ID: $id');
      final response = await _apiClient.dio.get('/Producto/$id');

      if (response.statusCode == 200) {
        final producto = Producto.fromJson(response.data);
        print('Producto obtenido: ${producto.nombre}');
        return producto;
      }

      return null;
    } on DioException catch (e) {
      return null;
    } catch (e) {
      return null;
    }
  }

  /// Obtener productos por categoría
  Future<List<Producto>> getProductsByCategory(String categoria) async {
    try {
      final response = await _apiClient.dio.get('/Producto/categoria/$categoria');

      if (response.statusCode == 200) {
        final List<dynamic> data = response.data;
        final productos = data.map((json) => Producto.fromJson(json)).toList();
        return productos;
      }

      return [];
    } on DioException catch (e) {
      if (e.response?.statusCode == 404) {
      } else {
      }
      return [];
    } catch (e) {
      return [];
    }
  }

  /// Buscar productos por nombre
  Future<List<Producto>> searchProductsByName(String nombre) async {
    try {
      final response = await _apiClient.dio.get('/Producto/nombre/$nombre');

      if (response.statusCode == 200) {
        final List<dynamic> data = response.data;
        final productos = data.map((json) => Producto.fromJson(json)).toList();
        return productos;
      }

      return [];
    } on DioException catch (e) {
      if (e.response?.statusCode == 404) {
      } else {
      }
      return [];
    } catch (e) {
      return [];
    }
  }

  Future<List<Producto>> getProductsByLocation({
    String? municipio,
    String? ciudad,
    String? estado,
  }) async {
    try {
      print('Buscando productos por ubicación: municipio=$municipio, ciudad=$ciudad, estado=$estado');

      // Construir query parameters
      final queryParams = <String, dynamic>{};
      if (municipio != null && municipio.isNotEmpty) queryParams['municipio'] = municipio;
      if (ciudad != null && ciudad.isNotEmpty) queryParams['ciudad'] = ciudad;
      if (estado != null && estado.isNotEmpty) queryParams['estado'] = estado;

      final response = await _apiClient.dio.get(
        '/Producto/ubicacion',
        queryParameters: queryParams,
      );

      if (response.statusCode == 200) {
        final List<dynamic> data = response.data;
        final productos = data.map((json) => Producto.fromJson(json)).toList();
        print('${productos.length} productos encontrados en ubicación');
        return productos;
      }

      return [];
    } on DioException catch (e) {
      if (e.response?.statusCode == 404) {
        print('No hay productos en esta ubicación');
      } else {
        print('Error al filtrar por ubicación: ${e.message}');
      }
      return [];
    } catch (e) {
      print('Error inesperado: $e');
      return [];
    }
  }

  /// Obtener productos con múltiples filtros
  Future<List<Producto>> getProductsWithFilters(ProductoFiltros filtros) async {
    try {
      print('🔍 Buscando productos con filtros: ${filtros.toQueryParams()}');

      // Si solo hay filtro por nombre, usar endpoint especializado
      if (filtros.nombre != null && filtros.nombre!.isNotEmpty && !filtros.hasFilters) {
        return await searchProductsByName(filtros.nombre!);
      }

      // Si solo hay filtro por categoría, usar endpoint especializado
      if (filtros.categoria != null && filtros.categoria!.isNotEmpty && !filtros.hasFilters) {
        return await getProductsByCategory(filtros.categoria!);
      }

      // Si solo hay filtros de ubicación, usar endpoint especializado
      if ((filtros.municipio != null || filtros.ciudad != null || filtros.estado != null) &&
          filtros.nombre == null &&
          filtros.categoria == null) {
        return await getProductsByLocation(
          municipio: filtros.municipio,
          ciudad: filtros.ciudad,
          estado: filtros.estado,
        );
      }

      // Para múltiples filtros, obtener todos y filtrar localmente
      // Nota: Esto es temporal hasta que el backend soporte filtros combinados
      print('Múltiples filtros detectados - filtrando localmente');
      final todos = await getAllProducts();

      // Aplicar filtros localmente
      return todos.where((producto) {
        // Filtrar por categoría
        if (filtros.categoria != null && filtros.categoria!.isNotEmpty) {
          if (producto.categoriaNombre != filtros.categoria) return false;
        }

        // Filtrar por nombre
        if (filtros.nombre != null && filtros.nombre!.isNotEmpty) {
          if (!producto.nombre.toLowerCase().contains(filtros.nombre!.toLowerCase())) {
            return false;
          }
        }

        // Nota: Los filtros de ubicación requieren información del vendedor
        // que actualmente no está disponible en el DTO.
        // Se implementarán cuando el backend los incluya.

        return true;
      }).toList();
    } catch (e) {
      print('Error en búsqueda con filtros: $e');
      return [];
    }
  }

  /// Obtener productos destacados (los 4 más recientes)
  Future<List<Producto>> getProductosDestacados() async {
    final todos = await getAllProducts();
    // Ordenar por ID (más reciente primero) y tomar los primeros 4
    final destacados = todos
      ..sort((a, b) => b.idProducto.compareTo(a.idProducto));
    return destacados.take(4).toList();
  }

  /// Obtener productos por categoría (solo los 4 más recientes)
  Future<List<Producto>> getProductosRecientesPorCategoria(String categoria) async {
    final productos = await getProductsByCategory(categoria);
    // Ordenar por ID (más reciente primero) y tomar los primeros 4
    productos.sort((a, b) => b.idProducto.compareTo(a.idProducto));
    return productos.take(4).toList();
  }

  Future<(bool success, String message, ProductoCreadoDTO? data)> crearProducto(
      int vendedorId,
      CrearProductoRequest request,
      ) async {
    try {
      print('📤 Creando producto...');
      print('   - vendedorId: $vendedorId');
      print('   - nombre: ${request.nombre}');
      print('   - precio: ${request.precio}');

      final response = await http.post(
        Uri.parse('$baseUrl/api/Producto/$vendedorId'),
        headers: {
          'Content-Type': 'application/json',
          if (token != null) 'Authorization': 'Bearer $token',
        },
        body: jsonEncode(request.toJson()),
      );

      print('📊 Status: ${response.statusCode}');
      print('📄 Body: ${response.body}');

      if (response.statusCode == 201) {
        final jsonResponse = jsonDecode(response.body);
        final producto = ProductoCreadoDTO.fromJson(jsonResponse);
        print('✅ Producto creado: ${producto.nombre}');
        return (true, producto.mensaje, producto);
      } else if (response.statusCode == 400) {
        final error = jsonDecode(response.body);
        final mensaje = (error['mensaje'] as String?) ?? 'Error en los datos';
        print('❌ Error 400: $mensaje');
        return (false, mensaje, null);
      } else {
        print('❌ Error ${response.statusCode}');
        return (false, 'Error al crear producto', null);
      }
    } catch (e) {
      print('❌ Exception: $e');
      return (false, 'Error: $e', null);
    }
  }

  Future<(bool, String)> eliminarProducto(int productoId, int vendedorId) async {
    try {
      print('🗑️ Eliminando producto $productoId...');

      final response = await _apiClient.dio.delete(
        '/Producto/$productoId?vendedorId=$vendedorId',
      );

      print('📊 Status: ${response.statusCode}');
      print('📄 Body: ${response.data}');

      if (response.statusCode == 200) {
        final mensaje = response.data['mensaje'] as String? ?? 'Producto eliminado';
        print('✅ Producto eliminado');
        return (true, mensaje);
      } else if (response.statusCode == 400) {
        final mensaje = response.data['mensaje'] as String? ?? 'No puedes eliminar este producto';
        print('❌ Error 400: $mensaje');
        return (false, mensaje);
      } else {
        print('❌ Error ${response.statusCode}');
        return (false, 'Error al eliminar producto');
      }
    } on DioException catch (e) {
      print('❌ DioException: ${e.message}');
      print('❌ Status: ${e.response?.statusCode}');
      return (false, e.message ?? 'Error al eliminar');
    } catch (e) {
      print('❌ Exception: $e');
      return (false, e.toString());
    }
  }

  /// Obtener todas las categorías desde el backend
  Future<List<Categoria>> getCategorias() async {
    try {
      print('📦 Obteniendo categorías...');
      final response = await _apiClient.dio.get('/Producto/categorias');

      if (response.statusCode == 200) {
        final List<dynamic> data = response.data;
        final categorias = data.map((json) => Categoria.fromJson(json)).toList();
        print('✅ ${categorias.length} categorías obtenidas');
        return categorias;
      }
      print('❌ Error ${response.statusCode} al obtener categorías');
      return [];
    } on DioException catch (e) {
      print('❌ DioException al obtener categorías: ${e.message}');
      return [];
    } catch (e) {
      print('❌ Error inesperado: $e');
      return [];
    }
  }

  /// Obtener productos de un vendedor específico
  Future<List<Producto>> getProductsBySeller(int vendedorId) async {
    try {
      print('📦 Obteniendo productos del vendedor $vendedorId...');
      final response = await _apiClient.dio.get('/Producto/vendedor/$vendedorId');

      if (response.statusCode == 200) {
        final List<dynamic> data = response.data;
        final productos = data.map((json) => Producto.fromJson(json)).toList();
        print('✅ ${productos.length} productos encontrados');
        return productos;
      }

      if (response.statusCode == 404) {
        print('ℹ️ No hay productos para este vendedor');
        return [];
      }

      print('❌ Error ${response.statusCode} al obtener productos del vendedor');
      return [];
    } on DioException catch (e) {
      if (e.response?.statusCode == 404) {
        print('ℹ️ No hay productos para este vendedor');
        return [];
      }
      print('❌ DioException: ${e.message}');
      return [];
    } catch (e) {
      print('❌ Error inesperado: $e');
      return [];
    }
  }

  /// Actualizar un producto existente
  Future<(bool success, String message)> updateProduct(
      int productoId,
      int vendedorId,
      Map<String, dynamic> requestData,
      ) async {
    try {
      print('📤 Actualizando producto $productoId...');

      final response = await _apiClient.dio.put(
        '/Producto/$productoId?vendedorId=$vendedorId',
        data: requestData,
      );

      print('📊 Status: ${response.statusCode}');
      print('📄 Body: ${response.data}');

      if (response.statusCode == 200) {
        final mensaje = response.data['mensaje'] as String? ?? 'Producto actualizado';
        print('✅ $mensaje');
        return (true, mensaje);
      } else {
        print('❌ Error ${response.statusCode}');
        final mensaje = response.data['mensaje'] as String? ?? 'Error al actualizar producto';
        return (false, mensaje);
      }
    } on DioException catch (e) {
      print('❌ DioException: ${e.message}');
      String mensaje = 'Error al actualizar';
      if (e.response?.data != null) {
        mensaje = e.response?.data['mensaje'] ?? e.message ?? 'Error al actualizar';
      }
      return (false, mensaje);
    } catch (e) {
      print('❌ Exception: $e');
      return (false, e.toString());
    }
  }
}