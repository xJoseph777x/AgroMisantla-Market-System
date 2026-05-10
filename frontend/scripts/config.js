// config.js - Configuracion global de la API
// Cambiar la URL base si el servidor corre en otro puerto o host
var API_BASE = 'http://localhost:5284/api';

// Obtener token JWT guardado en sesion
function obtenerToken() {
    var sesion = sessionStorage.getItem('adminSesion');
    if (!sesion) return null;
    return JSON.parse(sesion).token || null;
}

// Cabeceras comunes para peticiones autenticadas
function headersAuth() {
    return {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer ' + obtenerToken()
    };
}

// Llamada GET a la API
function apiGet(ruta) {
    return fetch(API_BASE + ruta, {
        method: 'GET',
        headers: headersAuth()
    });
}

// Llamada POST a la API
function apiPost(ruta, cuerpo) {
    return fetch(API_BASE + ruta, {
        method: 'POST',
        headers: headersAuth(),
        body: JSON.stringify(cuerpo)
    });
}

// Llamada PUT a la API
function apiPut(ruta, cuerpo) {
    return fetch(API_BASE + ruta, {
        method: 'PUT',
        headers: headersAuth(),
        body: JSON.stringify(cuerpo)
    });
}

// Llamada PATCH a la API
function apiPatch(ruta, cuerpo) {
    return fetch(API_BASE + ruta, {
        method: 'PATCH',
        headers: headersAuth(),
        body: JSON.stringify(cuerpo)
    });
}

// Llamada DELETE a la API
function apiDelete(ruta) {
    return fetch(API_BASE + ruta, {
        method: 'DELETE',
        headers: headersAuth()
    });
}

// Redirigir a login si la sesion no es valida
function verificarSesion() {
    var sesion = sessionStorage.getItem('adminSesion');
    if (!sesion) {
        window.location.href = 'login.html';
        return null;
    }
    return JSON.parse(sesion);
}

// Mostrar nombre del admin en el encabezado
function mostrarInfoAdmin() {
    var sesion = verificarSesion();
    if (!sesion) return;
    var el = document.getElementById('infoAdmin');
    if (el) el.textContent = 'Bienvenido, ' + sesion.nombre;
}

// Cerrar sesion
function cerrarSesion() {
    if (confirm('¿Desea cerrar la sesion?')) {
        sessionStorage.removeItem('adminSesion');
        window.location.href = 'login.html';
    }
}
