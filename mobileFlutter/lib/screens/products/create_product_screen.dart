import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../providers/auth_provider.dart';
import '../../providers/product_provider.dart';
import '../../models/product_models.dart';

class CreateProductScreen extends StatefulWidget {
  const CreateProductScreen({Key? key}) : super(key: key);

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

  String? _categoriaSeleccionada;
  List<CrearImagenRequest> _imagenes = [];
  bool _esPrincipal = false;
  bool _isLoading = false;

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

  Future<void> _crearProducto() async {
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

    // Obtener el ID de la categoría
    final categoriaId = Categorias.lista.indexOf(_categoriaSeleccionada!) + 1;

    final request = CrearProductoRequest(
      nombre: _nombreController.text.trim(),
      descripcion: _descripcionController.text.trim().isEmpty
          ? null
          : _descripcionController.text.trim(),
      precio: double.parse(_precioController.text),
      existencias: int.parse(_existenciasController.text),
      categoriaId: categoriaId,
      imagenes: _imagenes,
    );

    final (exito, mensaje, datos) = await productProvider.productService.crearProducto(
      authProvider.userId!,
      request,
    );

    setState(() => _isLoading = false);

    if (mounted) {
      if (exito) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('✅ ${datos?.nombre} creado exitosamente'),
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
    return Scaffold(
      appBar: AppBar(
        title: const Text('Publicar Producto'),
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

              // Categoría
              DropdownButtonFormField<String>(
                value: _categoriaSeleccionada,
                decoration: const InputDecoration(
                  labelText: 'Categoría *',
                  border: OutlineInputBorder(),
                ),
                items: Categorias.lista
                    .map((cat) => DropdownMenuItem(
                  value: cat,
                  child: Text(cat),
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

              // Campo para URL de imagen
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

              // Botón agregar imagen
              ElevatedButton.icon(
                onPressed: _agregarImagen,
                icon: const Icon(Icons.image),
                label: const Text('Agregar imagen'),
              ),
              const SizedBox(height: 12),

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

              // Botón crear
              ElevatedButton(
                onPressed: _isLoading ? null : _crearProducto,
                child: _isLoading
                    ? const SizedBox(
                  height: 20,
                  width: 20,
                  child: CircularProgressIndicator(strokeWidth: 2),
                )
                    : const Text('Publicar Producto'),
              ),
            ],
          ),
        ),
      ),
    );
  }
}