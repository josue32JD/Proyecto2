
var rolAEliminar = null; 

$(document).ready(function () {
    cargarRoles();
});

// Cargar lista de roles
function cargarRoles() {
    // Mostrar spinner
    $('#spinner').show();
    $('#tablaContainer').addClass('d-none');
    $('#sinDatos').addClass('d-none');

    // Llamar a la API
    ajaxConToken({
        url: API_URL + '/RolesApi',
        type: 'GET',
        success: function (roles) {
            // Ocultar spinner
            $('#spinner').hide();

            // Verificar si hay datos
            if (roles.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            // Mostrar tabla
            $('#tablaContainer').removeClass('d-none');

            // Llenar tabla
            var tbody = $('#tablaRoles tbody');
            tbody.empty();

            $.each(roles, function (index, rol) {
                // Estado
                var estadoBadge = rol.activo
                    ? '<span class="badge bg-success">Activo</span>'
                    : '<span class="badge bg-secondary">Inactivo</span>';

                // Fecha
                var fecha = formatearFecha(rol.fechaCreacion);

                // Botones
                var botonesHtml = `
                    <a href="/Roles/Edit/${rol.idRol}" class="btn btn-sm btn-warning">
                        <i class="bi bi-pencil"></i> Editar
                    </a>
                    <button class="btn btn-sm btn-danger" onclick="confirmarEliminar(${rol.idRol}, '${rol.nombreRol}')">
                        <i class="bi bi-trash"></i> Eliminar
                    </button>
                `;

                var fila = `
                    <tr>
                        <td><strong>${rol.nombreRol}</strong></td>
                        <td>${rol.descripcion || 'Sin descripción'}</td>
                        <td>${estadoBadge}</td>
                        <td>${fecha}</td>
                        <td>${botonesHtml}</td>
                    </tr>
                `;
                tbody.append(fila);
            });
        },
        error: function (xhr) {
            $('#spinner').hide();
            alert('Error al cargar roles');
        }
    });
}

// Abrir modal de confirmación
function confirmarEliminar(idRol, nombreRol) {
    rolAEliminar = idRol;
    $('#nombreRolEliminar').text(nombreRol);
    var modal = new bootstrap.Modal(document.getElementById('modalEliminarRol'));
    modal.show();
}

// Botón del modal
$('#btnConfirmarEliminar').click(function () {
    if (rolAEliminar !== null) {
        eliminarRol(rolAEliminar);
        rolAEliminar = null;
        var modalEl = document.getElementById('modalEliminarRol');
        var modal = bootstrap.Modal.getInstance(modalEl);
        modal.hide();
    }
});

// Eliminar rol
function eliminarRol(idRol) {
    ajaxConToken({
        url: API_URL + '/RolesApi/' + idRol,
        type: 'DELETE',
        success: function (response) {
            mostrarMensaje(response.mensaje, true);
            cargarRoles(); 
        },
        error: function (xhr) {
            var mensaje = 'Error al eliminar rol';
            if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
        }
    });
}

// Formatear fecha
function formatearFecha(fecha) {
    if (!fecha) return '';
    var d = new Date(fecha);
    var dia = ('0' + d.getDate()).slice(-2);
    var mes = ('0' + (d.getMonth() + 1)).slice(-2);
    var anio = d.getFullYear();
    return `${dia}/${mes}/${anio}`;
}

// MOSTRAR MENSAJES
function mostrarMensaje(texto, exito) {
    var tipo = exito ? 'alert-success' : 'alert-danger';
    $('.alert-dismissible').remove();
    $('<div class="alert ' + tipo + ' alert-dismissible fade show" role="alert"></div>')
        .html(texto + '<button type="button" class="btn-close" data-bs-dismiss="alert"></button>')
        .hide()
        .appendTo('.card-body')
        .fadeIn(300)
        .delay(3000)
        .fadeOut(600, function () { $(this).remove(); });
}