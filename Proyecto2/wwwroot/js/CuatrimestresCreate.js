$(document).ready(function () {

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

    // Validaciones individuales
    function validarNombreCuatri() {
        var nombre = $('#Nombre').val().trim();
        if (!nombre || nombre.length < 3) {
            muestraError('#Nombre', 'El nombre es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Nombre');
        return true;
    }

    function validarAno() {
        var Ano = $('#Ano').val().trim();
        if (!Ano || Ano.length < 3) {
            muestraError('#Ano', 'El año como minimo debe de tener 4 digitos');
            return false;
        }
        limpiar('#Ano');
        return true;
    }

    function validarNumero() {
        var Numero = $('#Numero').val().trim();

        if (Numero !== "1" && Numero !== "2" && Numero !== "3") {
            muestraError('#Numero', 'El número de cuatrimestre debe ser 1, 2 o 3');
            return false;
        }

        limpiar('#Numero');
        return true;
    }

    function validarFechaInicio() {
        var FechaInicio = $('#FechaInicio').val().trim();

        if (!FechaInicio) {
            muestraError('#FechaInicio', 'La fecha de inicio es obligatoria');
            return false;
        }

        var fechaIniciodC = new Date(FechaInicio);
      
        // Si ya existe la fecha final, verificamos que no sea menor
        var FechaFin = $('#FechaFin').val().trim();
        if (FechaFin) {
            var fechaFindC = new Date(FechaFin);
            if (fechaIniciodC > fechaFindC) {
                muestraError('#FechaInicio', 'La fecha de inicio no puede ser posterior a la fecha final');
                return false;
            }
        }

        limpiar('#FechaInicio');
        return true;
    }

    function validarFechaFinal() {
        var FechaFin = $('#FechaFin').val().trim();

        if (!FechaFin) {
            muestraError('#FechaFin', 'La fecha final es obligatoria');
            return false;
        }

        var fechaFindC = new Date(FechaFin);

        // Verificamos que la fecha final no sea anterior a la fecha de inicio
        var FechaInicio = $('#FechaInicio').val().trim();
        if (FechaInicio) {
            var fechaIniciodC = new Date(FechaInicio);
            if (fechaFindC < fechaIniciodC) {
                muestraError('#FechaFin', 'La fecha final no puede ser anterior a la fecha de inicio');
                return false;
            }
        }

        limpiar('#FechaFin');
        return true;
    }


    // Eventos de validación en tiempo real
    $('#Nombre').blur(validarNombreCuatri).keyup(validarNombreCuatri);
    $('#Ano').blur(validarAno).keyup(validarAno);
    $('#Numero').blur(validarNumero).keyup(validarNumero);
    $('#FechaInicio').blur(validarFechaInicio).keyup(validarFechaInicio);
    $('#FechaFin').blur(validarFechaFinal).keyup(validarFechaFinal);

    // Validación global antes del envío
    window.ValidarCuatriCompleto = function () {
        return validarNombreCuatri() && validarAno() && validarNumero() && validarFechaInicio() &&
            validarFechaFinal();
    }

    // Envío por JWT
    $('#FormularioCuatrimestre').submit(function (e) {
        e.preventDefault();

        if (!window.ValidarCuatriCompleto()) {
            return;
        }

        var datos = {
            Nombre: $('#Nombre').val(),
            Ano: $('#Ano').val(),
            Numero: $('#Numero').val(),
            FechaInicio: $('#FechaInicio').val(),
            FechaFin: $('#FechaFin').val(),
            Activo: $('#Activo').val() === 'true'
        };

        ajaxConToken({
            url: API_URL + '/CuatrimestresApi',
            type: 'POST',
            data: JSON.stringify(datos),
            success: function (response) {
               
               $('#FormularioCuatrimestre')[0].reset();
               mostrarMensaje(response.mensaje, true);
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al registrar el docente: ');
                if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                    mensaje = xhr.responseJSON.mensaje;
                }
                mostrarMensaje(mensaje, false);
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
            .appendTo('.card')
            .fadeIn(300)
            .delay(2500)
            .fadeOut(600, function () { $(this).remove(); });
    }
});