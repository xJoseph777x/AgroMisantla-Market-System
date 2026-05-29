-- ===================================================================
-- MARKET SYSTEM - Script de Base de Datos SQL Server
-- AgroMisantla - Plataforma de comercio agricola local
-- ===================================================================
-- Cambios respecto a la version anterior:
--   + Tabla TipoTelefono (catalogo de tipos de telefono)
--   + Tabla Direccion (direcciones separadas, ligadas a Persona)
--   * Telefono.tipo VARCHAR -> Telefono.tipoId INT (FK a TipoTelefono)
--   * Vendedor: eliminado campo ubicacion (ahora en Direccion)
--   * Cliente: eliminados campos direccion y ciudad (ahora en Direccion)
-- ===================================================================

CREATE DATABASE market_db;
GO
USE market_db;
GO

-- ===================================================================
-- 1. TABLA ROL
-- ===================================================================
CREATE TABLE Rol (
    idRol       INT IDENTITY(1,1) PRIMARY KEY,
    nombre      VARCHAR(50)  NOT NULL UNIQUE,
    permisos    VARCHAR(MAX) NOT NULL,  -- JSON con lista de permisos
    activo      BIT          NOT NULL DEFAULT 1,
    CONSTRAINT CK_Rol_Nombre CHECK (LEN(nombre) > 0)
);
GO

-- ===================================================================
-- 2. TABLA PERSONA (base para todos los usuarios)
-- ===================================================================
CREATE TABLE Persona (
    idPersona     INT IDENTITY(1,1) PRIMARY KEY,
    nombre        VARCHAR(100) NOT NULL,
    apellido      VARCHAR(100) NOT NULL,
    rolId         INT          NOT NULL,
    fechaCreacion DATE         NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_Persona_Rol    FOREIGN KEY (rolId) REFERENCES Rol(idRol),
    CONSTRAINT CK_Persona_Nombre CHECK (LEN(nombre) > 0 AND LEN(apellido) > 0)
);
GO

-- ===================================================================
-- 3. TABLA USUARIO (login y autenticacion)
-- ===================================================================
CREATE TABLE Usuario (
    idUsuario INT IDENTITY(1,1) PRIMARY KEY,
    idPersona INT          NOT NULL UNIQUE,
    correo    VARCHAR(120) NOT NULL UNIQUE,
    contrasena VARCHAR(255) NOT NULL,
    activo    BIT          NOT NULL DEFAULT 1,
    CONSTRAINT FK_Usuario_Persona FOREIGN KEY (idPersona) REFERENCES Persona(idPersona) ON DELETE CASCADE,
    CONSTRAINT CK_Usuario_Correo  CHECK (correo LIKE '%@%.%')
);
GO

-- ===================================================================
-- 4. TABLA TIPO_TELEFONO (catalogo de tipos de telefono)
-- ===================================================================
CREATE TABLE TipoTelefono (
    idTipoTelefono INT IDENTITY(1,1) PRIMARY KEY,
    nombre         VARCHAR(30)  NOT NULL UNIQUE,
    descripcion    VARCHAR(100),
    CONSTRAINT CK_TipoTelefono_Nombre CHECK (LEN(nombre) > 0)
);
GO

-- ===================================================================
-- 5. TABLA TELEFONO (un usuario puede tener multiples telefonos)
-- ===================================================================
CREATE TABLE Telefono (
    idTelefono INT IDENTITY(1,1) PRIMARY KEY,
    idPersona  INT         NOT NULL,
    numero     VARCHAR(20) NOT NULL,
    tipoId     INT         NOT NULL,
    CONSTRAINT FK_Telefono_Persona FOREIGN KEY (idPersona) REFERENCES Persona(idPersona) ON DELETE CASCADE,
    CONSTRAINT FK_Telefono_Tipo    FOREIGN KEY (tipoId)    REFERENCES TipoTelefono(idTipoTelefono)
);
GO

