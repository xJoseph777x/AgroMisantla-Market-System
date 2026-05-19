// Modelo para la imagen del producto
class ImagenMovil {
  final int idImagen;
  final String url;
  final int orden;
  final bool principal;

  ImagenMovil({
    required this.idImagen,
    required this.url,
    required this.orden,
    required this.principal,
  });

  factory ImagenMovil.fromJson(Map<String, dynamic> json) {
    return ImagenMovil(
      idImagen: json['idImagen'] ?? 0,
      url: json['url'] ?? '',
      orden: json['orden'] ?? 0,
      principal: json['principal'] ?? false,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'idImagen': idImagen,
      'url': url,
      'orden': orden,
      'principal': principal,
    };
  }
}

// Modelo principal del producto
class Producto {
  final int idProducto;
  final String nombre;
  final String? descripcion;
  final double precio;
  final int existencias;
  final String activo;
  final String categoriaNombre;
  final String vendedorNombre;
  final int vendedorId;
  final List<ImagenMovil> imagenes;

  Producto({
    required this.idProducto,
    required this.nombre,
    this.descripcion,
    required this.precio,
    required this.existencias,
    required this.activo,
    required this.categoriaNombre,
    required this.vendedorNombre,
    required this.vendedorId,
    required this.imagenes,
  });

  factory Producto.fromJson(Map<String, dynamic> json) {
    // Obtener la lista de imágenes
    List<ImagenMovil> imagenesList = [];
    if (json['imagenes'] != null && json['imagenes'] is List) {
      imagenesList = (json['imagenes'] as List)
          .map((img) => ImagenMovil.fromJson(img))
          .toList();
    }

    return Producto(
      idProducto: json['idProducto'] ?? 0,
      nombre: json['nombre'] ?? '',
      descripcion: json['descripcion'],
      precio: (json['precio'] ?? 0).toDouble(),
      existencias: json['existencias'] ?? 0,
      activo: json['activo'] ?? '',
      categoriaNombre: json['categoriaNombre'] ?? '',
      vendedorNombre: json['vendedorNombre'] ?? '',
      vendedorId: json['vendedorId'] ?? 0,
      imagenes: imagenesList,
    );
  }

  // Obtener la imagen principal (la que tiene principal = true)
  String? get imagenPrincipal {
    final principal = imagenes.firstWhere(
          (img) => img.principal,
      orElse: () => imagenes.isNotEmpty ? imagenes.first : ImagenMovil(
        idImagen: 0,
        url: '',
        orden: 0,
        principal: false,
      ),
    );
    return principal.url.isNotEmpty ? principal.url : null;
  }

  // Verificar si el producto está disponible (activo = "disponible" y existencias > 0)
  bool get isDisponible => activo == "disponible" && existencias > 0;

  // Formatear precio en moneda
  String get precioFormateado => '\$${precio.toStringAsFixed(2)}';
}

// Modelo para filtros de búsqueda
class ProductoFiltros {
  String? categoria;
  String? nombre;
  String? municipio;
  String? ciudad;
  String? estado;

  ProductoFiltros({
    this.categoria,
    this.nombre,
    this.municipio,
    this.ciudad,
    this.estado,
  });

  // Verificar si hay algún filtro activo
  bool get hasFilters =>
      (categoria != null && categoria!.isNotEmpty) ||
          (nombre != null && nombre!.isNotEmpty) ||
          (municipio != null && municipio!.isNotEmpty) ||
          (ciudad != null && ciudad!.isNotEmpty) ||
          (estado != null && estado!.isNotEmpty);

  // Limpiar todos los filtros
  void clear() {
    categoria = null;
    nombre = null;
    municipio = null;
    ciudad = null;
    estado = null;
  }

  // Convertir a query parameters para la API
  Map<String, String> toQueryParams() {
    final params = <String, String>{};
    if (categoria != null && categoria!.isNotEmpty) params['categoria'] = categoria!;
    if (nombre != null && nombre!.isNotEmpty) params['nombre'] = nombre!;
    if (municipio != null && municipio!.isNotEmpty) params['municipio'] = municipio!;
    if (ciudad != null && ciudad!.isNotEmpty) params['ciudad'] = ciudad!;
    if (estado != null && estado!.isNotEmpty) params['estado'] = estado!;
    return params;
  }
}

// Lista de categorías predefinidas
class Categorias {
  static const List<String> lista = [
    'Frutas',
    'Vegetales',
    'Granos',
    'Lacteos',
    'Hierbas',
  ];

  // Obtener las primeras 4 categorías para el home
  static List<String> get primeras4 => lista.take(4).toList();
}

// Modelo para crear producto
class CrearProductoRequest {
  final String nombre;
  final String? descripcion;
  final double precio;
  final int existencias;
  final int categoriaId;
  final List<CrearImagenRequest> imagenes;

  CrearProductoRequest({
    required this.nombre,
    this.descripcion,
    required this.precio,
    required this.existencias,
    required this.categoriaId,
    this.imagenes = const [],
  });

  Map<String, dynamic> toJson() => {
    'nombre': nombre,
    'descripcion': descripcion,
    'precio': precio,
    'existencias': existencias,
    'categoriaId': categoriaId,
    'imagenes': imagenes.map((i) => i.toJson()).toList(),
  };
}

// Modelo para crear imagen
class CrearImagenRequest {
  final String url;
  final int orden;
  final bool principal;

  CrearImagenRequest({
    required this.url,
    required this.orden,
    required this.principal,
  });

  Map<String, dynamic> toJson() => {
    'url': url,
    'orden': orden,
    'principal': principal,
  };
}

// Modelo de respuesta al crear producto
class ProductoCreadoDTO {
  final int idProducto;
  final String nombre;
  final String mensaje;

  ProductoCreadoDTO({
    required this.idProducto,
    required this.nombre,
    required this.mensaje,
  });

  factory ProductoCreadoDTO.fromJson(Map<String, dynamic> json) {
    final datos = json['datos'] ?? {};
    return ProductoCreadoDTO(
      idProducto: datos['idProducto'] ?? 0,
      nombre: datos['nombre'] ?? '',
      mensaje: json['mensaje'] ?? '',
    );
  }
}