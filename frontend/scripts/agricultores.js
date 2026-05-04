// agricultores.js - Gestion de agricultores (Vendedor)
// Tablas relacionadas: Persona, Usuario, Vendedor, Telefono, TipoTelefono, Direccion

// Verificar sesion
var sesionGuardada = sessionStorage.getItem('adminSesion');
if (!sesionGuardada) {
    window.location.href = 'login.html';
}

// Datos de prueba - se reemplazan con llamadas al backend
// Cada registro representa el JOIN de:
// Vendedor -> Persona -> Usuario, Telefono (TipoTelefono), Direccion
var listaAgricultores = [
    {
        idVendedor: 1,
        idPersona: 1,
        nombre: 'Milton',
        apellido: 'David',
        correo: 'usuario1@example.com',
        telefono: '3001234567',
        tipoTelefono: 'celular',
        municipio: 'Teziutlan',
        ciudad: 'Teziutlan',
        estadoDireccion: 'Puebla',
        descripcion: 'Productor de tomates y vegetales frescos',
        fechaRegistro: '2026-04-10',
        activo: true,
        verificado: true
    },
    {
        idVendedor: 2,
        idPersona: 3,
        nombre: 'Angel',
        apellido: 'Marti',
        correo: 'usuario3@example.com',
        telefono: '3105551234',
        tipoTelefono: 'celular',
        municipio: 'Cuetzalan',
        ciudad: 'Cuetzalan del Progreso',
        estadoDireccion: 'Puebla',
        descripcion: 'Cultivo de maiz y granos diversos',
        fechaRegistro: '2026-04-15',
        activo: true,
        verificado: false
    }
];

// Tipos de telefono disponibles (tabla TipoTelefono)
var tiposTelefono = ['celular', 'casa', 'oficina', 'otro'];

var modoEdicion = false;
var idEnEdicion = null;

function renderizarTabla(lista) {
    var tbody = document.getElementById('tablaAgricultores');
    var html = '';

    document.getElementById('contadorAgricultores').textContent = lista.length + ' agricultores';

    if (lista.length === 0) {
        html = '<tr><td colspan="9" class="mensajeVacio">No se encontraron agricultores</td></tr>';
    } else {
        for (var i = 0; i < lista.length; i++) {
            var a = lista[i];
            var claseEstado = a.activo ? 'activo' : 'inactivo';
            var textoEstado = a.activo ? 'activo' : 'inactivo';
            var textoBotonEstado = a.activo ? 'Desactivar' : 'Activar';
            var claseBotonEstado = a.activo ? 'btnNaranja' : 'btnVerde';
            var textoVerificado = a.verificado ? 'Si' : 'No';

            html += '<tr>';
            html += '<td>' + a.idVendedor + '</td>';
            html += '<td>' + a.nombre + ' ' + a.apellido + '</td>';
            html += '<td>' + a.correo + '</td>';
            html += '<td>' + a.telefono + ' (' + a.tipoTelefono + ')</td>';
            html += '<td>' + a.municipio + ', ' + a.estadoDireccion + '</td>';
            html += '<td>' + textoVerificado + '</td>';
            html += '<td>' + a.fechaRegistro + '</td>';
            html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + textoEstado + '</span></td>';
            html += '<td>';
            html += '<button class="btn btnAzul btnPequeno" onclick="verDetalles(' + a.idVendedor + ')">Ver</button> ';
            html += '<button class="btn btnGris btnPequeno" onclick="abrirModalEditar(' + a.idVendedor + ')">Editar</button> ';
            html += '<button class="btn ' + claseBotonEstado + ' btnPequeno" onclick="cambiarEstado(' + a.idVendedor + ')">' + textoBotonEstado + '</button> ';
            html += '<button class="btn btnRojo btnPequeno" onclick="eliminarAgricultor(' + a.idVendedor + ')">Eliminar</button>';
            html += '</td>';
            html += '</tr>';
        }
    }

    tbody.innerHTML = html;
}

function filtrarAgricultores() {
    var textoBusqueda = document.getElementById('buscarAgricultor').value.toLowerCase();
    var estadoSeleccionado = document.getElementById('filtroEstado').value;

    var listaFiltrada = listaAgricultores.filter(function(a) {
        var coincideTexto = (a.nombre + ' ' + a.apellido).toLowerCase().includes(textoBusqueda)
            || a.correo.toLowerCase().includes(textoBusqueda)
            || a.municipio.toLowerCase().includes(textoBusqueda);
        var coincideEstado = estadoSeleccionado === ''
            || (estadoSeleccionado === 'activo' && a.activo)
            || (estadoSeleccionado === 'inactivo' && !a.activo);
        return coincideTexto && coincideEstado;
    });

    renderizarTabla(listaFiltrada);
}

