function cargarDashboard() {
    cargarEstadisticas();
    cargarAgricultoresRecientes();
    cargarReportesPendientes();
    cargarReportesClientePendientes();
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
    
    cargarTotalReportesCliente();
}

function cargarTotalReportesCliente() {
    apiGet('/ReportesWeb/cliente/listar?estado=pendiente')
        .then(function(res) {
            if (res.status === 401) { window.location.href = 'login.html'; return null; }
            return res.json();
        })
        .then(function(lista) {
            if (!lista) return;
            var totalPendientes = lista.length;
            var totalReportesClienteElem = document.getElementById('totalReportesCliente');
            if (totalReportesClienteElem) {
                totalReportesClienteElem.textContent = totalPendientes;
            }
        })
        .catch(function() {
            var totalReportesClienteElem = document.getElementById('totalReportesCliente');
            if (totalReportesClienteElem) {
                totalReportesClienteElem.textContent = '0';
            }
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
                html += '<td>' + (a.nombreCompleto || a.nombre || '-') + '</td>';
                html += '<td>' + (a.correo || '-') + '</td>';
                html += '<td>' + (a.telefono || '-') + '</td>';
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
                var claseEstado = (r.estado || '').replace('_', '');
                html += '<tr>';
                html += '<td>' + (r.agricultorReportado || r.nombreVendedor || '-') + '</td>';
                html += '<td>' + (r.motivo || '-') + '</td>';
                html += '<td>' + formatearFecha(r.fechaReporte || r.fecha) + '</td>';
                html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + (r.estado || 'pendiente') + '</span></td>';
                html += '</tr>';
            });
            tbody.innerHTML = html;
        })
        .catch(function() {
            tbody.innerHTML = '<td><td colspan="4" class="mensajeVacio">Error al cargar datos</td></tr>';
        });
}

function cargarReportesClientePendientes() {
    var tbody = document.getElementById('tablaReportesClientePendientes');
    if (!tbody) return;

    apiGet('/ReportesWeb/cliente/listar?estado=pendiente')
        .then(function(res) {
            if (res.status === 401) { window.location.href = 'login.html'; return null; }
            return res.json();
        })
        .then(function(lista) {
            if (!lista || !lista.length) {
                tbody.innerHTML = '<tr><td colspan="4" class="mensajeVacio">No hay reportes contra clientes pendientes</td></tr>';
                return;
            }
            var html = '';
            lista.forEach(function(r) {
                var claseEstado = (r.estado || 'pendiente').replace('_', '');
                html += '<tr>';
                html += '<td>' + (r.clienteReportado || r.clienteNombre || 'Cliente #' + (r.idClienteReportado || '?')) + '</td>';
                html += '<td>' + (r.motivo || '-') + '</td>';
                html += '<td>' + formatearFecha(r.fechaReporte) + '</td>';
                html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + (r.estado || 'pendiente') + '</span></td>';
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
    if (fechaStr.includes('T')) {
        return fechaStr.substring(0, 10);
    }
    return fechaStr;
}

cargarDashboard();