-- ===================================================================
-- 6. TABLA DIRECCION (multiples direcciones por persona)
-- ===================================================================
CREATE TABLE Direccion (
    idDireccion INT IDENTITY(1,1) PRIMARY KEY,
    idPersona   INT          NOT NULL,
    calle       VARCHAR(200),
    municipio   VARCHAR(100) NOT NULL,
    ciudad      VARCHAR(100),
    estado      VARCHAR(100),
    referencia  VARCHAR(200),
    principal   BIT          NOT NULL DEFAULT 0,
    CONSTRAINT FK_Direccion_Persona   FOREIGN KEY (idPersona) REFERENCES Persona(idPersona) ON DELETE CASCADE,
    CONSTRAINT CK_Direccion_Municipio CHECK (LEN(municipio) > 0)
);
GO

-- ===================================================================
-- 7. TABLA VENDEDOR (agricultor / productor)
-- ===================================================================
CREATE TABLE Vendedor (
    idVendedor  INT IDENTITY(1,1) PRIMARY KEY,
    idPersona   INT          NOT NULL UNIQUE,
    descripcion VARCHAR(500),
    verificado  BIT          NOT NULL DEFAULT 0,
    CONSTRAINT FK_Vendedor_Persona FOREIGN KEY (idPersona) REFERENCES Persona(idPersona) ON DELETE CASCADE
);
GO

-- ===================================================================
-- 8. TABLA CLIENTE (comprador / usuario final)
-- ===================================================================
CREATE TABLE Cliente (
    idCliente INT IDENTITY(1,1) PRIMARY KEY,
    idPersona INT NOT NULL UNIQUE,
    activo    BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Cliente_Persona FOREIGN KEY (idPersona) REFERENCES Persona(idPersona) ON DELETE CASCADE
);
GO

-- ===================================================================
-- 9. TABLA CATEGORIA (clasificacion de productos)
-- ===================================================================
CREATE TABLE Categoria (
    idCategoria INT IDENTITY(1,1) PRIMARY KEY,
    nombre      VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(500),
    activo      BIT          NOT NULL DEFAULT 1,
    CONSTRAINT CK_Categoria_Nombre CHECK (LEN(nombre) > 0)
);
GO

-- ===================================================================
-- 10. TABLA PRODUCTO (publicaciones de los vendedores)
-- ===================================================================
CREATE TABLE Producto (
    idProducto   INT IDENTITY(1,1) PRIMARY KEY,
    nombre       VARCHAR(150)   NOT NULL,
    descripcion  VARCHAR(1000),
    precio       DECIMAL(10,2)  NOT NULL,
    existencias  INT            NOT NULL DEFAULT 0,
    vendedorId   INT            NOT NULL,
    categoriaId  INT            NOT NULL,
    activo       VARCHAR(50)    NOT NULL DEFAULT 'disponible',  -- disponible | agotado | descontinuado
    fechaCreacion DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_Producto_Vendedor   FOREIGN KEY (vendedorId)  REFERENCES Vendedor(idVendedor) ON DELETE CASCADE,
    CONSTRAINT FK_Producto_Categoria  FOREIGN KEY (categoriaId) REFERENCES Categoria(idCategoria),
    CONSTRAINT CK_Producto_Precio     CHECK (precio > 0),
    CONSTRAINT CK_Producto_Existencias CHECK (existencias >= 0),
    CONSTRAINT CK_Producto_Activo     CHECK (activo IN ('disponible', 'agotado', 'descontinuado'))
);
GO

-- ===================================================================
-- 11. TABLA IMAGEN (multiples imagenes por producto)
-- ===================================================================
CREATE TABLE Imagen (
    idImagen  INT IDENTITY(1,1) PRIMARY KEY,
    productId INT          NOT NULL,
    url       VARCHAR(500) NOT NULL,
    orden     INT          NOT NULL DEFAULT 1,
    principal BIT          NOT NULL DEFAULT 0,
    CONSTRAINT FK_Imagen_Producto FOREIGN KEY (productId) REFERENCES Producto(idProducto) ON DELETE CASCADE,
    CONSTRAINT CK_Imagen_Orden    CHECK (orden > 0)
);
GO

