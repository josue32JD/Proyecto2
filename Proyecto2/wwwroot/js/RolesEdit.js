
$(document).ready(function () {
    cargarRol(idRol);
});

// Cargar datos del rol
function cargarRol(id) {
    $('#spinner').show();
    $('#contenido').addClass('d-none');

    ajaxConToken({
        url: API_URL + '/RolesApi/' + id,
        type: 'GET',
        success: function (rol) {
            $('#spinner').hide();
            $('#contenido').removeClass('d-none');

            // Llenar formulario
            $('#IdRol').val(rol.idRol);
            $('#NombreRol').val(rol.nombreRol);
            $('#Descripcion').val(rol.descripcion);
            $('#Activo').prop('checked', rol.activo);
        },
        error: function () {
            alert('Error al cargar el rol');
            window.location.href = '/Roles/Index';
        }
    });
}

// VALIDACIONES
function muestraError(input, mensaje) {
    $(input).addClass('is-invalid');
    if ($(input).next('.error-msg').length === 0) {
        $(input).after('<span class="error-msg text-danger small">' + mensaje + '</span>');
    } else {
        $(input).next('.error-msg').text(mensaje);
    }
}

function limpiar(input) {
    $(input).removeClass('is-invalid');
    $(input).next('.error-msg').remove();
}

function validarNombreRol() {
    var nombre = $('#NombreRol').val().trim();
    if (!nombre || nombre.length < 3) {
        muestraError('#NombreRol', 'El nombre del rol debe tener al menos 3 caracteres');
        return false;
    }
    limpiar('#NombreRol');
    return true;
}

$('#NombreRol').blur(validarNombreRol).keyup(validarNombreRol);

// ENVÍO DEL FORMULARIO
$('#FormularioRol').submit(function (e) {
    e.preventDefault();

    if (!validarNombreRol()) {
        return;
    }

    var datos = {
        IdRol: parseInt($('#IdRol').val()),
        NombreRol: $('#NombreRol').val().trim(),
        Descripcion: $('#Descripcion').val().trim(),
        Activo: $('#Activo').is(':checked')
    };

    var $btn = $('button[type="submit"]');
    $btn.prop('disabled', true);
    $('#btnTexto').addClass('d-none');
    $('#btnSpinner').removeClass('d-none');

    ajaxConToken({
        url: API_URL + '/RolesApi/' + datos.IdRol,
        type: 'PUT',
        data: JSON.stringify(datos),
        success: function (response) {
            $('#FormularioRol')[0].reset();
            mostrarMensaje(response.mensaje, true);
            
        },
        error: function (xhr) {
            var mensaje = 'Error al actualizar rol';
            if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);

            // Rehabilitar botón
            $btn.prop('disabled', false);
            $('#btnTexto').removeClass('d-none');
            $('#btnSpinner').addClass('d-none');
        }
    });
});


// Mostrar mensajes
function mostrarMensaje(texto, exito) {
    var tipo = exito ? 'alert-success' : 'alert-danger';
    $('.alert').remove();
    $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
        .text(texto)
        .hide()
        .appendTo('.card-body')
        .fadeIn(300)
        .delay(3000)
        .fadeOut(600, function () { $(this).remove(); });
}