
$(document).ready(function () {

    // Validaciones generales
    function muestraError(input, mensaje) {
        $(input).addClass('is-invalid');
        if ($(input).next('.error-msg').length === 0) {
            $(input).after('<span class="error-msg text-danger">' + mensaje + '</span>');
        } else {
            $(input).next('.error-msg').text(mensaje);
        }
    }

    function limpiar(input) {
        $(input).removeClass('is-invalid');
        $(input).next('.error-msg').remove();
    }

    function validarUsuario() {
        var usuario = $('#Usuario').val().trim();
        if (!usuario || usuario.length < 3) {
            muestraError('#Usuario', 'El usuario es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Usuario');
        return true;
    }

    function validarContrasena() {
        var contra = $('#Contrasena').val().trim();
        if (!contra || contra.length < 3) {
            muestraError('#Contrasena', 'La contraseña debe tener al menos 6 caracteres');
            return false;
        }
        limpiar('#Contrasena');
        return true;
    }

    // Eventos de validación en tiempo real
    $('#Usuario').blur(validarUsuario).keyup(validarUsuario);
    $('#Contrasena').blur(validarContrasena).keyup(validarContrasena);


    
    // Envio por ajax con jwt
    $('#FormularioLogin').submit(function (e) {
        e.preventDefault();

        if (!validarUsuario() || !validarContrasena()) {
            return;
        }

        // Datos a enviar
        var datos = {
            usuario: $('#Usuario').val().trim(),  
            contrasena: $('#Contrasena').val().trim() 
        };

        // Deshabilitar botón
        var $btnTexto = $('#btnTexto');
        var $btnSpinner = $('#btnSpinner');
        var $btn = $('button[type="submit"]');

        $btn.prop('disabled', true);
        $btnTexto.addClass('d-none');
        $btnSpinner.removeClass('d-none');

        // Llamar a la api 
        $.ajax({
            url: API_URL +'/LogginApi/login', 
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(datos),
            success: function (response) {
                if (response.exito) {

                    // Guarda el token y los datos en el Localstore
                    localStorage.setItem('token', response.token);
                    localStorage.setItem('usuario', response.usuario);
                    localStorage.setItem('idDocente', response.idDocente);
                    localStorage.setItem('roles', JSON.stringify(response.roles));
                    localStorage.setItem('expiracion', response.expira);

                    // Mostrar mensaje de éxito
                    mostrarMensaje(response.mensaje, true);

                    // Redirigir después de 1 segundo
                    setTimeout(function () {
                        window.location.href = '/Estudiantes/Index';
                    }, 1000);
                } else {
                    // Login fallido
                    mostrarMensaje(response.mensaje, false);

                    // Rehabilitar botón
                    $btn.prop('disabled', false);
                    $btnTexto.removeClass('d-none');
                    $btnSpinner.addClass('d-none');
                }
            },
            error: function (xhr, status, error) {
                var mensaje = 'Error al conectar con el servidor';

                if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                    mensaje = xhr.responseJSON.mensaje;
                }

                mostrarMensaje(mensaje, false);

                // Rehabilitar botón
                $btn.prop('disabled', false);
                $btnTexto.removeClass('d-none');
                $btnSpinner.addClass('d-none');
            }
        });
    });


    // Funcion para mostrar mensajes 
    function mostrarMensaje(texto, exito) {
        var tipo = exito ? 'alert-success' : 'alert-danger';

        // Remover alertas previas
        $('.alert').remove();

        // Crear nueva alerta
        $('<div class="alert ' + tipo + ' text-center" role="alert"></div>')
            .text(texto)
            .hide()
            .appendTo('.card-body')
            .fadeIn(300)
            .delay(2500)
            .fadeOut(600, function () {
                $(this).remove();
            });
    }


    // Enter en los inputs 
    $('#Usuario').keypress(function (e) {
        if (e.which === 13) { 
            e.preventDefault();
            $('#Contrasena').focus();
        }
    });

    $('#Contrasena').keypress(function (e) {
        if (e.which === 13) { 
            e.preventDefault();
            $('#FormularioLogin').submit();
        }
    });
});