-- ===================================================================
-- 12. TABLA MENSAJE (chat entre usuarios)
-- ===================================================================
CREATE TABLE Mensaje (
    idMensaje      INT IDENTITY(1,1) PRIMARY KEY,
    remitenteId    INT           NOT NULL,
    destinatarioId INT           NOT NULL,
    contenido      VARCHAR(2000) NOT NULL,
    leido          BIT           NOT NULL DEFAULT 0,
    fechaEnvio     DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Mensaje_Remitente    FOREIGN KEY (remitenteId)    REFERENCES Usuario(idUsuario) ON DELETE CASCADE,
    CONSTRAINT FK_Mensaje_Destinatario FOREIGN KEY (destinatarioId) REFERENCES Usuario(idUsuario) ON DELETE NO ACTION,
    CONSTRAINT CK_Mensaje_Contenido    CHECK (LEN(contenido) > 0),
    CONSTRAINT CK_Mensaje_Usuarios     CHECK (remitenteId <> destinatarioId)
);
GO

-- ===================================================================
-- 13. TABLA RESENIA (ratings y comentarios de productos)
-- ===================================================================
CREATE TABLE Resenia (
    idResenia    INT IDENTITY(1,1) PRIMARY KEY,
    productId    INT           NOT NULL,
    usuarioId    INT           NOT NULL,
    rating       INT           NOT NULL,
    comentario   VARCHAR(1000),
    fechaCreacion DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Resenia_Producto FOREIGN KEY (productId)  REFERENCES Producto(idProducto) ON DELETE CASCADE,
    CONSTRAINT FK_Resenia_Usuario  FOREIGN KEY (usuarioId)  REFERENCES Usuario(idUsuario)   ON DELETE NO ACTION,
    CONSTRAINT CK_Resenia_Rating   CHECK (rating BETWEEN 1 AND 5)
);
GO

-- ===================================================================
-- 14. TABLA ESTADO_REPORTE (catalogo de estados para reportes)
-- ===================================================================
CREATE TABLE EstadoReporte (
    idEstado    INT IDENTITY(1,1) PRIMARY KEY,
    nombre      VARCHAR(50)  NOT NULL UNIQUE,
    descripcion VARCHAR(200),
    CONSTRAINT CK_EstadoReporte_Nombre CHECK (LEN(nombre) > 0)
);
GO

-- ===================================================================
-- 15. TABLA REPORTE_VENDEDOR (reportes por conducta)
-- ===================================================================
CREATE TABLE ReporteVendedor (
    idReporte       INT IDENTITY(1,1) PRIMARY KEY,
    vendedorId      INT           NOT NULL,
    reportadoPorId  INT           NOT NULL,
    motivo          VARCHAR(100)  NOT NULL,
    descripcion     VARCHAR(1000) NOT NULL,
    estadoId        INT           NOT NULL DEFAULT 1,  -- 1 = pendiente
    fechaReporte    DATETIME      NOT NULL DEFAULT GETDATE(),
    fechaResolucion DATETIME,
    CONSTRAINT FK_ReporteVendedor_Vendedor FOREIGN KEY (vendedorId)     REFERENCES Vendedor(idVendedor)       ON DELETE CASCADE,
    CONSTRAINT FK_ReporteVendedor_Usuario  FOREIGN KEY (reportadoPorId) REFERENCES Usuario(idUsuario)         ON DELETE NO ACTION,
    CONSTRAINT FK_ReporteVendedor_Estado   FOREIGN KEY (estadoId)       REFERENCES EstadoReporte(idEstado),
    CONSTRAINT CK_ReporteVendedor_Motivo   CHECK (LEN(motivo) > 0)
);
GO

