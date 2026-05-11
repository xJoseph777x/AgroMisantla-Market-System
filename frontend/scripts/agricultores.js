// agricultores.js - Gestion de agricultores conectado a la API
// Endpoints: GET/POST/PUT/PATCH/DELETE /api/AgricultoresWeb

mostrarInfoAdmin();

var paginaActual = 1;
var agricultoresFiltrados = [];
var ITEMS_POR_PAGINA = 10;

// ----------------------------------------------------------------
// Carga inicial
// ----------------------------------------------------------------
function cargarAgricultores() {
    var buscar = document.getElementById('buscarAgricultor').value.trim();
    var estado = document.getElementById('filtroEstado').value;

    var ruta = '/AgricultoresWeb?buscar=' + encodeURIComponent(buscar) + '&estado=' + encodeURIComponent(estado);

    apiGet(ruta)
        .then(function(res) {
            if (res.status === 401) {
                window.location.href = 'login.html';
                return null;
            }
            return res.json();
        })
        .then(function(lista) {
            if (!lista) return;
            agricultoresFiltrados = lista;
            paginaActual = 1;
            renderizarTabla();
            document.getElementById('contadorAgricultores').textContent = lista.length + ' agricultores';
        })
        .catch(function() {
            document.getElementById('tablaAgricultores').innerHTML =
                '<tr><td colspan="9" class="mensajeVacio">Error al conectar con el servidor</td></tr>';
        });
}

function renderizarTabla() {
    var tbody = document.getElementById('tablaAgricultores');
    var inicio = (paginaActual - 1) * ITEMS_POR_PAGINA;
    var pagina = agricultoresFiltrados.slice(inicio, inicio + ITEMS_POR_PAGINA);

    if (!pagina.length) {
        tbody.innerHTML = '<tr><td colspan="9" class="mensajeVacio">No se encontraron agricultores</td></tr>';
        document.getElementById('paginacion').innerHTML = '';
        return;
    }

    var html = '';
    pagina.forEach(function(a) {
        var claseEstado = a.activo ? 'activo' : 'inactivo';
        var textoEstado = a.activo ? 'Activo' : 'Inactivo';
        var verificadoTexto = a.verificado ? 'Si' : 'No';
        html += '<tr>';
        html += '<td>' + a.idVendedor + '</td>';
        html += '<td>' + a.nombreCompleto + '</td>';
        html += '<td>' + a.correo + '</td>';
        html += '<td>' + (a.telefono || '-') + '</td>';
        html += '<td>' + (a.municipio || '-') + '</td>';
        html += '<td>' + verificadoTexto + '</td>';
        html += '<td>' + formatearFecha(a.fechaRegistro) + '</td>';
        html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + textoEstado + '</span></td>';
        html += '<td>';
        html += '<button class="btn btnAzul btnPequeno" onclick="verDetalle(' + a.idVendedor + ')">Ver</button> ';
        html += '<button class="btn btnNaranja btnPequeno" onclick="abrirModalEditar(' + a.idVendedor + ')">Editar</button> ';
        html += '<button class="btn btnGris btnPequeno" onclick="cambiarEstado(' + a.idVendedor + ')">' + (a.activo ? 'Desactivar' : 'Activar') + '</button> ';
        html += '<button class="btn btnRojo btnPequeno" onclick="eliminarAgricultor(' + a.idVendedor + ')">Eliminar</button>';
        html += '</td>';
        html += '</tr>';
    });
    tbody.innerHTML = html;
    renderizarPaginacion(agricultoresFiltrados.length);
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
// Ver detalle
// ----------------------------------------------------------------
function verDetalle(idVendedor) {
    apiGet('/AgricultoresWeb/' + idVendedor)
        .then(function(res) { return res.json(); })
        .then(function(a) {
            var html = '';
            html += '<div class="grupoFormulario"><label>Nombre completo</label><p>' + a.nombre + ' ' + a.apellido + '</p></div>';
            html += '<div class="grupoFormulario"><label>Correo</label><p>' + a.correo + '</p></div>';
            html += '<div class="grupoFormulario"><label>Telefono</label><p>' + (a.telefono || '-') + ' (' + (a.tipoTelefono || '-') + ')</p></div>';
            html += '<div class="grupoFormulario"><label>Ubicacion</label><p>' + (a.municipio || '-') + (a.ciudad ? ', ' + a.ciudad : '') + '</p></div>';
            html += '<div class="grupoFormulario"><label>Descripcion</label><p>' + (a.descripcion || 'Sin descripcion') + '</p></div>';
            html += '<div class="grupoFormulario"><label>Verificado</label><p>' + (a.verificado ? 'Si' : 'No') + '</p></div>';
            html += '<div class="grupoFormulario"><label>Fecha de registro</label><p>' + formatearFecha(a.fechaRegistro) + '</p></div>';
            html += '<div class="grupoFormulario"><label>Estado</label><p>' + (a.activo ? 'Activo' : 'Inactivo') + '</p></div>';
            document.getElementById('contenidoDetalles').innerHTML = html;
            document.getElementById('modalDetalles').style.display = 'flex';
        })
        .catch(function() { alert('Error al cargar el detalle'); });
}

// ----------------------------------------------------------------
// Modales
// ----------------------------------------------------------------
function abrirModalAgregar() {
    document.getElementById('tituloModal').textContent = 'Agregar Agricultor';
    document.getElementById('formularioAgricultor').reset();
    document.getElementById('idAgricultor').value = '';
    document.getElementById('grupoContrasena').style.display = 'block';
    limpiarErrores();
    document.getElementById('modalAgricultor').style.display = 'flex';
}

function abrirModalEditar(idVendedor) {
    apiGet('/AgricultoresWeb/' + idVendedor)
        .then(function(res) { return res.json(); })
        .then(function(a) {
            document.getElementById('tituloModal').textContent = 'Editar Agricultor';
            document.getElementById('idAgricultor').value = a.idVendedor;
            document.getElementById('nombre').value = a.nombre;
            document.getElementById('apellido').value = a.apellido;
            document.getElementById('correo').value = a.correo;
            document.getElementById('contrasena').value = '';
            document.getElementById('telefono').value = a.telefono;
            document.getElementById('tipoTelefono').value = a.tipoTelefono || 'celular';
            document.getElementById('municipio').value = a.municipio;
            document.getElementById('ciudad').value = a.ciudad || '';
            document.getElementById('descripcion').value = a.descripcion || '';
            document.getElementById('verificado').checked = a.verificado;
            document.getElementById('grupoContrasena').style.display = 'block';
            limpiarErrores();
            document.getElementById('modalAgricultor').style.display = 'flex';
        })
        .catch(function() { alert('Error al cargar el agricultor'); });
}

function cerrarModal() {
    document.getElementById('modalAgricultor').style.display = 'none';
}

function cerrarModalDetalles() {
    document.getElementById('modalDetalles').style.display = 'none';
}

// ----------------------------------------------------------------
// Guardar (crear o editar)
// ----------------------------------------------------------------
function guardarAgricultor() {
    var id = document.getElementById('idAgricultor').value;
    var cuerpo = {
        nombre: document.getElementById('nombre').value.trim(),
        apellido: document.getElementById('apellido').value.trim(),
        correo: document.getElementById('correo').value.trim(),
        contrasena: document.getElementById('contrasena').value.trim(),
        telefono: document.getElementById('telefono').value.trim(),
        tipoTelefono: document.getElementById('tipoTelefono').value,
        municipio: document.getElementById('municipio').value.trim(),
        ciudad: document.getElementById('ciudad').value.trim(),
        descripcion: document.getElementById('descripcion').value.trim(),
        verificado: document.getElementById('verificado').checked
    };

    limpiarErrores();
    var hayError = false;
    if (!cuerpo.nombre) { document.getElementById('errorNombre').textContent = 'Campo obligatorio'; hayError = true; }
    if (!cuerpo.apellido) { document.getElementById('errorApellido').textContent = 'Campo obligatorio'; hayError = true; }
    if (!cuerpo.correo) { document.getElementById('errorCorreo').textContent = 'Campo obligatorio'; hayError = true; }
    if (!id && !cuerpo.contrasena) { document.getElementById('errorContrasena').textContent = 'Campo obligatorio'; hayError = true; }
    if (!cuerpo.telefono) { document.getElementById('errorTelefono').textContent = 'Campo obligatorio'; hayError = true; }
    if (!cuerpo.municipio) { document.getElementById('errorMunicipio').textContent = 'Campo obligatorio'; hayError = true; }
    if (hayError) return;

    var promesa = id
        ? apiPut('/AgricultoresWeb/' + id, cuerpo)
        : apiPost('/AgricultoresWeb', cuerpo);

    promesa
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200 || resp.status === 201) {
                cerrarModal();
                cargarAgricultores();
            } else {
                alert(resp.data.mensaje || 'Error al guardar');
            }
        })
        .catch(function() { alert('Error al conectar con el servidor'); });
}

