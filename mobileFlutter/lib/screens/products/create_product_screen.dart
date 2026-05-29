import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/auth_provider.dart';
import '../../providers/product_provider.dart';
import '../../models/product_models.dart';
import '../../models/categoria_model.dart';
import 'dart:io';
import 'package:image_picker/image_picker.dart';
import '../../services/imagen_service.dart';

class CreateProductScreen extends StatefulWidget {
  final Producto? productoToEdit; // Si no es null, estamos en modo edición

  const CreateProductScreen({Key? key, this.productoToEdit}) : super(key: key);

  @override
  State<CreateProductScreen> createState() => _CreateProductScreenState();
}

class _CreateProductScreenState extends State<CreateProductScreen> {
  final _formKey = GlobalKey<FormState>();
  final _nombreController = TextEditingController();
  final _descripcionController = TextEditingController();
  final _precioController = TextEditingController();
  final _existenciasController = TextEditingController();
  final _urlImagenController = TextEditingController();
  final _ordenController = TextEditingController();
  final ImagePicker _picker = ImagePicker();
  final ImagenService _imagenService = ImagenService();
  bool _isUploadingImage = false;

  Categoria? _categoriaSeleccionada;
  List<CrearImagenRequest> _imagenes = [];
  bool _esPrincipal = false;
  bool _isLoading = false;
  bool _isEditing = false;

  @override
  void initState() {
    super.initState();
    _isEditing = widget.productoToEdit != null;

    // Cargar categorías si no están cargadas
    WidgetsBinding.instance.addPostFrameCallback((_) {
      final productProvider = Provider.of<ProductProvider>(context, listen: false);
      if (productProvider.categorias.isEmpty) {
        productProvider.loadCategorias();
      }
    });

    // Si es modo edición, cargar los datos del producto
    if (_isEditing) {
      _cargarDatosProducto();
    }
  }

  void _cargarDatosProducto() {
    final producto = widget.productoToEdit!;

    _nombreController.text = producto.nombre;
    _descripcionController.text = producto.descripcion ?? '';
    _precioController.text = producto.precio.toString();
    _existenciasController.text = producto.existencias.toString();

    // Convertir las imágenes existentes a CrearImagenRequest
    _imagenes = producto.imagenes.map((img) {
      return CrearImagenRequest(
        url: img.url,
        orden: img.orden,
        principal: img.principal,
      );
    }).toList();

    // La categoría se seleccionará después de que se carguen las categorías
    // Por ahora guardamos el nombre para buscarla después
    Future.delayed(const Duration(milliseconds: 500), () {
      final productProvider = Provider.of<ProductProvider>(context, listen: false);
      final categoria = productProvider.categorias.firstWhere(
            (c) => c.nombre == producto.categoriaNombre,
        orElse: () => Categoria(idCategoria: 0, nombre: producto.categoriaNombre),
      );
      if (categoria.idCategoria != 0) {
        setState(() {
          _categoriaSeleccionada = categoria;
        });
      }
    });
  }

  @override
  void dispose() {
    _nombreController.dispose();
    _descripcionController.dispose();
    _precioController.dispose();
    _existenciasController.dispose();
    _urlImagenController.dispose();
    _ordenController.dispose();
    super.dispose();
  }

  Future<void> _guardarProducto() async {
    if (!_formKey.currentState!.validate()) return;
    if (_categoriaSeleccionada == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Selecciona una categoría')),
      );
      return;
    }

    setState(() => _isLoading = true);

    final authProvider = Provider.of<AuthProvider>(context, listen: false);
    final productProvider = Provider.of<ProductProvider>(context, listen: false);

    final requestData = {
      'nombre': _nombreController.text.trim(),
      'descripcion': _descripcionController.text.trim().isEmpty
          ? null
          : _descripcionController.text.trim(),
      'precio': double.parse(_precioController.text),
      'existencias': int.parse(_existenciasController.text),
      'categoriaId': _categoriaSeleccionada!.idCategoria,
      'activo': _isEditing ? widget.productoToEdit!.activo : 'disponible',
      'imagenes': _imagenes.map((i) => i.toJson()).toList(),
    };

    bool exito = false;
    String mensaje = '';

    if (_isEditing) {
      // Modo edición
      final result = await productProvider.productService.updateProduct(
        widget.productoToEdit!.idProducto,
        authProvider.userId!,
        requestData,
      );
      exito = result.$1;
      mensaje = result.$2;
    } else {
      // Modo creación
      final request = CrearProductoRequest(
        nombre: _nombreController.text.trim(),
        descripcion: _descripcionController.text.trim().isEmpty
            ? null
            : _descripcionController.text.trim(),
        precio: double.parse(_precioController.text),
        existencias: int.parse(_existenciasController.text),
        categoriaId: _categoriaSeleccionada!.idCategoria,
        imagenes: _imagenes,
      );

      final result = await productProvider.productService.crearProducto(
        authProvider.userId!,
        request,
      );
      exito = result.$1;
      mensaje = result.$2;
    }