-- ===================================================================
-- INDICES PARA OPTIMIZACION DE CONSULTAS
-- ===================================================================
CREATE INDEX IX_Usuario_Correo         ON Usuario(correo);
CREATE INDEX IX_Telefono_Persona       ON Telefono(idPersona);
CREATE INDEX IX_Direccion_Persona      ON Direccion(idPersona);
CREATE INDEX IX_Producto_Vendedor      ON Producto(vendedorId);
CREATE INDEX IX_Producto_Categoria     ON Producto(categoriaId);
CREATE INDEX IX_Mensaje_Remitente      ON Mensaje(remitenteId);
CREATE INDEX IX_Mensaje_Destinatario   ON Mensaje(destinatarioId);
CREATE INDEX IX_Resenia_Producto       ON Resenia(productId);
CREATE INDEX IX_ReporteVendedor_Vendedor ON ReporteVendedor(vendedorId);
GO

-- ===================================================================
-- INSERCION DE DATOS INICIALES
-- ===================================================================

-- Roles del sistema
INSERT INTO Rol (nombre, permisos, activo) VALUES
('admin',      '["gestionar_usuarios","gestionar_productos","gestionar_reportes","ver_estadisticas"]', 1),
('agricultor', '["publicar_productos","ver_ventas","responder_mensajes","recibir_reportes"]',          1),
('cliente',    '["ver_productos","buscar","enviar_mensajes","escribir_resenas"]',                      1);
GO

-- Personas
INSERT INTO Persona (nombre, apellido, rolId) VALUES
('Milton',    'David',  2),   -- idPersona 1, Agricultor
('Hector',    'Herrera',3),   -- idPersona 2, Cliente
('Angel',     'Marti',  2),   -- idPersona 3, Agricultor
('Josue',     'Cano',   3),   -- idPersona 4, Cliente
('xJoseph777x','Admin', 1);   -- idPersona 5, Admin
GO

-- Usuarios (login)
INSERT INTO Usuario (idPersona, correo, contrasena, activo) VALUES
(1, 'usuario1@example.com',           'hashed_password_123',   1),
(2, 'usuario2@example.com',              'hashed_password_456',   1),
(3, 'usuario3@example.com',               'hashed_password_789',   1),
(4, 'usuario4@example.com',            'hashed_password_101',   1),
(5, 'admin@example.com','hashed_password_admin', 1);
GO

-- Tipos de telefono (catalogo)
INSERT INTO TipoTelefono (nombre, descripcion) VALUES
('celular', 'Telefono movil personal'),
('casa',    'Telefono fijo residencial'),
('oficina', 'Telefono de oficina o negocio'),
('otro',    'Otro tipo de telefono');
GO

-- Telefonos (usa idTipoTelefono en lugar de string)
-- idTipoTelefono: 1=celular, 2=casa, 3=oficina, 4=otro
INSERT INTO Telefono (idPersona, numero, tipoId) VALUES
(1, '3001234567', 1),  -- Milton: celular
(1, '6015678901', 2),  -- Milton: casa
(2, '3159876543', 1),  -- Hector: celular
(3, '3105551234', 1),  -- Angel: celular
(4, '6021112222', 2);  -- Josue: casa
GO

-- Direcciones (tabla nueva, reemplaza ubicacion/direccion/ciudad en Vendedor y Cliente)
INSERT INTO Direccion (idPersona, calle, municipio, ciudad, estado, referencia, principal) VALUES
(1, NULL,              'Teziutlan',  'Teziutlan',            'Puebla',   'Cerca del mercado central',  1),
(2, 'Calle Principal 123', 'Cholula','San Andres Cholula',   'Puebla',   NULL,                         1),
(3, NULL,              'Cuetzalan',  'Cuetzalan del Progreso','Puebla',  'Zona rural norte',            1),
(4, 'Avenida Central 456','Yecuatla','Yecuatla',             'Veracruz', NULL,                         1);
GO