// ----------------------------------------------------------------
// Acciones
// ----------------------------------------------------------------
function cambiarEstado(idVendedor) {
    if (!confirm('¿Cambiar el estado de este agricultor?')) return;
    apiPatch('/AgricultoresWeb/' + idVendedor + '/estado', {})
        .then(function() { cargarAgricultores(); })
        .catch(function() { alert('Error al cambiar estado'); });
}

function eliminarAgricultor(idVendedor) {
    if (!confirm('¿Eliminar este agricultor? Se eliminaran todos sus datos.')) return;
    apiDelete('/AgricultoresWeb/' + idVendedor)
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200) {
                cargarAgricultores();
            } else {
                alert(resp.data.mensaje || 'Error al eliminar');
            }
        })
        .catch(function() { alert('Error al conectar con el servidor'); });
}

// ----------------------------------------------------------------
// Filtros y utilidades
// ----------------------------------------------------------------
document.getElementById('buscarAgricultor').addEventListener('input', function() {
    cargarAgricultores();
});

document.getElementById('filtroEstado').addEventListener('change', function() {
    cargarAgricultores();
});

function limpiarErrores() {
    var errores = ['errorNombre','errorApellido','errorCorreo','errorTelefono','errorMunicipio','errorDescripcion','errorContrasena'];
    errores.forEach(function(id) {
        var el = document.getElementById(id);
        if (el) el.textContent = '';
    });
}

function formatearFecha(fechaStr) {
    if (!fechaStr) return '';
    return fechaStr.substring(0, 10);
}

cargarAgricultores();
