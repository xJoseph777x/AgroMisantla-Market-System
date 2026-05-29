// login.js - Autenticacion del admin contra la API real

var API_BASE = 'https://marketsystem-api.azurewebsites.net/api';

// Si ya hay sesion activa ir directo al dashboard
var sesionActiva = sessionStorage.getItem('adminSesion');
if (sesionActiva) {
    window.location.href = 'principal.html';
}

function manejarLogin() {
    var correo = document.getElementById('usuario').value.trim();
    var contrasena = document.getElementById('contrasena').value.trim();
    var hayError = false;

    document.getElementById('errorUsuario').textContent = '';
    document.getElementById('errorContrasena').textContent = '';
    document.getElementById('alertaError').style.display = 'none';

    if (!correo) {
        document.getElementById('errorUsuario').textContent = 'Ingresa tu correo';
        hayError = true;
    }
    if (!contrasena) {
        document.getElementById('errorContrasena').textContent = 'Ingresa tu contraseña';
        hayError = true;
    }
    if (hayError) return;

    var btnLogin = document.querySelector('.btnLogin');
    if (btnLogin) {
        btnLogin.textContent = 'Verificando...';
        btnLogin.disabled = true;
    }

    fetch(API_BASE + '/AuthWeb/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ correo: correo, contrasena: contrasena })
    })
    .then(function(res) {
        return res.json().then(function(data) {
            return { status: res.status, data: data };
        });
    })
    .then(function(resp) {
        if (resp.status === 200) {
            // Solo permitir acceso a admins (idRol == 1)
            if (resp.data.idRol !== 1) {
                mostrarAlerta('No tienes permisos de administrador');
                return;
            }

            // Guardar sesion con token JWT
            var sesion = {
                nombreUsuario: correo,
                nombre: resp.data.nombre + ' ' + resp.data.apellido,
                token: resp.data.token,
                idRol: resp.data.idRol,
                horaIngreso: new Date().toISOString()
            };
            sessionStorage.setItem('adminSesion', JSON.stringify(sesion));
            window.location.href = 'principal.html';

        } else if (resp.status === 401) {
            document.getElementById('errorContrasena').textContent = 'Contraseña incorrecta o usuario inactivo';
        } else if (resp.status === 404) {
            document.getElementById('errorUsuario').textContent = 'El correo no esta registrado';
        } else {
            mostrarAlerta(resp.data.mensaje || 'Error al iniciar sesion');
        }
    })
    .catch(function() {
        mostrarAlerta('No se pudo conectar con el servidor. Verifica que la API este en ejecucion.');
    })
    .finally(function() {
        if (btnLogin) {
            btnLogin.textContent = 'Iniciar sesion';
            btnLogin.disabled = false;
        }
    });
}

function mostrarAlerta(mensaje) {
    var alerta = document.getElementById('alertaError');
    alerta.textContent = mensaje;
    alerta.style.display = 'block';
}

// Permitir login con Enter
document.addEventListener('keydown', function(e) {
    if (e.key === 'Enter') manejarLogin();
});
