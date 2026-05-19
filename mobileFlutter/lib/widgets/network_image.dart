import 'package:flutter/material.dart';
import '../config/app_config.dart';

class NetworkImageWidget extends StatelessWidget {
  final String? imageUrl;
  final double? height;
  final double? width;
  final BoxFit fit;
  final double borderRadius;

  const NetworkImageWidget({
    Key? key,
    required this.imageUrl,
    this.height,
    this.width,
    this.fit = BoxFit.cover,
    this.borderRadius = 0,
  }) : super(key: key);

  @override
  Widget build(BuildContext context) {
    final url = _getFullUrl();

    if (url == null || url.isEmpty) {
      return _buildPlaceholder();
    }

    return ClipRRect(
      borderRadius: BorderRadius.circular(borderRadius),
      child: Image.network(
        url,
        height: height,
        width: width,
        fit: fit,
        loadingBuilder: (context, child, loadingProgress) {
          if (loadingProgress == null) return child;
          return Container(
            height: height,
            width: width,
            color: Colors.grey[200],
            child: const Center(
              child: CircularProgressIndicator(strokeWidth: 2),
            ),
          );
        },
        errorBuilder: (context, error, stackTrace) {
          print('Error cargando imagen: $url - $error');
          return _buildPlaceholder();
        },
      ),
    );
  }

  String? _getFullUrl() {
    if (imageUrl == null || imageUrl!.isEmpty) return null;

    if (imageUrl!.startsWith('http')) {
      return imageUrl;
    }

    if (imageUrl!.startsWith('/uploads/')) {
      return '${AppConfig.imageBaseUrl}$imageUrl';
    }

    return '${AppConfig.imageBaseUrl}/uploads/productos/$imageUrl';
  }

  Widget _buildPlaceholder() {
    return Container(
      height: height,
      width: width,
      color: Colors.grey[200],
      child: const Icon(
        Icons.image_not_supported,
        size: 40,
        color: Colors.grey,
      ),
    );
  }
}