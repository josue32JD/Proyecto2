$(document).ready(function () {
    cargarCursos();
});

// Cargar lista de cursos
function cargarCursos() {
    $('#spinner').show();
    $('#sinDatos').addClass('d-none');

    ajaxConToken({
        url: API_URL + '/CursosApi/',
        type: 'GET',
        success: function (cursos) {
            $('#spinner').hide();

            if (!cursos || cursos.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            var tbody = $('#tablaCursos tbody');
            tbody.empty();

            $.each(cursos, function (index, item) {
                var estadoBadge = item.activo
                    ? '<span class="badge bg-success">Activo</span>'
                    : '<span class="badge bg-secondary">Inactivo</span>';

                var fila = `
                    <tr>
                        <td>${item.nombre}</td>
                        <td>${item.codigo}</td>
                        <td>${item.creditos || 'N/A'}</td>
                        <td class="text-center">${estadoBadge}</td>
                        <td class="text-center">

                            </a>
                             <a href="/Cursos/Details/${item.idCurso}"
                               class="btn btn-sm btn-info">
                               <i class="fas fa-eye"></i> Ver
                             </a>
                            <a href="/Cursos/Edit/${item.idCurso}" 
                               class="btn btn-sm btn-warning solo-admin">
                               Editar
                            </a>
                            <button onclick="confirmarEliminar(${item.idCurso}, '${escaparComillas(item.nombre)}')" 
                                    class="btn btn-sm btn-danger solo-admin">
                               Eliminar
                            </button>
                        </td>
                    </tr>
                `;
                tbody.append(fila);
            });
        },
        error: function (xhr, status, error) {
            $('#spinner').hide();
            alert('Error al cargar cursos: ' + error);
        }
    });
}

// Función para escapar comillas
function escaparComillas(texto) {
    return texto.replace(/'/g, "\\'").replace(/"/g, '&quot;');
}

// Confirmar eliminación
function confirmarEliminar(idCurso, nombreCurso) {
    cursoAEliminar = idCurso;

    // Mostrar nombre en el modal
    $('#nombreCursoEliminar').text(nombreCurso);

    // Abrir modal
    var modal = new bootstrap.Modal(document.getElementById('modalEliminarCurso'));
    modal.show();

    // Evento del botón Eliminar
    $('#btnConfirmarEliminar').off().on('click', function () {
        eliminarCurso(cursoAEliminar);
        modal.hide();
    });
}

// Eliminar curso
function eliminarCurso(idCurso) {
    ajaxConToken({
        url: API_URL + '/CursosApi/' + idCurso,
        type: 'DELETE',
        success: function (response) {
            mostrarMensaje(response.mensaje, true);
            cargarCursos(); 
        },
        error: function (xhr) {
            var mensaje = 'Error al eliminar el curso';
            if (xhr.responseJSON && xhr.responseJSON.detalle) {
                mensaje = xhr.responseJSON.detalle;
            } else if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
        }
    });
}

// Mostrar mensajes
function mostrarMensaje(texto, exito) {
    var tipo = exito ? 'alert-success' : 'alert-danger';
    $('.alert').remove();
    $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
        .text(texto)
        .hide()
        .prependTo('.card-body')
        .fadeIn(300)
        .delay(3000)
        .fadeOut(600, function () { $(this).remove(); });
}