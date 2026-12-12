# AgroMisantla — Market System

Plataforma de comercio agrícola local que conecta a agricultores con clientes de la región de Misantla. Incluye una API REST, una app móvil y un panel web de administración.

> **Estado del proyecto:** proyecto finalizado y archivado. Ya no está desplegado ni recibe mantenimiento. El código se conserva como portafolio.

## Funcionalidades

**App móvil (clientes y agricultores)**
- Registro e inicio de sesión con JWT
- Catálogo de productos con búsqueda por nombre, categoría y ubicación
- Publicación y gestión de productos propios, con imágenes
- Chat en tiempo real entre cliente y vendedor
- Perfil de usuario

**Panel web (administración)**
- Dashboard con resumen general
- Gestión de agricultores, categorías y publicaciones
- Reportes de clientes y vendedores

## Tecnologías

| Capa | Tecnologías |
|------|-------------|
| API | ASP.NET Core 8 (C#), Entity Framework Core, SQL Server |
| Autenticación | JWT Bearer |
| Tiempo real | SignalR |
| Imágenes | Azure Blob Storage |
| App móvil | Flutter (Provider, Dio, flutter_secure_storage, signalr_netcore) |
| Panel web | HTML, CSS y JavaScript |
| Base de datos | SQL Server, 15 tablas |

## Estructura

```
backend/MarketSystemAPI   API REST (controladores, servicios, modelos, hub de SignalR)
mobileFlutter             App móvil en Flutter
frontend                  Panel web de administración
database/schema          Script SQL de la base de datos
docs                      Documentación y diagramas
```

## Cómo ejecutarlo

### Requisitos
- .NET SDK 8
- SQL Server
- Flutter SDK (para la app móvil)
- Una cuenta de Azure Storage (solo para subir imágenes)

### 1. Base de datos
Ejecuta `database/schema/sql_script` en SQL Server. Crea la base `market_db` con sus tablas y datos de ejemplo.

### 2. API
El repositorio no incluye credenciales. Configura estos valores en `appsettings.Development.json` o con variables de entorno:

```json
{
  "ConnectionStrings": { "DefaultConnection": "Server=localhost;Database=market_db;Integrated Security=True;TrustServerCertificate=True;" },
  "AzureStorage": { "ConnectionString": "<tu cadena de Azure Storage>", "ContainerName": "productos" },
  "Jwt": { "Key": "<una clave larga y aleatoria>", "Issuer": "MarketSystemAPI", "Audience": "MarketSystemApp" }
}
```

```bash
cd backend/MarketSystemAPI
dotnet run
```

En modo Development, Swagger queda disponible en `/swagger`.

### 3. App móvil
Cambia la URL de la API en `mobileFlutter/lib/config/app_config.dart` y ejecuta:

```bash
cd mobileFlutter
flutter pub get
flutter run
```

### 4. Panel web
Cambia `API_BASE` en `frontend/scripts/config.js` y `frontend/scripts/login.js`, y abre `frontend/index.html` con un servidor estático.

## Seguridad

- Los endpoints de mensajes, imágenes y escritura de productos exigen JWT.
- La identidad del usuario se toma del token, no de los datos que envía el cliente.
- Cada vendedor solo puede modificar o eliminar sus propios productos.
- CORS limitado a orígenes conocidos, y Swagger solo en desarrollo.
- Los secretos no se guardan en el repositorio.

## Autores

- **Joseph (xJoseph777x)** — diseño y desarrollo de la API, base de datos, app móvil, pruebas y despliegue en Azure.
- **JKrlozz** — colaboración en el panel web de administración (HTML, CSS y JavaScript).
