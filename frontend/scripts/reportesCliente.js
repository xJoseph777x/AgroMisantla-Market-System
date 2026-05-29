// reportesCliente.js - Gestion de reportes de clientes conectado a la API
// Endpoints: GET/PATCH /api/ReportesWeb/cliente/...

var paginaActual = 1;
var reportesFiltrados = [];
var ITEMS_POR_PAGINA = 10;

// ----------------------------------------------------------------
// Carga inicial
// ----------------------------------------------------------------
function cargarReportesCliente() {
    var buscar = document.getElementById('buscarReporteCliente').value.trim();
    var estado = document.getElementById('filtroEstadoReporteCliente').value;

    var ruta = '/ReportesWeb/cliente/listar?buscar=' + encodeURIComponent(buscar) + '&estado=' + encodeURIComponent(estado);

    apiGet(ruta)
        .then(function(res) {
            if (res.status === 401) { window.location.href = 'login.html'; return null; }
            return res.json();
        })
        .then(function(lista) {
            if (!lista) return;
            reportesFiltrados = lista;
            paginaActual = 1;
            renderizarTabla();
            document.getElementById('contadorReportesCliente').textContent = lista.length + ' reportes';
        })
        .catch(function() {
            document.getElementById('tablaReportesCliente').innerHTML =
                '<tr><td colspan="7" class="mensajeVacio">Error al conectar con el servidor</td></tr>';
        });
}

function renderizarTabla() {
    var tbody = document.getElementById('tablaReportesCliente');
    var inicio = (paginaActual - 1) * ITEMS_POR_PAGINA;
    var pagina = reportesFiltrados.slice(inicio, inicio + ITEMS_POR_PAGINA);

    if (!pagina.length) {
        tbody.innerHTML = '<tr><td colspan="7" class="mensajeVacio">No se encontraron reportes</td></tr>';
        document.getElementById('paginacion').innerHTML = '';
        return;
    }

    var html = '';
    pagina.forEach(function(r) {
        var claseEstado = (r.estado || 'pendiente').replace('_', '');
        html += '<tr>';
        html += '<td>' + r.idReporte + '</td>';
        html += '<td>' + r.clienteReportado + '</td>';
        html += '<td>' + r.reportadoPor + '</td>';
        html += '<td>' + r.motivo + '</td>';
        html += '<td>' + formatearFecha(r.fechaReporte) + '</td>';
        html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + (r.estado || 'pendiente') + '</span></td>';
        html += '<td>';
        html += '<button class="btn btnAzul btnPequeno" onclick="verDetalleReporteCliente(' + r.idReporte + ')">Ver</button> ';
        if (r.estado === 'pendiente') {
            html += '<button class="btn btnNaranja btnPequeno" onclick="cambiarEstadoReporteCliente(' + r.idReporte + ', \'en_revision\')">Revisar</button>';
        }
        if (r.estado === 'en_revision') {
            html += '<button class="btn btnVerde btnPequeno" onclick="cambiarEstadoReporteCliente(' + r.idReporte + ', \'resuelto\')">Resolver</button> ';
            html += '<button class="btn btnRojo btnPequeno" onclick="cambiarEstadoReporteCliente(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
        }
        html += '</td>';
        html += '</tr>';
    });
    tbody.innerHTML = html;
    renderizarPaginacion(reportesFiltrados.length);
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
// Detalle del reporte
// ----------------------------------------------------------------
function verDetalleReporteCliente(idReporte) {
    apiGet('/ReportesWeb/cliente/' + idReporte)
        .then(function(res) { return res.json(); })
        .then(function(r) {
            var html = '';
            html += '<div class="grupoFormulario"><label>Cliente reportado</label><p>' + r.clienteReportado + '</p></div>';
            html += '<div class="grupoFormulario"><label>Reportado por (Vendedor)</label><p>' + r.reportadoPor + '</p></div>';
            html += '<div class="grupoFormulario"><label>Motivo</label><p>' + r.motivo + '</p></div>';
            html += '<div class="grupoFormulario"><label>Descripcion</label><p>' + (r.descripcion || 'Sin descripcion adicional') + '</p></div>';
            html += '<div class="grupoFormulario"><label>Fecha del reporte</label><p>' + formatearFecha(r.fechaReporte) + '</p></div>';
            html += '<div class="grupoFormulario"><label>Estado</label><p><span class="etiquetaEstado ' + (r.estado || 'pendiente').replace('_','') + '">' + (r.estado || 'pendiente') + '</span></p></div>';
            if (r.fechaResolucion) {
                html += '<div class="grupoFormulario"><label>Fecha de resolucion</label><p>' + formatearFecha(r.fechaResolucion) + '</p></div>';
            }
            document.getElementById('contenidoDetallesReporteCliente').innerHTML = html;

            var acciones = '<button class="btn btnGris" onclick="cerrarModalDetalles()">Cerrar</button> ';
            if (r.estado === 'pendiente') {
                acciones += '<button class="btn btnNaranja" onclick="cambiarEstadoReporteCliente(' + r.idReporte + ', \'en_revision\')">Poner en revision</button>';
            }
            if (r.estado === 'en_revision') {
                acciones += '<button class="btn btnVerde" onclick="cambiarEstadoReporteCliente(' + r.idReporte + ', \'resuelto\')">Marcar resuelto</button> ';
                acciones += '<button class="btn btnRojo" onclick="cambiarEstadoReporteCliente(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
            }
            document.getElementById('accionesModalReporteCliente').innerHTML = acciones;
            document.getElementById('modalDetallesReporteCliente').style.display = 'flex';
        })
        .catch(function() { alert('Error al cargar el reporte'); });
}

function cerrarModalDetalles() {
    document.getElementById('modalDetallesReporteCliente').style.display = 'none';
}

// ----------------------------------------------------------------
// Acciones
// ----------------------------------------------------------------
function cambiarEstadoReporteCliente(idReporte, nuevoEstado) {
    if (!confirm('¿Cambiar estado del reporte a "' + nuevoEstado + '"?')) return;
    apiPatch('/ReportesWeb/cliente/' + idReporte + '/estado', { nuevoEstado: nuevoEstado })
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200) {
                cerrarModalDetalles();
                cargarReportesCliente();
            } else {
                alert(resp.data.mensaje || 'Error al cambiar estado');
            }
        })
        .catch(function() { alert('Error al conectar con el servidor'); });
}

// ----------------------------------------------------------------
// Utilidades
// ----------------------------------------------------------------
function formatearFecha(fechaStr) {
    if (!fechaStr) return '';
    if (fechaStr.includes('T')) {
        return fechaStr.substring(0, 10);
    }
    return fechaStr.substring(0, 10);
}

document.getElementById('buscarReporteCliente').addEventListener('input', cargarReportesCliente);
document.getElementById('filtroEstadoReporteCliente').addEventListener('change', cargarReportesCliente);

cargarReportesCliente();