function abrirModalAgregar() {
    modoEdicion = false;
    idEnEdicion = null;
    document.getElementById('tituloModal').textContent = 'Agregar Agricultor';
    document.getElementById('formularioAgricultor').reset();
    document.getElementById('idAgricultor').value = '';
    document.getElementById('grupoContrasena').style.display = 'block';
    limpiarErroresModal();
    document.getElementById('modalAgricultor').classList.add('visible');
}

function abrirModalEditar(id) {
    var agricultor = listaAgricultores.find(function(a) { return a.idVendedor === id; });
    if (!agricultor) return;

    modoEdicion = true;
    idEnEdicion = id;
    document.getElementById('tituloModal').textContent = 'Editar Agricultor';
    document.getElementById('idAgricultor').value = agricultor.idVendedor;
    document.getElementById('nombre').value = agricultor.nombre;
    document.getElementById('apellido').value = agricultor.apellido;
    document.getElementById('correo').value = agricultor.correo;
    document.getElementById('telefono').value = agricultor.telefono;
    document.getElementById('tipoTelefono').value = agricultor.tipoTelefono;
    document.getElementById('municipio').value = agricultor.municipio;
    document.getElementById('ciudad').value = agricultor.ciudad;
    document.getElementById('descripcion').value = agricultor.descripcion;
    document.getElementById('verificado').checked = agricultor.verificado;
    document.getElementById('grupoContrasena').style.display = 'none';
    limpiarErroresModal();
    document.getElementById('modalAgricultor').classList.add('visible');
}

function cerrarModal() {
    document.getElementById('modalAgricultor').classList.remove('visible');
}

function limpiarErroresModal() {
    var idsErrores = [
        'errorNombre', 'errorApellido', 'errorCorreo',
        'errorTelefono', 'errorMunicipio', 'errorDescripcion',
        'errorContrasena'
    ];
    for (var i = 0; i < idsErrores.length; i++) {
        document.getElementById(idsErrores[i]).textContent = '';
    }
}

function guardarAgricultor() {
    limpiarErroresModal();
    var hayError = false;

    var nombre = document.getElementById('nombre').value.trim();
    var apellido = document.getElementById('apellido').value.trim();
    var correo = document.getElementById('correo').value.trim();
    var telefono = document.getElementById('telefono').value.trim();
    var tipoTelefono = document.getElementById('tipoTelefono').value;
    var municipio = document.getElementById('municipio').value.trim();
    var ciudad = document.getElementById('ciudad').value.trim();
    var descripcion = document.getElementById('descripcion').value.trim();
    var verificado = document.getElementById('verificado').checked;
    var contrasena = document.getElementById('contrasena').value.trim();

    if (nombre === '') { document.getElementById('errorNombre').textContent = 'El nombre es obligatorio'; hayError = true; }
    if (apellido === '') { document.getElementById('errorApellido').textContent = 'El apellido es obligatorio'; hayError = true; }
    if (correo === '') { document.getElementById('errorCorreo').textContent = 'El correo es obligatorio'; hayError = true; }
    if (telefono === '') { document.getElementById('errorTelefono').textContent = 'El telefono es obligatorio'; hayError = true; }
    if (municipio === '') { document.getElementById('errorMunicipio').textContent = 'El municipio es obligatorio'; hayError = true; }
    if (descripcion === '') { document.getElementById('errorDescripcion').textContent = 'La descripcion es obligatoria'; hayError = true; }
    if (!modoEdicion && contrasena === '') { document.getElementById('errorContrasena').textContent = 'La contraseña es obligatoria'; hayError = true; }

    if (hayError) return;

    // Guardar en el backend
    // POST /api/vendedores -> inserta en Persona, Usuario, Vendedor, Telefono, Direccion
    if (modoEdicion) {
        var indice = listaAgricultores.findIndex(function(a) { return a.idVendedor === idEnEdicion; });
        if (indice !== -1) {
            listaAgricultores[indice].nombre = nombre;
            listaAgricultores[indice].apellido = apellido;
            listaAgricultores[indice].correo = correo;
            listaAgricultores[indice].telefono = telefono;
            listaAgricultores[indice].tipoTelefono = tipoTelefono;
            listaAgricultores[indice].municipio = municipio;
            listaAgricultores[indice].ciudad = ciudad;
            listaAgricultores[indice].descripcion = descripcion;
            listaAgricultores[indice].verificado = verificado;
        }
        alert('Agricultor actualizado correctamente');
    } else {
        var nuevoId = listaAgricultores.length > 0
            ? Math.max.apply(null, listaAgricultores.map(function(a) { return a.idVendedor; })) + 1
            : 1;
        listaAgricultores.push({
            idVendedor: nuevoId,
            idPersona: nuevoId + 10,
            nombre: nombre,
            apellido: apellido,
            correo: correo,
            telefono: telefono,
            tipoTelefono: tipoTelefono,
            municipio: municipio,
            ciudad: ciudad,
            estadoDireccion: '',
            descripcion: descripcion,
            fechaRegistro: new Date().toISOString().split('T')[0],
            activo: true,
            verificado: verificado
        });
        alert('Agricultor registrado. Credenciales -> Correo: ' + correo + ' / Contraseña: ' + contrasena);
    }

    cerrarModal();
    renderizarTabla(listaAgricultores);
}

