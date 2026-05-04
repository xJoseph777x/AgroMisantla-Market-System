// categorias.js - Gestion de categorias de productos
// Tabla relacionada: Categoria

// Verificar sesion
var sesionGuardada = sessionStorage.getItem('adminSesion');
if (!sesionGuardada) {
    window.location.href = 'login.html';
}

// Datos de prueba - se reemplazan con llamadas al backend
// Fuente: Categoria LEFT JOIN Producto (conteo de productos por categoria)
// Categoria.activo = 1 (activa) | 0 (inactiva)
var listaCategorias = [
    { idCategoria: 1, nombre: 'Frutas', descripcion: 'Frutas frescas y de temporada', activo: true, totalProductos: 2 },
    { idCategoria: 2, nombre: 'Vegetales', descripcion: 'Verduras y hortalizas', activo: true, totalProductos: 2 },
    { idCategoria: 3, nombre: 'Granos', descripcion: 'Cereales y granos diversos', activo: true, totalProductos: 1 },
    { idCategoria: 4, nombre: 'Lacteos', descripcion: 'Productos lacteos frescos', activo: true, totalProductos: 0 }
];

var modoEdicion = false;
var idEnEdicion = null;

function renderizarTablaCategorias(lista) {
    var tbody = document.getElementById('tablaCategorias');
    var html = '';

    document.getElementById('contadorCategorias').textContent = lista.length + ' categorias';

    if (lista.length === 0) {
        html = '<tr><td colspan="6" class="mensajeVacio">No se encontraron categorias</td></tr>';
    } else {
        for (var i = 0; i < lista.length; i++) {
            var c = lista[i];
            var claseEstado = c.activo ? 'activo' : 'inactivo';
            var textoEstado = c.activo ? 'activa' : 'inactiva';

            html += '<tr>';
            html += '<td>' + c.idCategoria + '</td>';
            html += '<td><strong>' + c.nombre + '</strong></td>';
            html += '<td>' + c.descripcion + '</td>';
            html += '<td style="text-align: center;">' + c.totalProductos + '</td>';
            html += '<td><span class="etiquetaEstado ' + claseEstado + '">' + textoEstado + '</span></td>';
            html += '<td>';
            html += '<button class="btn btnGris btnPequeno" onclick="abrirModalEditar(' + c.idCategoria + ')">Editar</button> ';
            if (c.activo) {
                html += '<button class="btn btnNaranja btnPequeno" onclick="cambiarEstadoCategoria(' + c.idCategoria + ')">Desactivar</button> ';
            } else {
                html += '<button class="btn btnVerde btnPequeno" onclick="cambiarEstadoCategoria(' + c.idCategoria + ')">Activar</button> ';
            }
            html += '<button class="btn btnRojo btnPequeno" onclick="eliminarCategoria(' + c.idCategoria + ')">Eliminar</button>';
            html += '</td>';
            html += '</tr>';
        }
    }

    tbody.innerHTML = html;
}

function filtrarCategorias() {
    var textoBusqueda = document.getElementById('buscarCategoria').value.toLowerCase();

    var listaFiltrada = listaCategorias.filter(function(c) {
        return c.nombre.toLowerCase().includes(textoBusqueda)
            || c.descripcion.toLowerCase().includes(textoBusqueda);
    });

    renderizarTablaCategorias(listaFiltrada);
}

function abrirModalAgregar() {
    modoEdicion = false;
    idEnEdicion = null;
    document.getElementById('tituloModalCategoria').textContent = 'Nueva Categoria';
    document.getElementById('formularioCategoria').reset();
    document.getElementById('idCategoria').value = '';
    limpiarErroresModal();
    document.getElementById('modalCategoria').classList.add('visible');
}

