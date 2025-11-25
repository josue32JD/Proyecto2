$(document).ready(function () {
    cargarUsuariosConRoles();

    // Buscador en tiempo real
    $('#buscarUsuario').on('keyup', function () {
        var valor = $(this).val().toLowerCase();
        var filasMostradas = 0;

        $('#tablaUsuarios tbody tr').filter(function () {
            var coincide = $(this).text().toLowerCase().indexOf(valor) > -1;
            $(this).toggle(coincide);
            if (coincide) filasMostradas++;
        });

        // Actualizar contador
        $('#totalUsuarios').text(filasMostradas);
    });
});

// Cargar lista de docentes con sus roles
function cargarUsuariosConRoles() {
    $('#spinner').removeClass('d-none');
    $('#sinDatos').addClass('d-none');
    $('#contenedorBusqueda').hide();
    $('#contenedorTabla').hide();

    ajaxConToken({
        url: API_URL + '/AsignarRolAPI',
        type: 'GET',
        success: function (usuarios) {
            $('#spinner').addClass('d-none');

            if (!usuarios || usuarios.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            // Mostrar tabla y buscador
            $('#contenedorBusqueda').show();
            $('#contenedorTabla').show();
            $('#totalUsuarios').text(usuarios.length);

            var tbody = $('#tablaUsuarios tbody');
            tbody.empty();

            $.each(usuarios, function (index, usuario) {
            
                var rolesHtml = '';

                if (usuario.listaRoles && usuario.listaRoles.length > 0) {
                    $.each(usuario.listaRoles, function (i, rol) {
                        rolesHtml += `<span class="badge bg-primary me-1 mb-1">${rol}</span>`;
                    });
                } else {
                    rolesHtml = '<span class="text-muted fst-italic">Sin roles asignados</span>';
                }

                var fila = `
                    <tr>
                        <td><strong>${usuario.usuario}</strong></td>
                        <td>${usuario.nombreCompleto}</td>
                        <td><small>${usuario.email}</small></td>
                        <td>${rolesHtml}</td>
                        <td class="text-center">
                            <button class="btn btn-sm btn-primary" 
                                    onclick="abrirModalAsignarRol(${usuario.idDocente}, '${escaparComillas(usuario.nombreCompleto)}')"
                                    title="Gestionar roles">
                                <i class="bi bi-gear-fill"></i> Gestionar
                            </button>
                        </td>
                    </tr>
                `;
                tbody.append(fila);
            });
        },
        error: function (xhr, status, error) {
            $('#spinner').addClass('d-none');
            console.error('Error al cargar usuarios:', error);
            mostrarMensaje('Error al cargar usuarios: ' + error, false);
        }
    });
}

// Función helper para escapar comillas en nombres
function escaparComillas(texto) {
    return texto.replace(/'/g, "\\'").replace(/"/g, '&quot;');
}

// Abrir modal para asignar/gestionar roles
function abrirModalAsignarRol(idDocente, nombreDocente) {
    $('#modalAsignarRol').modal('show');
    $('#nombreDocenteModal').text(nombreDocente);
    $('#idDocenteHidden').val(idDocente);
    $('#selectRol').val('');

    // Cargar roles disponibles
    cargarRolesDisponibles();

    // Cargar roles actuales del docente
    cargarRolesActuales(idDocente);
}

// Cargar roles disponibles para asignar
function cargarRolesDisponibles() {
    ajaxConToken({
        url: API_URL + '/RolesApi',
        type: 'GET',
        success: function (roles) {
            var select = $('#selectRol');
            select.empty();
            select.append('<option value="">-- Seleccione un rol --</option>');

            $.each(roles, function (i, rol) {
                if (rol.activo) {
                    select.append(`<option value="${rol.idRol}" data-nombre="${rol.nombreRol}">${rol.nombreRol}</option>`);
                }
            });
        },
        error: function () {
            $('#selectRol').html('<option value="">Error al cargar roles</option>');
            mostrarMensaje('Error al cargar roles disponibles', false);
        }
    });
}

// Cargar roles actuales del docente
function cargarRolesActuales(idDocente) {
    $('#rolesActualesList').html(`
        <div class="text-center">
            <div class="spinner-border spinner-border-sm text-primary" role="status">
                <span class="visually-hidden">Cargando...</span>
            </div>
        </div>
    `);

    ajaxConToken({
        url: API_URL + '/AsignarRolAPI/docente/' + idDocente,
        type: 'GET',
        success: function (roles) {
            var container = $('#rolesActualesList');
            container.empty();

            if (roles && roles.length > 0) {
                $.each(roles, function (i, rol) {
                    var fechaFormateada = new Date(rol.fechaAsignacion).toLocaleDateString('es-ES', {
                        year: 'numeric',
                        month: 'long',
                        day: 'numeric'
                    });

                    var asignadoPor = rol.asignadoPorNombre ? rol.asignadoPorNombre : 'Sistema';

                    var card = `
                        <div class="d-flex justify-content-between align-items-center mb-2 p-3 border rounded bg-light">
                            <div class="flex-grow-1">
                                <h6 class="mb-1">
                                    <span class="badge bg-success">${rol.nombreRol}</span>
                                </h6>
                                <small class="text-muted d-block">
                                    <i class="bi bi-calendar"></i> Asignado: ${fechaFormateada}
                                </small>
                                <small class="text-muted d-block">
                                    <i class="bi bi-person"></i> Por: ${asignadoPor}
                                </small>
                            </div>
                            <button class="btn btn-sm btn-danger" 
                                    onclick="quitarRol(${rol.idUsuarioRol}, ${idDocente}, '${escaparComillas(rol.nombreRol)}')"
                                    title="Quitar este rol">
                                <i class="bi bi-trash"></i> Quitar
                            </button>
                        </div>
                    `;
                    container.append(card);
                });
            } else {
                container.html(`
                    <div class="text-center text-muted py-3">
                        <i class="bi bi-inbox fs-1"></i>
                        <p class="mb-0">No tiene roles asignados.</p>
                    </div>
                `);
            }
        },
        error: function () {
            $('#rolesActualesList').html(`
                <div class="alert alert-danger">
                    <i class="bi bi-exclamation-triangle"></i> Error al cargar roles actuales
                </div>
            `);
        }
    });
}

// Asignar rol al docente
function asignarRol() {
    var idDocente = parseInt($('#idDocenteHidden').val());
    var idRol = parseInt($('#selectRol').val());
    var nombreRol = $('#selectRol option:selected').data('nombre');

    if (!idRol) {
        mostrarMensaje('Debe seleccionar un rol', false);
        return;
    }

    var datos = {
        IdDocente: idDocente,
        IdRol: idRol,
        NombreRol: nombreRol
    };

    // Deshabilitar botón mientras procesa
    var btn = event.target;
    var textoOriginal = $(btn).html();
    $(btn).prop('disabled', true).html('<i class="spinner-border spinner-border-sm"></i> Asignando...');

    ajaxConToken({
        url: API_URL + '/AsignarRolAPI/asignar',
        type: 'POST',
        data: JSON.stringify(datos),
        success: function (response) {
            mostrarMensaje(response.mensaje, true);
            cargarRolesActuales(idDocente);
            cargarUsuariosConRoles();
            $('#selectRol').val('');
            $(btn).prop('disabled', false).html(textoOriginal);
        },
        error: function (xhr) {
            var mensaje = 'Error al asignar rol';
            if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
            $(btn).prop('disabled', false).html(textoOriginal);
        }
    });
}

// Quitar rol a un docente
function quitarRol(idUsuarioRol, idDocente, nombreRol) {
    if (!confirm(`¿Está seguro que desea quitar el rol "${nombreRol}"?\n\nEsta acción se registrará en la bitácora del sistema.`)) {
        return;
    }

    var datos = {
        IdUsuarioRol: idUsuarioRol,
        IdDocente: idDocente
    };

    ajaxConToken({
        url: API_URL + '/AsignarRolAPI/quitar',
        type: 'PUT',
        data: JSON.stringify(datos),
        success: function (response) {
            mostrarMensaje(response.mensaje, true);
            cargarRolesActuales(idDocente);
            cargarUsuariosConRoles();
        },
        error: function (xhr) {
            var mensaje = 'Error al quitar rol';
            if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
        }
    });
}

// Mostrar mensajes de éxito o error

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