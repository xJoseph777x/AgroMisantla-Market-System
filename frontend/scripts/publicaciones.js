// publicaciones.js - Gestion de publicaciones (Producto)
// Tablas relacionadas: Producto, Vendedor, Persona, Categoria, Imagen

// Verificar sesion
var sesionGuardada = sessionStorage.getItem('adminSesion');
if (!sesionGuardada) {
    window.location.href = 'login.html';
}

// Datos de prueba - se reemplazan con llamadas al backend
// Fuente: Producto JOIN Vendedor JOIN Persona JOIN Categoria
// Producto.activo = 'disponible' | 'agotado' | 'descontinuado'
var listaPublicaciones = [
    {
        idProducto: 1,
        nombre: 'Tomates frescos',
        descripcion: 'Tomates rojos de excelente calidad',
        precio: 25.50,
        existencias: 100,
        agricultor: 'Milton David',
        idVendedor: 1,
        categoria: 'Vegetales',
        idCategoria: 2,
        estado: 'disponible',
        fechaCreacion: '2026-04-20'
    },
    {
        idProducto: 2,
        nombre: 'Manzanas rojas',
        descripcion: 'Manzanas criadas naturalmente',
        precio: 30.00,
        existencias: 50,
        agricultor: 'Milton David',
        idVendedor: 1,
        categoria: 'Frutas',
        idCategoria: 1,
        estado: 'disponible',
        fechaCreacion: '2026-04-21'
    },
    {
        idProducto: 3,
        nombre: 'Maiz amarillo',
        descripcion: 'Maiz de temporada, libre de pesticidas',
        precio: 15.00,
        existencias: 0,
        agricultor: 'Angel Marti',
        idVendedor: 2,
        categoria: 'Granos',
        idCategoria: 3,
        estado: 'agotado',
        fechaCreacion: '2026-04-19'
    },
    {
        idProducto: 4,
        nombre: 'Papas blancas',
        descripcion: 'Papas frescas de cultivo local',
        precio: 12.00,
        existencias: 150,
        agricultor: 'Milton David',
        idVendedor: 1,
        categoria: 'Vegetales',
        idCategoria: 2,
        estado: 'disponible',
        fechaCreacion: '2026-04-22'
    }
];

function renderizarTablaPublicaciones(lista) {
    var tbody = document.getElementById('tablaPublicaciones');
    var html = '';

    document.getElementById('contadorPublicaciones').textContent = lista.length + ' publicaciones';

    if (lista.length === 0) {
        html = '<tr><td colspan="9" class="mensajeVacio">No se encontraron publicaciones</td></tr>';
    } else {
        for (var i = 0; i < lista.length; i++) {
            var p = lista[i];
            var claseEstado = obtenerClaseEstado(p.estado);
            var puedeActivar = p.estado === 'descontinuado';
            var puedeDesactivar = p.estado === 'disponible' || p.estado === 'agotado';

            html += '<tr>';
            html += '<td>' + p.idProducto + '</td>';
            html += '<td>' + p.nombre + '</td>';
            html += '<td>' + p.agricultor + '</td>';
            html += '<td>' + p.categoria + '</td>';
            html += '<td>$' + p.precio.toFixed(2) + '</td>';
            html += '<td>' + p.existencias + '</td>';
            html += '<td>' + p.fechaCreacion + '</td>';
            html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + p.estado + '</span></td>';
            html += '<td>';
            html += '<button class="btn btnAzul btnPequeno" onclick="verDetallesPublicacion(' + p.idProducto + ')">Ver</button> ';
            if (puedeActivar) {
                html += '<button class="btn btnVerde btnPequeno" onclick="cambiarEstadoPublicacion(' + p.idProducto + ', \'disponible\')">Activar</button> ';
            }
            if (puedeDesactivar) {
                html += '<button class="btn btnNaranja btnPequeno" onclick="cambiarEstadoPublicacion(' + p.idProducto + ', \'descontinuado\')">Descontinuar</button> ';
            }
            html += '<button class="btn btnRojo btnPequeno" onclick="eliminarPublicacion(' + p.idProducto + ')">Eliminar</button>';
            html += '</td>';
            html += '</tr>';
        }
    }

    tbody.innerHTML = html;
}