function cambiarEstado(id) {
    var agricultor = listaAgricultores.find(function(a) { return a.idVendedor === id; });
    if (!agricultor) return;

    var accion = agricultor.activo ? 'desactivar' : 'activar';
    if (confirm('¿Desea ' + accion + ' a ' + agricultor.nombre + ' ' + agricultor.apellido + '?')) {
        // Actualizar Usuario.activo en el backend
        agricultor.activo = !agricultor.activo;
        renderizarTabla(listaAgricultores);
    }
}

function eliminarAgricultor(id) {
    var agricultor = listaAgricultores.find(function(a) { return a.idVendedor === id; });
    if (!agricultor) return;

    if (confirm('¿Esta seguro que desea eliminar a ' + agricultor.nombre + ' ' + agricultor.apellido + '? Esta accion no se puede deshacer.')) {
        // Eliminar en el backend - elimina en cascada: Persona -> Usuario, Vendedor, Telefono, Direccion
        listaAgricultores = listaAgricultores.filter(function(a) { return a.idVendedor !== id; });
        renderizarTabla(listaAgricultores);
    }
}

function verDetalles(id) {
    var a = listaAgricultores.find(function(a) { return a.idVendedor === id; });
    if (!a) return;

    var textoVerificado = a.verificado ? 'Si' : 'No';
    var textoEstado = a.activo ? 'activo' : 'inactivo';

    var html = '<table style="width:100%; border-collapse: collapse; font-size: 13px;">';
    html += '<tr><td style="padding:8px; font-weight:bold; width:38%; color:#555; border-bottom:1px solid #eee;">ID Vendedor:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.idVendedor + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Nombre completo:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.nombre + ' ' + a.apellido + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Correo:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.correo + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Telefono:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.telefono + ' (' + a.tipoTelefono + ')</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Ubicacion:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.municipio + ', ' + (a.ciudad || '') + ', ' + (a.estadoDireccion || '') + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Descripcion:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.descripcion + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Verificado:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + textoVerificado + '</td></tr>';
    html += '<tr style="background:#f9f9f9;"><td style="padding:8px; font-weight:bold; color:#555; border-bottom:1px solid #eee;">Fecha de registro:</td><td style="padding:8px; border-bottom:1px solid #eee;">' + a.fechaRegistro + '</td></tr>';
    html += '<tr><td style="padding:8px; font-weight:bold; color:#555;">Estado:</td><td style="padding:8px;"><span class="etiquetaEstado ' + (a.activo ? 'activo' : 'inactivo') + '">' + textoEstado + '</span></td></tr>';
    html += '</table>';

    document.getElementById('contenidoDetalles').innerHTML = html;
    document.getElementById('modalDetalles').classList.add('visible');
}

function cerrarModalDetalles() {
    document.getElementById('modalDetalles').classList.remove('visible');
}

function cerrarSesion() {
    if (confirm('¿Desea cerrar la sesion?')) {
        sessionStorage.removeItem('adminSesion');
        window.location.href = 'login.html';
    }
}

document.getElementById('buscarAgricultor').addEventListener('input', filtrarAgricultores);
document.getElementById('filtroEstado').addEventListener('change', filtrarAgricultores);

renderizarTabla(listaAgricultores);