-- Vendedores (sin campo ubicacion, ahora en Direccion)
INSERT INTO Vendedor (idPersona, descripcion, verificado) VALUES
(1, 'Productor de tomates y vegetales frescos', 1),
(3, 'Cultivo de maiz y granos diversos',        0);
GO

-- Clientes (sin campos direccion/ciudad, ahora en Direccion)
INSERT INTO Cliente (idPersona, activo) VALUES
(2, 1),
(4, 1);
GO

-- Categorias
INSERT INTO Categoria (nombre, descripcion, activo) VALUES
('Frutas',   'Frutas frescas y de temporada',  1),
('Vegetales','Verduras y hortalizas',           1),
('Granos',   'Cereales y granos diversos',      1),
('Lacteos',  'Productos lacteos frescos',       1);
GO

-- Productos
-- vendedorId 1 = Milton David, vendedorId 2 = Angel Marti
-- categoriaId: 1=Frutas, 2=Vegetales, 3=Granos, 4=Lacteos
INSERT INTO Producto (nombre, descripcion, precio, existencias, vendedorId, categoriaId, activo) VALUES
('Tomates frescos', 'Tomates rojos de excelente calidad',        25.50, 100, 1, 2, 'disponible'),
('Manzanas rojas',  'Manzanas criadas naturalmente',             30.00,  50, 1, 1, 'disponible'),
('Maiz amarillo',   'Maiz de temporada, libre de pesticidas',    15.00,   0, 2, 3, 'agotado'),
('Papas blancas',   'Papas frescas de cultivo local',            12.00, 150, 1, 2, 'disponible');
GO

-- Imagenes
INSERT INTO Imagen (productId, url, orden, principal) VALUES
(1, 'https://cdn.example.com/tomates_1.jpg',  1, 1),
(1, 'https://cdn.example.com/tomates_2.jpg',  2, 0),
(2, 'https://cdn.example.com/manzanas_1.jpg', 1, 1),
(3, 'https://cdn.example.com/maiz_1.jpg',     1, 1),
(4, 'https://cdn.example.com/papas_1.jpg',    1, 1);
GO

-- Estados de reporte (catalogo)
INSERT INTO EstadoReporte (nombre, descripcion) VALUES
('pendiente',   'Reporte recibido, en espera de revision'),
('en_revision', 'Reporte siendo investigado'),
('resuelto',    'Reporte resuelto satisfactoriamente'),
('rechazado',   'Reporte rechazado por falta de evidencia');
GO

-- Reseñas
-- usuarioId 2 = Hector, usuarioId 4 = Josue
INSERT INTO Resenia (productId, usuarioId, rating, comentario) VALUES
(1, 2, 5, 'Excelente calidad, muy frescos los tomates'),
(1, 4, 4, 'Buenos tomates, llegaron rapido'),
(2, 2, 5, 'Manzanas deliciosas, las recomiendo'),
(3, 4, 3, 'Maiz bien pero podria ser mas fresco');
GO

-- Mensajes (chat)
-- remitenteId/destinatarioId son idUsuario
INSERT INTO Mensaje (remitenteId, destinatarioId, contenido, leido) VALUES
(2, 1, '¿Todavia tienes tomates disponibles?',           1),
(1, 2, 'Si, tengo 100 kg. ¿Cuantos necesitas?',          0),
(2, 1, 'Me gustarian 10 kg. ¿Cual es el precio total?',  0),
(4, 3, 'Hola, ¿de donde es tu maiz?',                    1);
GO

-- Reportes de vendedores
-- vendedorId 1 = Milton, vendedorId 2 = Angel
-- reportadoPorId es idUsuario: 2=Hector, 4=Josue
INSERT INTO ReporteVendedor (vendedorId, reportadoPorId, motivo, descripcion, estadoId) VALUES
(1, 4, 'Producto dañado',   'Recibi tomates en mal estado, no son como en las fotos.', 1),
(2, 2, 'Envio retrasado',   'El maiz nunca llego despues de 2 semanas.',                2);
GO

