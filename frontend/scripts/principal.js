// principal.js - Logica del dashboard principal del admin

// Verificar sesion activa
var sesionGuardada = sessionStorage.getItem('adminSesion');
if (!sesionGuardada) {
    window.location.href = 'login.html';
}

if (sesionGuardada) {
    var datosAdmin = JSON.parse(sesionGuardada);
    document.getElementById('infoAdmin').textContent = 'Bienvenido, ' + datosAdmin.nombre;
}

// Datos de prueba - se reemplazan con llamadas al backend
// Fuente: JOIN entre Persona, Usuario, Vendedor, Telefono, Direccion
var datosAgricultores = [
    {
        nombre: 'Milton David',
        correo: 'usuario1@example.com',
        telefono: '3001234567',
        fechaRegistro: '2026-04-10',
        activo: true
    },
    {
        nombre: 'Angel Marti',
        correo: 'usuario3@example.com',
        telefono: '3105551234',
        fechaRegistro: '2026-04-15',
        activo: false
    }
];

// Fuente: ReporteVendedor JOIN EstadoReporte WHERE EstadoReporte.nombre = 'pendiente'
var datosReportes = [
    {
        agricultor: 'Milton David',
        motivo: 'Producto dañado',
        fecha: '2026-04-26',
        estado: 'pendiente'
    },
    {
        agricultor: 'Angel Marti',
        motivo: 'Envio retrasado',
        fecha: '2026-04-27',
        estado: 'en_revision'
    }
];

function cargarEstadisticas() {
    // El backend devuelve conteos de cada tabla
    document.getElementById('totalAgricultores').textContent = 2;
    document.getElementById('totalPublicaciones').textContent = 4;
    document.getElementById('totalReportes').textContent = datosReportes.length;
    document.getElementById('totalCategorias').textContent = 4;
}

function cargarAgricultoresRecientes() {
    var tbody = document.getElementById('tablaAgricultoresRecientes');
    var html = '';

    if (datosAgricultores.length === 0) {
        html = '<tr><td colspan="5" class="mensajeVacio">No hay agricultores registrados</td></tr>';
    } else {
        for (var i = 0; i < datosAgricultores.length; i++) {
            var a = datosAgricultores[i];
            var claseEstado = a.activo ? 'activo' : 'inactivo';
            var textoEstado = a.activo ? 'activo' : 'inactivo';
            html += '<tr>';
            html += '<td>' + a.nombre + '</td>';
            html += '<td>' + a.correo + '</td>';
            html += '<td>' + a.telefono + '</td>';
            html += '<td>' + a.fechaRegistro + '</td>';
            html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + textoEstado + '</span></td>';
            html += '</tr>';
        }
    }

    tbody.innerHTML = html;
}

function cargarReportesPendientes() {
    var tbody = document.getElementById('tablaReportesPendientes');
    var html = '';
    // Mostrar pendientes y en revision
    var activos = datosReportes.filter(function(r) {
        return r.estado === 'pendiente' || r.estado === 'en_revision';
    });

    if (activos.length === 0) {
        html = '<tr><td colspan="4" class="mensajeVacio">No hay reportes activos</td></tr>';
    } else {
        for (var i = 0; i < activos.length; i++) {
            var r = activos[i];
            html += '<tr>';
            html += '<td>' + r.agricultor + '</td>';
            html += '<td>' + r.motivo + '</td>';
            html += '<td>' + r.fecha + '</td>';
            html += '<td><span class="etiquetaEstado ' + r.estado.replace('_', '') + '">' + r.estado + '</span></td>';
            html += '</tr>';
        }
    }

    tbody.innerHTML = html;
}

function cerrarSesion() {
    if (confirm('¿Desea cerrar la sesion?')) {
        sessionStorage.removeItem('adminSesion');
        window.location.href = 'login.html';
    }
}

cargarEstadisticas();
cargarAgricultoresRecientes();
cargarReportesPendientes();
