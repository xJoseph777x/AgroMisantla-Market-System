// login.js - Logica de la pagina de inicio de sesion

// Redirigir si ya hay sesion activa
var sesionActiva = sessionStorage.getItem('adminSesion');
if (sesionActiva) {
    window.location.href = 'principal.html';
}

var formulario = document.getElementById('formularioLogin');
formulario.addEventListener('submit', function(evento) {
    evento.preventDefault();
    manejarLogin();
});

function manejarLogin() {
    var usuario = document.getElementById('usuario').value.trim();
    var contrasena = document.getElementById('contrasena').value.trim();
    var hayError = false;

    // Limpiar errores
    document.getElementById('errorUsuario').textContent = '';
    document.getElementById('errorContrasena').textContent = '';
    document.getElementById('alertaError').className = 'alertaLogin';
    document.getElementById('alertaError').textContent = '';

    // Validar campos
    if (usuario === '') {
        document.getElementById('errorUsuario').textContent = 'El usuario es obligatorio';
        hayError = true;
    }

    if (contrasena === '') {
        document.getElementById('errorContrasena').textContent = 'La contraseña es obligatoria';
        hayError = true;
    }

    if (hayError) {
        return;
    }

    // Verificar credenciales con el backend
    // El backend valida contra la tabla Usuario (correo + contrasena)
    var credencialesValidas = validarCredenciales(usuario, contrasena);

    if (credencialesValidas) {
        var datosAdmin = {
            nombreUsuario: usuario,
            nombre: 'Administrador',
            horaIngreso: new Date().toISOString()
        };
        sessionStorage.setItem('adminSesion', JSON.stringify(datosAdmin));
        window.location.href = 'principal.html';
    } else {
        var alerta = document.getElementById('alertaError');
        alerta.textContent = 'Usuario o contraseña incorrectos';
        alerta.className = 'alertaLogin error';
    }
}

// Temporal: se reemplaza con llamada al backend
// La validacion real consulta Usuario.correo y Usuario.contrasena (hash)
// y verifica que Persona.rolId corresponda al rol 'admin'
function validarCredenciales(usuario, contrasena) {
    if (usuario === 'admin' && contrasena === 'admin123') {
        return true;
    }
    return false;
}
