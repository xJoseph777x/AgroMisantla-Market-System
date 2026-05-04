// reportes.js - Gestion de reportes de vendedores
// Tablas relacionadas: ReporteVendedor, EstadoReporte, Vendedor, Persona, Usuario

// Verificar sesion
var sesionGuardada = sessionStorage.getItem('adminSesion');
if (!sesionGuardada) {
    window.location.href = 'login.html';
}

// Datos de prueba - se reemplazan con llamadas al backend
// Fuente: ReporteVendedor JOIN EstadoReporte JOIN Vendedor JOIN Persona (agricultor)
//         JOIN Usuario (reportadoPor) JOIN Persona (cliente)
// EstadoReporte: pendiente, en_revision, resuelto, rechazado
var listaReportes = [
    {
        idReporte: 1,
        agricultor: 'Milton David',
        idVendedor: 1,
        cliente: 'Josue Cano',
        idReportadoPor: 4,
        motivo: 'Producto dañado',
        descripcion: 'Recibi tomates en mal estado, no son como se muestran en las fotos.',
        fechaReporte: '2026-04-26',
        fechaResolucion: null,
        estado: 'pendiente',
        idEstado: 1
    },
    {
        idReporte: 2,
        agricultor: 'Angel Marti',
        idVendedor: 2,
        cliente: 'Hector Herrera',
        idReportadoPor: 2,
        motivo: 'Envio retrasado',
        descripcion: 'El maiz nunca llego despues de 2 semanas de espera.',
        fechaReporte: '2026-04-27',
        fechaResolucion: null,
        estado: 'en_revision',
        idEstado: 2
    },
    {
        idReporte: 3,
        agricultor: 'Milton David',
        idVendedor: 1,
        cliente: 'Josue Cano',
        idReportadoPor: 4,
        motivo: 'Trato irrespetuoso',
        descripcion: 'El vendedor respondio de manera grosera al preguntar por el precio.',
        fechaReporte: '2026-04-15',
        fechaResolucion: '2026-04-18',
        estado: 'resuelto',
        idEstado: 3
    },
    {
        idReporte: 4,
        agricultor: 'Angel Marti',
        idVendedor: 2,
        cliente: 'Hector Herrera',
        idReportadoPor: 2,
        motivo: 'Precio diferente al anunciado',
        descripcion: 'Al momento de pagar cobro mas de lo que indicaba la publicacion.',
        fechaReporte: '2026-04-10',
        fechaResolucion: '2026-04-12',
        estado: 'rechazado',
        idEstado: 4
    }
];

var reporteSeleccionado = null;

function renderizarTablaReportes(lista) {
    var tbody = document.getElementById('tablaReportes');
    var html = '';

    document.getElementById('contadorReportes').textContent = lista.length + ' reportes';

    if (lista.length === 0) {
        html = '<tr><td colspan="7" class="mensajeVacio">No se encontraron reportes</td></tr>';
    } else {
        for (var i = 0; i < lista.length; i++) {
            var r = lista[i];
            var claseEstado = obtenerClaseReporte(r.estado);

            html += '<tr>';
            html += '<td>' + r.idReporte + '</td>';
            html += '<td>' + r.agricultor + '</td>';
            html += '<td>' + r.cliente + '</td>';
            html += '<td>' + r.motivo + '</td>';
            html += '<td>' + r.fechaReporte + '</td>';
            html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + r.estado + '</span></td>';
            html += '<td>';
            html += '<button class="btn btnAzul btnPequeno" onclick="verDetallesReporte(' + r.idReporte + ')">Ver detalles</button> ';
            if (r.estado === 'pendiente') {
                html += '<button class="btn btnVerde btnPequeno" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'en_revision\')">Revisar</button> ';
            }
            if (r.estado === 'pendiente' || r.estado === 'en_revision') {
                html += '<button class="btn btnGris btnPequeno" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'resuelto\')">Resolver</button> ';
                html += '<button class="btn btnRojo btnPequeno" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
            }
            html += '</td>';
            html += '</tr>';
        }
    }

    tbody.innerHTML = html;
}

function obtenerClaseReporte(estado) {
    if (estado === 'pendiente') return 'pendiente';
    if (estado === 'en_revision') return 'pendiente';
    if (estado === 'resuelto') return 'resuelto';
    if (estado === 'rechazado') return 'descartado';
    return '';
}

