$(document).ready(function () {
    cargarAsignaciones();

    // Buscador en tiempo real
    $('#buscarAsignacion').on('keyup', function () {
        var valor = $(this).val().toLowerCase();
        var filasMostradas = 0;

        $('#tablaAsignaciones tbody tr').filter(function () {
            var coincide = $(this).text().toLowerCase().indexOf(valor) > -1;
            $(this).toggle(coincide);
            if (coincide) filasMostradas++;
        });

        $('#totalAsignaciones').text(filasMostradas);
    });
});

// Cargar todas las asignaciones
function cargarAsignaciones() {
    $('#spinner').removeClass('d-none');
    $('#sinDatos').addClass('d-none');
    $('#contenedorBusqueda').hide();
    $('#contenedorTabla').hide();

    ajaxConToken({
        url: API_URL + '/DocentesCursosApi',
        type: 'GET',
        success: function (asignaciones) {
            $('#spinner').addClass('d-none');

            if (!asignaciones || asignaciones.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            $('#contenedorBusqueda').show();
            $('#contenedorTabla').show();
            $('#totalAsignaciones').text(asignaciones.length);

            var tbody = $('#tablaAsignaciones tbody');
            tbody.empty();

            $.each(asignaciones, function (index, item) {
                var fechaFormateada = new Date(item.fechaAsignacion).toLocaleDateString('es-ES');
                var horario = item.horario || 'No especificado';

                var fila = `
                    <tr>
                        <td><strong>${item.nombreDocente}</strong></td>
                        <td><small>${item.emailDocente}</small></td>
                        <td>${item.nombreCurso}</td>
                        <td><code>${item.codigoCurso}</code></td>
                        <td><span class="badge bg-info">${item.nombreCuatrimestre}</span></td>
                        <td><small>${horario}</small></td>
                        <td><small>${fechaFormateada}</small></td>
                        <td class="text-center solo-admin">
                            <button class="btn btn-sm btn-danger" 
                                    onclick="confirmarEliminar(${item.idDocenteCurso}, '${escaparComillas(item.nombreDocente)}', '${escaparComillas(item.nombreCurso)}')">
                                <i class="bi bi-trash"></i> Quitar
                            </button>
                        </td>
                    </tr>
                `;
                tbody.append(fila);
            });
        },
        error: function (xhr, status, error) {
            $('#spinner').addClass('d-none');
            console.error('Error al cargar asignaciones:', error);
            mostrarMensaje('Error al cargar asignaciones: ' + error, false);
        }
    });
}

// Abrir modal para asignar
function abrirModalAsignar() {
    $('#modalAsignar').modal('show');
    $('#formAsignar')[0].reset();
    $('#ddlCurso').prop('disabled', true).html('<option value="">Primero seleccione un cuatrimestre</option>');

    cargarDocentes();
    cargarCuatrimestres();
}

// Cargar docentes
function cargarDocentes() {
    ajaxConToken({
        url: API_URL + '/DocentesApi',
        type: 'GET',
        success: function (docentes) {
            var select = $('#ddlDocente');
            select.empty();
            select.append('<option value="">-- Seleccione un docente --</option>');

            $.each(docentes, function (i, docente) {
                if (docente.activo) {
                    select.append(`<option value="${docente.idDocente}">${docente.nombre} ${docente.apellidos}</option>`);
                }
            });
        },
        error: function () {
            $('#ddlDocente').html('<option value="">Error al cargar docentes</option>');
        }
    });
}

// Cargar cuatrimestres
function cargarCuatrimestres() {
    ajaxConToken({
        url: API_URL + '/EstudiantesApi/DropDownCuatris',
        type: 'GET',
        success: function (cuatrimestres) {
            var select = $('#ddlCuatrimestre');
            select.empty();
            select.append('<option value="">-- Seleccione un cuatrimestre --</option>');

            $.each(cuatrimestres, function (i, item) {
                select.append(`<option value="${item.value}">${item.text}</option>`);
            });
        },
        error: function () {
            $('#ddlCuatrimestre').html('<option value="">Error al cargar cuatrimestres</option>');
        }
    });
}

// Cuando cambia el cuatrimestre, cargar cursos
$('#ddlCuatrimestre').change(function () {
    var idCuatrimestre = $(this).val();

    if (!idCuatrimestre) {
        $('#ddlCurso').prop('disabled', true).html('<option value="">Primero seleccione un cuatrimestre</option>');
        return;
    }

    cargarCursosPorCuatrimestre(idCuatrimestre);
});

// Cargar cursos por cuatrimestre
function cargarCursosPorCuatrimestre(idCuatrimestre) {
    $('#ddlCurso').html('<option value="">Cargando cursos...</option>').prop('disabled', true);

    ajaxConToken({
        url: API_URL + '/DocentesCursosApi/cursos-cuatrimestre/' + idCuatrimestre,
        type: 'GET',
        success: function (cursos) {
            var select = $('#ddlCurso');
            select.empty().prop('disabled', false);
            select.append('<option value="">-- Seleccione un curso --</option>');

            if (!cursos || cursos.length === 0) {
                select.html('<option value="">No hay cursos en este cuatrimestre</option>').prop('disabled', true);
                return;
            }

            $.each(cursos, function (i, curso) {
                select.append(`<option value="${curso.idCursoCuatrimestre}">${curso.nombreCurso} (${curso.codigoCurso})</option>`);
            });
        },
        error: function () {
            $('#ddlCurso').html('<option value="">Error al cargar cursos</option>').prop('disabled', true);
        }
    });
}

// Guardar asignación
function guardarAsignacion() {
    var idDocente = parseInt($('#ddlDocente').val());
    var idCursoCuatrimestre = parseInt($('#ddlCurso').val());
    var horario = $('#txtHorario').val().trim();

    // Validaciones
    if (!idDocente) {
        mostrarMensaje('Debe seleccionar un docente', false);
        return;
    }

    if (!idCursoCuatrimestre) {
        mostrarMensaje('Debe seleccionar un curso', false);
        return;
    }

    var datos = {
        IdDocente: idDocente,
        IdCursoCuatrimestre: idCursoCuatrimestre,
        Horario: horario || null
    };

    ajaxConToken({
        url: API_URL + '/DocentesCursosApi',
        type: 'POST',
        data: JSON.stringify(datos),
        success: function (response) {
            $('#modalAsignar').modal('hide');
            mostrarMensaje(response.mensaje, true);
            cargarAsignaciones();
        },
        error: function (xhr) {
            var mensaje = 'Error al asignar docente';
            if (xhr.responseJSON && xhr.responseJSON.detalle) {
                mensaje = xhr.responseJSON.detalle;
            } else if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
        }
    });
}

// Confirmar eliminación
function confirmarEliminar(idDocenteCurso, nombreDocente, nombreCurso) {
    if (!confirm(`¿Está seguro que desea quitar la asignación de:\n\nDocente: ${nombreDocente}\nCurso: ${nombreCurso}\n\nEsta acción se registrará en la bitácora.`)) {
        return;
    }

    eliminarAsignacion(idDocenteCurso);
}

// Eliminar asignación
function eliminarAsignacion(idDocenteCurso) {
    ajaxConToken({
        url: API_URL + '/DocentesCursosApi/' + idDocenteCurso,
        type: 'DELETE',
        success: function (response) {
            mostrarMensaje(response.mensaje, true);
            cargarAsignaciones();
        },
        error: function (xhr) {
            var mensaje = 'Error al eliminar asignación';
            if (xhr.responseJSON && xhr.responseJSON.detalle) {
                mensaje = xhr.responseJSON.detalle;
            } else if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
        }
    });
}

// Función helper para escapar comillas
function escaparComillas(texto) {
    return texto.replace(/'/g, "\\'").replace(/"/g, '&quot;');
}


function mostrarMensaje(texto, exito) {
    var tipo = exito ? 'alert-success' : 'alert-danger';
    $('.alert').remove();
    $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
        .text(texto)
        .hide()
        .appendTo('.card')
        .fadeIn(300)
        .delay(2500)
        .fadeOut(600, function () { $(this).remove(); });
}