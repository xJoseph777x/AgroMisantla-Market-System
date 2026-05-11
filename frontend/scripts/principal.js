// principal.js - Dashboard principal conectado a la API

mostrarInfoAdmin();

function cargarDashboard() {
    cargarEstadisticas();
    cargarAgricultoresRecientes();
    cargarReportesPendientes();
}

function cargarEstadisticas() {
    apiGet('/DashboardWeb/stats')
        .then(function(res) { return res.json(); })
        .then(function(data) {
            document.getElementById('totalAgricultores').textContent = data.totalAgricultores;
            document.getElementById('totalPublicaciones').textContent = data.totalPublicaciones;
            document.getElementById('totalReportes').textContent = data.totalReportes;
            document.getElementById('totalCategorias').textContent = data.totalCategorias;
        })
        .catch(function() {
            console.error('Error al cargar estadisticas');
        });
}

function cargarAgricultoresRecientes() {
    var tbody = document.getElementById('tablaAgricultoresRecientes');

    apiGet('/DashboardWeb/agricultores-recientes')
        .then(function(res) { return res.json(); })
        .then(function(lista) {
            if (!lista.length) {
                tbody.innerHTML = '<tr><td colspan="5" class="mensajeVacio">No hay agricultores registrados</td></tr>';
                return;
            }
            var html = '';
            lista.forEach(function(a) {
                var claseEstado = a.activo ? 'activo' : 'inactivo';
                var textoEstado = a.activo ? 'activo' : 'inactivo';
                html += '<tr>';
                html += '<td>' + a.nombreCompleto + '</td>';
                html += '<td>' + a.correo + '</td>';
                html += '<td>' + a.telefono + '</td>';
                html += '<td>' + formatearFecha(a.fechaRegistro) + '</td>';
                html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + textoEstado + '</span></td>';
                html += '</tr>';
            });
            tbody.innerHTML = html;
        })
        .catch(function() {
            tbody.innerHTML = '<tr><td colspan="5" class="mensajeVacio">Error al cargar datos</td></tr>';
        });
}

function cargarReportesPendientes() {
    var tbody = document.getElementById('tablaReportesPendientes');

    apiGet('/DashboardWeb/reportes-pendientes')
        .then(function(res) { return res.json(); })
        .then(function(lista) {
            if (!lista.length) {
                tbody.innerHTML = '<tr><td colspan="4" class="mensajeVacio">No hay reportes activos</td></tr>';
                return;
            }
            var html = '';
            lista.forEach(function(r) {
                var claseEstado = r.estado.replace('_', '');
                html += '<tr>';
                html += '<td>' + r.agricultorReportado + '</td>';
                html += '<td>' + r.motivo + '</td>';
                html += '<td>' + formatearFecha(r.fechaReporte) + '</td>';
                html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + r.estado + '</span></td>';
                html += '</tr>';
            });
            tbody.innerHTML = html;
        })
        .catch(function() {
            tbody.innerHTML = '<tr><td colspan="4" class="mensajeVacio">Error al cargar datos</td></tr>';
        });
}

function formatearFecha(fechaStr) {
    if (!fechaStr) return '';
    return fechaStr.substring(0, 10);
}

cargarDashboard();