-- ===================================================================
-- VERIFICACION
-- ===================================================================
PRINT '=============================================';
PRINT 'BASE DE DATOS CREADA EXITOSAMENTE';
PRINT '=============================================';
PRINT '15 Tablas creadas';
PRINT '  - TipoTelefono: catalogo de tipos de telefono';
PRINT '  - Direccion: tabla de direcciones por persona';
PRINT '  - Modificadas: Telefono, Vendedor, Cliente';
PRINT '3 Roles | 5 Personas | 5 Usuarios';
PRINT '4 Tipos de telefono | 5 Telefonos | 4 Direcciones';
PRINT '2 Vendedores | 2 Clientes';
PRINT '4 Categorias | 4 Productos | 5 Imagenes';
PRINT '4 Resenas | 4 Mensajes | 2 Reportes';
PRINT '=============================================';
GO

-- Verificaciones
SELECT 'Personas por Rol' AS Verificacion;
SELECT r.nombre AS Rol, COUNT(p.idPersona) AS Total
FROM Rol r
LEFT JOIN Persona p ON r.idRol = p.rolId
GROUP BY r.nombre;
GO

SELECT 'Telefonos por TipoTelefono' AS Verificacion;
SELECT t.nombre AS Tipo, COUNT(tel.idTelefono) AS Total
FROM TipoTelefono t
LEFT JOIN Telefono tel ON t.idTipoTelefono = tel.tipoId
GROUP BY t.nombre;
GO

SELECT 'Direcciones por Persona' AS Verificacion;
SELECT p.nombre + ' ' + p.apellido AS Persona,
       d.municipio, d.ciudad, d.estado, d.principal
FROM Direccion d
JOIN Persona p ON d.idPersona = p.idPersona
ORDER BY p.idPersona;
GO

SELECT 'Productos por Categoria' AS Verificacion;
SELECT c.nombre AS Categoria, COUNT(p.idProducto) AS Total
FROM Categoria c
LEFT JOIN Producto p ON c.idCategoria = p.categoriaId
GROUP BY c.nombre;
GO

SELECT 'Promedio de rating por Producto' AS Verificacion;
SELECT p.nombre,
       AVG(CAST(r.rating AS FLOAT)) AS PromedioRating,
       COUNT(r.idResenia) AS TotalResenas
FROM Producto p
LEFT JOIN Resenia r ON p.idProducto = r.productId
GROUP BY p.nombre;
GO

-- Tabla para los reportes de VENEDORES a CLIENTES
CREATE TABLE ReporteCliente (
    idReporte       INT IDENTITY(1,1) PRIMARY KEY,
    clienteId       INT NOT NULL,
    reportadoPorId  INT NOT NULL,
    motivo          VARCHAR(100) NOT NULL,
    descripcion     VARCHAR(1000) NULL,
    estadoId        INT NOT NULL DEFAULT 1,
    fechaReporte    DATETIME NOT NULL DEFAULT GETDATE(),
    fechaResolucion DATETIME NULL,
    
    CONSTRAINT FK_ReporteCliente_Cliente FOREIGN KEY (clienteId) 
        REFERENCES Cliente(idCliente) ON DELETE CASCADE,
    
    CONSTRAINT FK_ReporteCliente_Usuario FOREIGN KEY (reportadoPorId) 
        REFERENCES Usuario(idUsuario) ON DELETE NO ACTION,
    
    CONSTRAINT FK_ReporteCliente_Estado FOREIGN KEY (estadoId) 
        REFERENCES EstadoReporte(idEstado)
);
GO

CREATE INDEX IX_ReporteCliente_clienteId ON ReporteCliente(clienteId);
CREATE INDEX IX_ReporteCliente_reportadoPorId ON ReporteCliente(reportadoPorId);
CREATE INDEX IX_ReporteCliente_estadoId ON ReporteCliente(estadoId);
GO