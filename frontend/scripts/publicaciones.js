// publicaciones.js - Gestion de publicaciones conectado a la API
// Endpoints: GET/PATCH /api/PublicacionesWeb

mostrarInfoAdmin();

var paginaActual = 1;
var publicacionesFiltradas = [];
var ITEMS_POR_PAGINA = 10;

// ----------------------------------------------------------------
// Carga inicial
// ----------------------------------------------------------------
function cargarPublicaciones() {
    var buscar = document.getElementById('buscarPublicacion').value.trim();
    var estado = document.getElementById('filtroEstadoPublicacion').value;
    var categoria = document.getElementById('filtroCategoria').value;

    var ruta = '/PublicacionesWeb?buscar=' + encodeURIComponent(buscar) +
               '&estado=' + encodeURIComponent(estado) +
               '&categoria=' + encodeURIComponent(categoria);

    apiGet(ruta)
        .then(function(res) {
            if (res.status === 401) { window.location.href = 'login.html'; return null; }
            return res.json();
        })
        .then(function(lista) {
            if (!lista) return;
            publicacionesFiltradas = lista;
            paginaActual = 1;
            renderizarTabla();
            document.getElementById('contadorPublicaciones').textContent = lista.length + ' publicaciones';
        })
        .catch(function() {
            document.getElementById('tablaPublicaciones').innerHTML =
                '<tr><td colspan="9" class="mensajeVacio">Error al conectar con el servidor</td></tr>';
        });
}

function renderizarTabla() {
    var tbody = document.getElementById('tablaPublicaciones');
    var inicio = (paginaActual - 1) * ITEMS_POR_PAGINA;
    var pagina = publicacionesFiltradas.slice(inicio, inicio + ITEMS_POR_PAGINA);

    if (!pagina.length) {
        tbody.innerHTML = '<tr><td colspan="9" class="mensajeVacio">No se encontraron publicaciones</td></tr>';
        document.getElementById('paginacion').innerHTML = '';
        return;
    }

    var html = '';
    pagina.forEach(function(p) {
        var claseEstado = obtenerClaseEstado(p.estado);
        html += '<tr>';
        html += '<td>' + p.idProducto + '</td>';
        html += '<td>' + p.nombre + '</td>';
        html += '<td>' + p.agricultor + '</td>';
        html += '<td>' + p.categoria + '</td>';
        html += '<td>$' + p.precio.toFixed(2) + '</td>';
        html += '<td>' + p.existencias + '</td>';
        html += '<td>' + formatearFecha(p.fechaPublicacion) + '</td>';
        html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + p.estado + '</span></td>';
        html += '<td>';
        html += '<button class="btn btnAzul btnPequeno" onclick="verDetalle(' + p.idProducto + ')">Ver</button> ';
        if (p.estado !== 'descontinuado') {
            html += '<button class="btn btnNaranja btnPequeno" onclick="cambiarEstadoPublicacion(' + p.idProducto + ', \'descontinuado\')">Descontinuar</button> ';
        }
        if (p.estado === 'agotado') {
            html += '<button class="btn btnVerde btnPequeno" onclick="cambiarEstadoPublicacion(' + p.idProducto + ', \'disponible\')">Disponible</button>';
        }
        if (p.estado === 'disponible') {
            html += '<button class="btn btnGris btnPequeno" onclick="cambiarEstadoPublicacion(' + p.idProducto + ', \'agotado\')">Agotar</button>';
        }
        html += '</td>';
        html += '</tr>';
    });
    tbody.innerHTML = html;
    renderizarPaginacion(publicacionesFiltradas.length);
}

function renderizarPaginacion(total) {
    var totalPaginas = Math.ceil(total / ITEMS_POR_PAGINA);
    var paginacion = document.getElementById('paginacion');
    if (totalPaginas <= 1) { paginacion.innerHTML = ''; return; }
    var html = '';
    for (var i = 1; i <= totalPaginas; i++) {
        var clase = i === paginaActual ? 'btn btnVerde btnPequeno' : 'btn btnGris btnPequeno';
        html += '<button class="' + clase + '" onclick="irPagina(' + i + ')">' + i + '</button> ';
    }
    paginacion.innerHTML = html;
}

function irPagina(n) {
    paginaActual = n;
    renderizarTabla();
}

// ----------------------------------------------------------------
// Detalle
// ----------------------------------------------------------------
function verDetalle(idProducto) {
    apiGet('/PublicacionesWeb/' + idProducto)
        .then(function(res) { return res.json(); })
        .then(function(p) {
            var html = '';
            html += '<div class="grupoFormulario"><label>Nombre</label><p>' + p.nombre + '</p></div>';
            html += '<div class="grupoFormulario"><label>Descripcion</label><p>' + (p.descripcion || 'Sin descripcion') + '</p></div>';
            html += '<div class="grupoFormulario"><label>Agricultor</label><p>' + p.agricultor + '</p></div>';
            html += '<div class="grupoFormulario"><label>Categoria</label><p>' + p.categoria + '</p></div>';
            html += '<div class="grupoFormulario"><label>Precio</label><p>$' + p.precio.toFixed(2) + '</p></div>';
            html += '<div class="grupoFormulario"><label>Existencias</label><p>' + p.existencias + '</p></div>';
            html += '<div class="grupoFormulario"><label>Fecha publicacion</label><p>' + formatearFecha(p.fechaPublicacion) + '</p></div>';
            html += '<div class="grupoFormulario"><label>Estado</label><p>' + p.estado + '</p></div>';
            document.getElementById('contenidoDetallesPublicacion').innerHTML = html;
            document.getElementById('modalDetallesPublicacion').style.display = 'flex';
        })
        .catch(function() { alert('Error al cargar el detalle'); });
}

function cerrarModalDetalles() {
    document.getElementById('modalDetallesPublicacion').style.display = 'none';
}

// ----------------------------------------------------------------
// Acciones
// ----------------------------------------------------------------
function cambiarEstadoPublicacion(idProducto, nuevoEstado) {
    if (!confirm('¿Cambiar estado a "' + nuevoEstado + '"?')) return;
    apiPatch('/PublicacionesWeb/' + idProducto + '/estado', { nuevoEstado: nuevoEstado })
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200) {
                cargarPublicaciones();
            } else {
                alert(resp.data.mensaje || 'Error al cambiar estado');
            }
        })
        .catch(function() { alert('Error al conectar con el servidor'); });
}

// ----------------------------------------------------------------
// Utilidades
// ----------------------------------------------------------------
function obtenerClaseEstado(estado) {
    if (estado === 'disponible') return 'activo';
    if (estado === 'agotado') return 'pendiente';
    if (estado === 'descontinuado') return 'inactivo';
    return '';
}

function formatearFecha(fechaStr) {
    if (!fechaStr) return '';
    return fechaStr.substring(0, 10);
}

document.getElementById('buscarPublicacion').addEventListener('input', cargarPublicaciones);
document.getElementById('filtroEstadoPublicacion').addEventListener('change', cargarPublicaciones);
document.getElementById('filtroCategoria').addEventListener('change', cargarPublicaciones);

cargarPublicaciones();
