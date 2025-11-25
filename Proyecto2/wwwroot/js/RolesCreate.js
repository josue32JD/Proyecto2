$(document).ready(function () {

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

    // Eventos en tiempo real
    $('#NombreRol').blur(validarNombreRol).keyup(validarNombreRol);


    $('#FormularioRol').submit(function (e) {
        e.preventDefault();

        // Validar
        if (!validarNombreRol()) {
            return;
        }

         // Preparar datos para la API
        var datos = {
            NombreRol: $('#NombreRol').val().trim(),
            Descripcion: $('#Descripcion').val().trim(),
            Activo: true
        };

        // Deshabilitar botón
        var $btn = $('button[type="submit"]');
        $btn.prop('disabled', true);
        $('#btnTexto').addClass('d-none');
        $('#btnSpinner').removeClass('d-none');

        // Enviar los datos a la API usando AJAX con token
        ajaxConToken({
            url: API_URL + '/RolesApi',// URL de la API para crear el rol
            type: 'POST', // Método POST para crear un recurso
            data: JSON.stringify(datos),// Convertir el objeto "datos" a JSON
            success: function (response) {// Si la API responde correctamente
                alert(response.mensaje);
                window.location.href = '/Roles/Index';
            },
            error: function (xhr) {
                var mensaje = 'Error al crear rol';
                if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                    mensaje = xhr.responseJSON.mensaje;
                }
                alert(mensaje);

                // Rehabilitar botón
                $btn.prop('disabled', false);
                $('#btnTexto').removeClass('d-none');
                $('#btnSpinner').addClass('d-none');
            }
        });
    });
});