function abrirModalEditar(id) {
    var categoria = listaCategorias.find(function(c) { return c.idCategoria === id; });
    if (!categoria) return;

    modoEdicion = true;
    idEnEdicion = id;
    document.getElementById('tituloModalCategoria').textContent = 'Editar Categoria';
    document.getElementById('idCategoria').value = categoria.idCategoria;
    document.getElementById('nombreCategoria').value = categoria.nombre;
    document.getElementById('descripcionCategoria').value = categoria.descripcion;
    limpiarErroresModal();
    document.getElementById('modalCategoria').classList.add('visible');
}

function cerrarModal() {
    document.getElementById('modalCategoria').classList.remove('visible');
}

function limpiarErroresModal() {
    document.getElementById('errorNombreCategoria').textContent = '';
    document.getElementById('errorDescripcionCategoria').textContent = '';
}

function guardarCategoria() {
    limpiarErroresModal();
    var hayError = false;

    var nombre = document.getElementById('nombreCategoria').value.trim();
    var descripcion = document.getElementById('descripcionCategoria').value.trim();

    if (nombre === '') {
        document.getElementById('errorNombreCategoria').textContent = 'El nombre es obligatorio';
        hayError = true;
    }

    if (descripcion === '') {
        document.getElementById('errorDescripcionCategoria').textContent = 'La descripcion es obligatoria';
        hayError = true;
    }

    if (hayError) return;

    var nombreDuplicado = listaCategorias.find(function(c) {
        return c.nombre.toLowerCase() === nombre.toLowerCase() && c.idCategoria !== idEnEdicion;
    });

    if (nombreDuplicado) {
        document.getElementById('errorNombreCategoria').textContent = 'Ya existe una categoria con ese nombre';
        return;
    }

    // Guardar en el backend - INSERT/UPDATE Categoria
    if (modoEdicion) {
        var indice = listaCategorias.findIndex(function(c) { return c.idCategoria === idEnEdicion; });
        if (indice !== -1) {
            listaCategorias[indice].nombre = nombre;
            listaCategorias[indice].descripcion = descripcion;
        }
        alert('Categoria actualizada correctamente');
    } else {
        var nuevoId = listaCategorias.length > 0
            ? Math.max.apply(null, listaCategorias.map(function(c) { return c.idCategoria; })) + 1
            : 1;
        listaCategorias.push({
            idCategoria: nuevoId,
            nombre: nombre,
            descripcion: descripcion,
            activo: true,
            totalProductos: 0
        });
        alert('Categoria creada correctamente');
    }

    cerrarModal();
    renderizarTablaCategorias(listaCategorias);
}

function cambiarEstadoCategoria(id) {
    var categoria = listaCategorias.find(function(c) { return c.idCategoria === id; });
    if (!categoria) return;

    var accion = categoria.activo ? 'desactivar' : 'activar';
    if (confirm('¿Desea ' + accion + ' la categoria "' + categoria.nombre + '"?')) {
        // Actualizar Categoria.activo en el backend
        categoria.activo = !categoria.activo;
        renderizarTablaCategorias(listaCategorias);
    }
}

function eliminarCategoria(id) {
    var categoria = listaCategorias.find(function(c) { return c.idCategoria === id; });
    if (!categoria) return;

    if (categoria.totalProductos > 0) {
        alert('No se puede eliminar "' + categoria.nombre + '" porque tiene ' + categoria.totalProductos + ' productos asociados.');
        return;
    }

    if (confirm('¿Esta seguro que desea eliminar la categoria "' + categoria.nombre + '"?')) {
        // Eliminar en el backend - DELETE Categoria
        listaCategorias = listaCategorias.filter(function(c) { return c.idCategoria !== id; });
        renderizarTablaCategorias(listaCategorias);
    }
}

function cerrarSesion() {
    if (confirm('¿Desea cerrar la sesion?')) {
        sessionStorage.removeItem('adminSesion');
        window.location.href = 'login.html';
    }
}

document.getElementById('buscarCategoria').addEventListener('input', filtrarCategorias);

renderizarTablaCategorias(listaCategorias);