function obtenerClaseEstado(estado) {
    if (estado === 'disponible') return 'activo';
    if (estado === 'agotado') return 'pendiente';
    if (estado === 'descontinuado') return 'inactivo';
    return '';
}

function filtrarPublicaciones() {
    var textoBusqueda = document.getElementById('buscarPublicacion').value.toLowerCase();
    var estadoSeleccionado = document.getElementById('filtroEstadoPublicacion').value;
    var categoriaSeleccionada = document.getElementById('filtroCategoria').value;

    var listaFiltrada = listaPublicaciones.filter(function(p) {
        var coincideTexto = p.nombre.toLowerCase().includes(textoBusqueda)
            || p.agricultor.toLowerCase().includes(textoBusqueda);
        var coincideEstado = estadoSeleccionado === '' || p.estado === estadoSeleccionado;
        var coincideCategoria = categoriaSeleccionada === '' || p.categoria === categoriaSeleccionada;
        return coincideTexto && coincideEstado && coincideCategoria;
    });

    renderizarTablaPublicaciones(listaFiltrada);
}

function cambiarEstadoPublicacion(id, nuevoEstado) {
    var publicacion = listaPublicaciones.find(function(p) { return p.idProducto === id; });
    if (!publicacion) return;

    var mensaje = nuevoEstado === 'disponible'
        ? '¿Desea marcar este producto como disponible?'
        : '¿Desea descontinuar el producto "' + publicacion.nombre + '"?';

    if (confirm(mensaje)) {
        // Actualizar Producto.activo en el backend
        publicacion.estado = nuevoEstado;
        if (nuevoEstado === 'descontinuado') publicacion.existencias = 0;
        filtrarPublicaciones();
    }
}

function eliminarPublicacion(id) {
    var publicacion = listaPublicaciones.find(function(p) { return p.idProducto === id; });
    if (!publicacion) return;

    if (confirm('¿Esta seguro que desea eliminar "' + publicacion.nombre + '"? Esta accion no se puede deshacer.')) {
        // Eliminar en el backend - elimina en cascada Imagen, Resenia
        listaPublicaciones = listaPublicaciones.filter(function(p) { return p.idProducto !== id; });
        filtrarPublicaciones();
    }
}

function verDetallesPublicacion(id) {
    var p = listaPublicaciones.find(function(p) { return p.idProducto === id; });
    if (!p) return;

    var claseEstado = obtenerClaseEstado(p.estado);

    var html = '<table style="width:100%; border-collapse: collapse; font-size: 13px;">';
    html += '<tr><td style="padding:8px; font-weight:bold; width:35%; color:#555; border-bottom:1px solid #eee;">ID Producto:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.idProducto + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Nombre:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.nombre + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Agricultor:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.agricultor + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Categoria:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.categoria + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Precio:</td><td style="padding:8px; border-bottom:1px solid #eee;">$' + p.precio.toFixed(2) + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Existencias:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.existencias + ' unidades</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Descripcion:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.descripcion + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Fecha de publicacion:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + p.fechaCreacion + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555;">Estado:</td><td style="padding:8px;"><span class="etiquetaEstado ' + claseEstado + '">' + p.estado + '</span></td></tr>';
    html += '</table>';

    document.getElementById('contenidoDetallesPublicacion').innerHTML = html;
    document.getElementById('modalDetallesPublicacion').classList.add('visible');
}

function cerrarModalDetalles() {
    document.getElementById('modalDetallesPublicacion').classList.remove('visible');
}

function cerrarSesion() {
    if (confirm('¿Desea cerrar la sesion?')) {
        sessionStorage.removeItem('adminSesion');
        window.location.href = 'login.html';
    }
}

document.getElementById('buscarPublicacion').addEventListener('input', filtrarPublicaciones);
document.getElementById('filtroEstadoPublicacion').addEventListener('change', filtrarPublicaciones);
document.getElementById('filtroCategoria').addEventListener('change', filtrarPublicaciones);

renderizarTablaPublicaciones(listaPublicaciones);
