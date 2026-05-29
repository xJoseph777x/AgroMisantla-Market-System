// categorias.js - Gestion de categorias conectado a la API
// Endpoints: GET/POST/PUT/PATCH/DELETE /api/CategoriasWeb

mostrarInfoAdmin();

var todasCategorias = [];

// ----------------------------------------------------------------
// Carga inicial
// ----------------------------------------------------------------
function cargarCategorias() {
    var buscar = document.getElementById('buscarCategoria').value.trim();
    var ruta = '/CategoriasWeb?buscar=' + encodeURIComponent(buscar);

    apiGet(ruta)
        .then(function(res) {
            if (res.status === 401) { window.location.href = 'index.html'; return null; }
            return res.json();
        })
        .then(function(lista) {
            if (!lista) return;
            todasCategorias = lista;
            renderizarTabla(lista);
            document.getElementById('contadorCategorias').textContent = lista.length + ' categorias';
        })
        .catch(function() {
            document.getElementById('tablaCategorias').innerHTML =
                '<tr><td colspan="6" class="mensajeVacio">Error al conectar con el servidor</td></tr>';
        });
}

function renderizarTabla(lista) {
    var tbody = document.getElementById('tablaCategorias');

    if (!lista.length) {
        tbody.innerHTML = '<tr><td colspan="6" class="mensajeVacio">No se encontraron categorias</td></tr>';
        return;
    }

    var html = '';
    lista.forEach(function(c) {
        var claseEstado = c.activo ? 'activo' : 'inactivo';
        var textoEstado = c.activo ? 'Activa' : 'Inactiva';
        html += '<tr>';
        html += '<td>' + c.idCategoria + '</td>';
        html += '<td>' + c.nombre + '</td>';
        html += '<td>' + (c.descripcion || '-') + '</td>';
        html += '<td>' + c.totalProductos + '</td>';
        html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + textoEstado + '</span></td>';
        html += '<td>';
        html += '<button class="btn btnNaranja btnPequeno" onclick="abrirModalEditar(' + c.idCategoria + ')">Editar</button> ';
        html += '<button class="btn btnGris btnPequeno" onclick="cambiarEstadoCategoria(' + c.idCategoria + ')">' + (c.activo ? 'Desactivar' : 'Activar') + '</button> ';
        if (c.totalProductos === 0) {
            html += '<button class="btn btnRojo btnPequeno" onclick="eliminarCategoria(' + c.idCategoria + ')">Eliminar</button>';
        }
        html += '</td>';
        html += '</tr>';
    });
    tbody.innerHTML = html;
}

// ----------------------------------------------------------------
// Modales
// ----------------------------------------------------------------
function abrirModalAgregar() {
    document.getElementById('tituloModalCategoria').textContent = 'Nueva Categoria';
    document.getElementById('formularioCategoria').reset();
    document.getElementById('idCategoria').value = '';
    limpiarErrores();
    document.getElementById('modalCategoria').style.display = 'flex';
}

function abrirModalEditar(idCategoria) {
    var cat = todasCategorias.find(function(c) { return c.idCategoria === idCategoria; });
    if (!cat) return;
    document.getElementById('tituloModalCategoria').textContent = 'Editar Categoria';
    document.getElementById('idCategoria').value = cat.idCategoria;
    document.getElementById('nombreCategoria').value = cat.nombre;
    document.getElementById('descripcionCategoria').value = cat.descripcion || '';
    limpiarErrores();
    document.getElementById('modalCategoria').style.display = 'flex';
}

function cerrarModal() {
    document.getElementById('modalCategoria').style.display = 'none';
}

// ----------------------------------------------------------------
// Guardar
// ----------------------------------------------------------------
function guardarCategoria() {
    var id = document.getElementById('idCategoria').value;
    var cuerpo = {
        nombre: document.getElementById('nombreCategoria').value.trim(),
        descripcion: document.getElementById('descripcionCategoria').value.trim()
    };

    limpiarErrores();
    if (!cuerpo.nombre) {
        document.getElementById('errorNombreCategoria').textContent = 'El nombre es obligatorio';
        return;
    }

    var promesa = id
        ? apiPut('/CategoriasWeb/' + id, cuerpo)
        : apiPost('/CategoriasWeb', cuerpo);

    promesa
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200 || resp.status === 201) {
                cerrarModal();
                cargarCategorias();
            } else {
                document.getElementById('errorNombreCategoria').textContent = resp.data.mensaje || 'Error al guardar';
            }
        })
        .catch(function() { alert('Error al conectar con el servidor'); });
}

// ----------------------------------------------------------------
// Acciones
// ----------------------------------------------------------------
function cambiarEstadoCategoria(idCategoria) {
    if (!confirm('¿Cambiar el estado de esta categoria?')) return;
    apiPatch('/CategoriasWeb/' + idCategoria + '/estado', {})
        .then(function() { cargarCategorias(); })
        .catch(function() { alert('Error al cambiar estado'); });
}

function eliminarCategoria(idCategoria) {
    if (!confirm('¿Eliminar esta categoria?')) return;
    apiDelete('/CategoriasWeb/' + idCategoria)
        .then(function(res) { return res.json().then(function(d) { return { status: res.status, data: d }; }); })
        .then(function(resp) {
            if (resp.status === 200) {
                cargarCategorias();
            } else {
                alert(resp.data.mensaje || 'Error al eliminar');
            }
        })
        .catch(function() { alert('Error al conectar con el servidor'); });
}

// ----------------------------------------------------------------
// Utilidades
// ----------------------------------------------------------------
function limpiarErrores() {
    document.getElementById('errorNombreCategoria').textContent = '';
    document.getElementById('errorDescripcionCategoria').textContent = '';
}

document.getElementById('buscarCategoria').addEventListener('input', cargarCategorias);

cargarCategorias();