function filtrarReportes() {
    var textoBusqueda = document.getElementById('buscarReporte').value.toLowerCase();
    var estadoSeleccionado = document.getElementById('filtroEstadoReporte').value;

    var listaFiltrada = listaReportes.filter(function(r) {
        var coincideTexto = r.agricultor.toLowerCase().includes(textoBusqueda)
            || r.cliente.toLowerCase().includes(textoBusqueda)
            || r.motivo.toLowerCase().includes(textoBusqueda);
        var coincideEstado = estadoSeleccionado === '' || r.estado === estadoSeleccionado;
        return coincideTexto && coincideEstado;
    });

    renderizarTablaReportes(listaFiltrada);
}

function cambiarEstadoReporte(id, nuevoEstado) {
    var reporte = listaReportes.find(function(r) { return r.idReporte === id; });
    if (!reporte) return;

    var mensajes = {
        'en_revision': '¿Desea marcar este reporte como en revision?',
        'resuelto': '¿Desea marcar este reporte como resuelto?',
        'rechazado': '¿Desea rechazar este reporte?'
    };

    if (confirm(mensajes[nuevoEstado])) {
        // Actualizar ReporteVendedor.estadoId en el backend
        reporte.estado = nuevoEstado;
        if (nuevoEstado === 'resuelto' || nuevoEstado === 'rechazado') {
            reporte.fechaResolucion = new Date().toISOString().split('T')[0];
        }
        if (reporteSeleccionado && reporteSeleccionado.idReporte === id) {
            cerrarModalDetalles();
        }
        filtrarReportes();
    }
}

function verDetallesReporte(id) {
    var r = listaReportes.find(function(r) { return r.idReporte === id; });
    if (!r) return;

    reporteSeleccionado = r;
    var claseEstado = obtenerClaseReporte(r.estado);

    var html = '<table style="width:100%; border-collapse: collapse; font-size: 13px;">';
    html += '<tr><td style="padding:8px; font-weight:bold; width:40%; color:#555; border-bottom:1px solid #eee;">Agricultor reportado:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + r.agricultor + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Reportado por:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + r.cliente + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Motivo:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + r.motivo + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Descripcion:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + r.descripcion + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Fecha del reporte:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + r.fechaReporte + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Fecha de resolucion:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + (r.fechaResolucion || 'Sin resolver') + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555;">Estado:</td><td style="padding:8px;"><span class="etiquetaEstado ' + claseEstado + '">' + r.estado + '</span></td></tr>';
    html += '</table>';

    document.getElementById('contenidoDetallesReporte').innerHTML = html;

    var pieModal = document.getElementById('accionesModalReporte');
    var htmlAcciones = '<button class="btn btnGris" onclick="cerrarModalDetalles()">Cerrar</button>';

    if (r.estado === 'pendiente') {
        htmlAcciones = '<button class="btn btnGris" onclick="cerrarModalDetalles()">Cerrar</button> '
            + '<button class="btn btnAzul" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'en_revision\')">Poner en revision</button> '
            + '<button class="btn btnVerde" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'resuelto\')">Resolver</button> '
            + '<button class="btn btnRojo" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
    } else if (r.estado === 'en_revision') {
        htmlAcciones = '<button class="btn btnGris" onclick="cerrarModalDetalles()">Cerrar</button> '
            + '<button class="btn btnVerde" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'resuelto\')">Resolver</button> '
            + '<button class="btn btnRojo" onclick="cambiarEstadoReporte(' + r.idReporte + ', \'rechazado\')">Rechazar</button>';
    }

    pieModal.innerHTML = htmlAcciones;
    document.getElementById('modalDetallesReporte').classList.add('visible');
}

function cerrarModalDetalles() {
    document.getElementById('modalDetallesReporte').classList.remove('visible');
    reporteSeleccionado = null;
}

function cerrarSesion() {
    if (confirm('¿Desea cerrar la sesion?')) {
        sessionStorage.removeItem('adminSesion');
        window.location.href = 'login.html';
    }
}

document.getElementById('buscarReporte').addEventListener('input', filtrarReportes);
document.getElementById('filtroEstadoReporte').addEventListener('change', filtrarReportes);

renderizarTablaReportes(listaReportes);
