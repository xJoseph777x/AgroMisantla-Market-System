// reportes.js - Gestion de reportes conectado a la API
// Endpoints: GET/PATCH /api/ReportesWeb

mostrarInfoAdmin();

var paginaActual = 1;
var reportesFiltrados = [];
var ITEMS_POR_PAGINA = 10;

// ----------------------------------------------------------------
// Carga inicial
// ----------------------------------------------------------------
function cargarReportes() {
    var buscar = document.getElementById('buscarReporte').value.trim();
    var estado = document.getElementById('filtroEstadoReporte').value;

    var ruta = '/ReportesWeb?buscar=' + encodeURIComponent(buscar) + '&estado=' + encodeURIComponent(estado);

    apiGet(ruta)
        .then(function(res) {
            if (res.status === 401) { window.location.href = 'index.html'; return null; }
            return res.json();
        })
        .then(function(lista) {
            if (!lista) return;
            reportesFiltrados = lista;
            paginaActual = 1;
            renderizarTabla();
            document.getElementById('contadorReportes').textContent = lista.length + ' reportes';
        })
        .catch(function() {
            document.getElementById('tablaReportes').innerHTML =
                '<tr><td colspan="7" class="mensajeVacio">Error al conectar con el servidor</td></tr>';
        });
}

function renderizarTabla() {
    var tbody = document.getElementById('tablaReportes');
    var inicio = (paginaActual - 1) * ITEMS_POR_PAGINA;
    var pagina = reportesFiltrados.slice(inicio, inicio + ITEMS_POR_PAGINA);

    if (!pagina.length) {
        tbody.innerHTML = '<tr><td colspan="7" class="mensajeVacio">No se encontraron reportes</td></tr>';
        document.getElementById('paginacion').innerHTML = '';
        return;
    }

    var html = '';
    pagina.forEach(function(r) {
        var claseEstado = r.estado.replace('_', '');
        html += '<tr>';
        html += '<td>' + r.idReporte + '</td>';
        html += '<td>' + r.agricultorReportado + '</td>';
        html += '<td>' + r.reportadoPor + '</td>';
        html += '<td>' + r.motivo + '</td>';
        html += '<td>' + formatearFecha(r.fechaReporte) + '</td>';
        html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + r.estado + '</span></td>';
        html += '<td>';
        html += '<button class="btn btnAzul btnPequeno" onclick="verDetalleReporte(' + r.idReporte + ')">Ver</button> ';
        if (r.estado === 'pendiente') {
            html += '<button class="btn btnNaranja btnPequeno" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'en_revision\')">Revisar</button>';
        }
        if (r.estado === 'en_revision') {
            html += '<button class="btn btnVerde btnPequeno" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'resuelto\')">Resolver</button> ';
            html += '<button class="btn btnRojo btnPequeno" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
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
function verDetalleReporte(idReporte) {
    apiGet('/ReportesWeb/' + idReporte)
        .then(function(res) { return res.json(); })
        .then(function(r) {
            var html = '';
            html += '<div class="grupoFormulario"><label>Agricultor reportado</label><p>' + r.agricultorReportado + '</p></div>';
            html += '<div class="grupoFormulario"><label>Reportado por</label><p>' + r.reportadoPor + '</p></div>';
            html += '<div class="grupoFormulario"><label>Motivo</label><p>' + r.motivo + '</p></div>';
            html += '<div class="grupoFormulario"><label>Descripcion</label><p>' + (r.descripcion || 'Sin descripcion adicional') + '</p></div>';
            html += '<div class="grupoFormulario"><label>Fecha del reporte</label><p>' + formatearFecha(r.fechaReporte) + '</p></div>';
            html += '<div class="grupoFormulario"><label>Estado</label><p><span class="etiquetaEstado ' + r.estado.replace('_','') + '">' + r.estado + '</span></p></div>';
            if (r.fechaResolucion) {
                html += '<div class="grupoFormulario"><label>Fecha de resolucion</label><p>' + formatearFecha(r.fechaResolucion) + '</p></div>';
            }
            document.getElementById('contenidoDetallesReporte').innerHTML = html;

            // Botones de accion segun estado
            var acciones = '<button class="btn btnGris" onclick="cerrarModalDetalles()">Cerrar</button> ';
            if (r.estado === 'pendiente') {
                acciones += '<button class="btn btnNaranja" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'en_revision\')">Poner en revision</button>';
            }
            if (r.estado === 'en_revision') {
                acciones += '<button class="btn btnVerde" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'resuelto\')">Marcar resuelto</button> ';
                acciones += '<button class="btn btnRojo" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
            }
            document.getElementById('accionesModalReporte').innerHTML = acciones;
            document.getElementById('modalDetallesReporte').style.display = 'flex';
        })
        .catch(function() { alert('Error al cargar el reporte'); });
}

function cerrarModalDetalles() {
    document.getElementById('modalDetallesReporte').style.display = 'none';
}

// ----------------------------------------------------------------
// Acciones
// ----------------------------------------------------------------
function cambiarEstadoReporte(idReporte, nuevoEstado) {
    if (!confirm('¿Cambiar estado del reporte a "' + nuevoEstado + '"?')) return;
    apiPatch('/ReportesWeb/' + idReporte + '/estado', { nuevoEstado: nuevoEstado })
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200) {
                cerrarModalDetalles();
                cargarReportes();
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
    return fechaStr.substring(0, 10);
}

document.getElementById('buscarReporte').addEventListener('input', cargarReportes);
document.getElementById('filtroEstadoReporte').addEventListener('change', cargarReportes);

cargarReportes();