    setState(() => _isLoading = false);

    if (mounted) {
      if (exito) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text(_isEditing ? '✅ Producto actualizado' : '✅ Producto creado'),
            backgroundColor: Colors.green,
          ),
        );

        // Recargar productos del vendedor si estamos en la pantalla de mis productos
        if (authProvider.userRole == 2) {
          await productProvider.refreshMisProductos(authProvider.userId!);
        }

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
  }

  Future<void> _seleccionarImagen() async {
    final XFile? imagen = await _picker.pickImage(
      source: ImageSource.gallery,
      imageQuality: 80,
      maxWidth: 1024,
    );

    if (imagen == null) return;

    setState(() => _isUploadingImage = true);

    final url = await _imagenService.subirImagen(File(imagen.path));

    setState(() => _isUploadingImage = false);

    if (url != null) {
      setState(() {
        _imagenes.add(CrearImagenRequest(
          url: url,
          orden: _imagenes.length + 1,
          principal: _imagenes.isEmpty, // la primera es principal automáticamente
        ));
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('✅ Imagen subida correctamente'),
          backgroundColor: Colors.green,
        ),
      );
    } else {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('❌ Error al subir imagen'),
          backgroundColor: Colors.red,
        ),
      );
    }
  }

  void _agregarImagen() {
    if (_urlImagenController.text.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Ingresa la URL de la imagen')),
      );
      return;
    }

    final orden = int.tryParse(_ordenController.text) ?? (_imagenes.length + 1);

    setState(() {
      _imagenes.add(CrearImagenRequest(
        url: _urlImagenController.text.trim(),
        orden: orden,
        principal: _esPrincipal,
      ));
      _urlImagenController.clear();
      _ordenController.clear();
      _esPrincipal = false;
    });

    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        content: Text('✅ Imagen agregada'),
        backgroundColor: Colors.green,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final productProvider = Provider.of<ProductProvider>(context);
    final categorias = productProvider.categorias;
    final isLoadingCategorias = productProvider.isLoadingCategorias;
    final categoriasError = productProvider.categoriasError;

    return Scaffold(
      appBar: AppBar(
        title: Text(_isEditing ? 'Editar Producto' : 'Publicar Producto'),
        centerTitle: true,
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              // Nombre
              TextFormField(
                controller: _nombreController,
                decoration: const InputDecoration(
                  labelText: 'Nombre del producto *',
                  hintText: 'Ej: Tomates frescos',
                  border: OutlineInputBorder(),
                ),
                validator: (value) {
                  if (value == null || value.isEmpty) {
                    return 'El nombre es obligatorio';
                  }
                  return null;
                },
              ),
              const SizedBox(height: 16),

              // Descripción
              TextFormField(
                controller: _descripcionController,
                decoration: const InputDecoration(
                  labelText: 'Descripción (opcional)',
                  hintText: 'Describe tu producto...',
                  border: OutlineInputBorder(),
                ),
                maxLines: 3,
              ),
              const SizedBox(height: 16),

              // Categoría (dinámica)
              if (isLoadingCategorias)
                const Padding(
                  padding: EdgeInsets.symmetric(vertical: 12),
                  child: Center(child: CircularProgressIndicator()),
                )
              else if (categoriasError != null)
                Column(
                  children: [
                    Text(
                      categoriasError!,
                      style: const TextStyle(color: Colors.red),
                    ),
                    const SizedBox(height: 8),
                    ElevatedButton(
                      onPressed: () => productProvider.loadCategorias(),
                      child: const Text('Reintentar'),
                    ),
                  ],
                )
              else
                DropdownButtonFormField<Categoria>(
                  value: _categoriaSeleccionada,
                  decoration: const InputDecoration(
                    labelText: 'Categoría *',
                    border: OutlineInputBorder(),
                  ),
                  items: categorias
                      .map((cat) => DropdownMenuItem(
                    value: cat,
                    child: Text(cat.nombre),
                  ))
                      .toList(),
                  onChanged: (value) {
                    setState(() => _categoriaSeleccionada = value);
                  },
                  validator: (value) {
                    if (value == null) {
                      return 'Selecciona una categoría';
                    }
                    return null;
                  },
                ),
              const SizedBox(height: 16),

              // Precio
              TextFormField(
                controller: _precioController,
                decoration: const InputDecoration(
                  labelText: 'Precio *',
                  hintText: '0.00',
                  prefixText: '\$ ',
                  border: OutlineInputBorder(),
                ),
                keyboardType: const TextInputType.numberWithOptions(decimal: true),
                validator: (value) {
                  if (value == null || value.isEmpty) {
                    return 'El precio es obligatorio';
                  }
                  if (double.tryParse(value) == null || double.parse(value) <= 0) {
                    return 'Ingresa un precio válido';
                  }
                  return null;
                },
              ),
              const SizedBox(height: 16),

              // Existencias
              TextFormField(
                controller: _existenciasController,
                decoration: const InputDecoration(
                  labelText: 'Existencias *',
                  hintText: '0',
                  border: OutlineInputBorder(),
                ),
                keyboardType: TextInputType.number,
                validator: (value) {
                  if (value == null || value.isEmpty) {
                    return 'Las existencias son obligatorias';
                  }
                  if (int.tryParse(value) == null || int.parse(value) < 0) {
                    return 'Ingresa un número válido';
                  }
                  return null;
                },
              ),
              const SizedBox(height: 24),

              // Sección de imágenes
              Text(
                'Imágenes (opcional)',
                style: Theme.of(context).textTheme.titleMedium,
              ),
              const SizedBox(height: 12),

              // Botón para subir desde galería
              SizedBox(
                width: double.infinity,
                child: OutlinedButton.icon(
                  onPressed: _isUploadingImage ? null : _seleccionarImagen,
                  icon: _isUploadingImage
                      ? const SizedBox(
                    width: 16,
                    height: 16,
                    child: CircularProgressIndicator(strokeWidth: 2),
                  )
                      : const Icon(Icons.photo_library),
                  label: Text(_isUploadingImage ? 'Subiendo...' : 'Seleccionar de galería'),
                ),
              ),
              const SizedBox(height: 12),

              // Divisor
              Row(
                children: [
                  Expanded(child: Divider(color: Colors.grey[300])),
                  Padding(
                    padding: const EdgeInsets.symmetric(horizontal: 8),
                    child: Text('o usa URL', style: TextStyle(color: Colors.grey[500], fontSize: 12)),
                  ),
                  Expanded(child: Divider(color: Colors.grey[300])),
                ],
              ),
              const SizedBox(height: 12),

              // Campo para URL de imagen (mantiene el existente)
              TextFormField(
                controller: _urlImagenController,
                decoration: const InputDecoration(
                  labelText: 'URL de imagen',
                  hintText: 'https://ejemplo.com/imagen.jpg',
                  border: OutlineInputBorder(),
                ),
              ),
              const SizedBox(height: 12),

              // Campo para orden
              TextFormField(
                controller: _ordenController,
                decoration: const InputDecoration(
                  labelText: 'Orden',
                  hintText: '1',
                  border: OutlineInputBorder(),
                ),
                keyboardType: TextInputType.number,
              ),
              const SizedBox(height: 12),

              // Checkbox principal
              CheckboxListTile(
                title: const Text('¿Es la imagen principal?'),
                value: _esPrincipal,
                onChanged: (value) {
                  setState(() => _esPrincipal = value ?? false);
                },
              ),
              const SizedBox(height: 12),

              // Botón agregar imagen por URL
              ElevatedButton.icon(
                onPressed: _agregarImagen,
                icon: const Icon(Icons.link),
                label: const Text('Agregar por URL'),
              ),

              // Lista de imágenes agregadas
              if (_imagenes.isNotEmpty)
                Container(
                  decoration: BoxDecoration(
                    border: Border.all(color: Colors.grey[300]!),
                    borderRadius: BorderRadius.circular(8),
                  ),
                  child: ListView.builder(
                    shrinkWrap: true,
                    physics: const NeverScrollableScrollPhysics(),
                    itemCount: _imagenes.length,
                    itemBuilder: (context, index) {
                      final imagen = _imagenes[index];
                      return ListTile(
                        leading: const Icon(Icons.image),
                        title: Text(
                          imagen.url,
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                        ),
                        subtitle: Text(
                          'Orden: ${imagen.orden}${imagen.principal ? ' (Principal)' : ''}',
                        ),
                        trailing: IconButton(
                          icon: const Icon(Icons.delete, color: Colors.red),
                          onPressed: () {
                            setState(() => _imagenes.removeAt(index));
                            ScaffoldMessenger.of(context).showSnackBar(
                              const SnackBar(
                                content: Text('Imagen eliminada'),
                                duration: Duration(seconds: 1),
                              ),
                            );
                          },
                        ),
                      );
                    },
                  ),
                ),

              const SizedBox(height: 24),

              // Botón guardar
              ElevatedButton(
                onPressed: _isLoading ? null : _guardarProducto,
                child: _isLoading
                    ? const SizedBox(
                  height: 20,
                  width: 20,
                  child: CircularProgressIndicator(strokeWidth: 2),
                )
                    : Text(_isEditing ? 'Actualizar Producto' : 'Publicar Producto'),
              ),
            ],
          ),
        ),
      ),
    );
  }
}