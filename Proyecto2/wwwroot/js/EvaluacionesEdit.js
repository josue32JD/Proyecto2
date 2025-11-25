
$(document).ready(function () {
    cargarEvaluacion(idEvaluacion); 
});

function cargarEvaluacion(id) {
    $('#spinner').show();
    $('#contenido').addClass('d-none');
    console.log('idEvaluacion', idEvaluacion);

    // Llamar a la API
    ajaxConToken({
        url: API_URL + '/EvaluacionesApi/Edit/' + id,
        type: 'GET',
        success: function (data) {
            // Ocultar spinner
            $('#spinner').hide();
            $('#contenido').removeClass('d-none');

            // Llenar información del estudiante
            $('#nombreEstudiante').text(data.estudiante.nombre + ' ' + data.estudiante.apellidos);
            $('#idEstudianteTexto').text(data.estudiante.idEstudiante);

            // Llenar datos ocultos
            $('#IdEvaluacion').val(data.evaluacion.idEvaluacion);
            $('#IdEstudiante').val(data.evaluacion.idEstudiante);

            // Llenar combo de cursos
            var selectCurso = $('#IdMatricula');
            selectCurso.empty().append('<option value="">-- Seleccione un curso --</option>');
            $.each(data.cursos, function (index, curso) {
                var selected = curso.idMatricula === data.evaluacion.idMatricula ? 'selected' : '';
                selectCurso.append(`<option value="${curso.idMatricula}" ${selected}>
                    ${curso.nombreCuatrimestre} - (${curso.nombreCurso})
                </option>`);
            });

            // Llenar datos de la evaluación
            $('#Nota').val(data.evaluacion.nota);
            $('#TipoParticipacion').val(data.evaluacion.tipoParticipacion);
            $('#Estado').val(data.evaluacion.estado);
            $('#Observaciones').val(data.evaluacion.observaciones);

            // Aplicar color al estado
            actualizarEstado();
        },
        error: function (xhr) {
            $('#spinner').hide();
            alert('Error al cargar la evaluación');
           
        }
    });
}

//Validaciones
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

function normalizarNumero(valor) {
    if (!valor) return 0;
    return parseFloat(String(valor).replace(',', '.'));
}

function validarNota() {
    var valor = $('#Nota').val();
    var nota = normalizarNumero(valor);

    if (isNaN(nota) || valor.trim() === '') {
        muestraError('#Nota', 'Debe ingresar una nota válida');
        return false;
    }
    if (nota < 0 || nota > 10) {
        muestraError('#Nota', 'La nota debe estar entre 0 y 10');
        return false;
    }

    limpiar('#Nota');
    return true;
}

function validarObservaciones() {
    var obs = $('#Observaciones').val().trim();
    if (!obs || obs.length < 3) {
        muestraError('#Observaciones', 'Las observaciones son obligatorias');
        return false;
    }
    limpiar('#Observaciones');
    return true;
}

function validarTipoParticipacion() {
    if (!$('#TipoParticipacion').val()) {
        muestraError('#TipoParticipacion', 'Debe seleccionar un tipo de participación');
        return false;
    }
    limpiar('#TipoParticipacion');
    return true;
}

function validarCurso() {
    var curso = $('#IdMatricula').val();
    if (!curso) {
        muestraError('#IdMatricula', 'Debe seleccionar un curso');
        return false;
    }
    limpiar('#IdMatricula');
    return true;
}

// Eventos en tiempo real
$('#Nota').blur(validarNota).keyup(validarNota);
$('#Observaciones').blur(validarObservaciones).keyup(validarObservaciones);
$('#TipoParticipacion').blur(validarTipoParticipacion).change(validarTipoParticipacion);
$('#IdMatricula').blur(validarCurso).change(validarCurso);

// ACTUALIZAR ESTADO AUTOMÁTICAMENTE
$('#Nota').on('input', function () {
    actualizarEstado();
});

function actualizarEstado() {
    var nota = normalizarNumero($('#Nota').val());
    var $estado = $('#Estado');

    if (!isNaN(nota) && nota >= 0 && nota <= 10) {
        if (nota >= 7) {
            $estado.val('Aprobado').removeClass('text-danger').addClass('text-success');
        } else {
            $estado.val('Reprobado').removeClass('text-success').addClass('text-danger');
        }
    } else {
        $estado.val('');
    }
}

// ENVÍO DEL FORMULARIO
$('#FormularioEvaluacion').submit(function (e) {
    e.preventDefault();

    // Validar
    if (!validarNota() || !validarObservaciones() || !validarTipoParticipacion() || !validarCurso()) {
        return;
    }

    // Preparar datos
    var datos = {
        IdEvaluacion: parseInt($('#IdEvaluacion').val()),
        IdEstudiante: parseInt($('#IdEstudiante').val()),
        IdMatricula: parseInt($('#IdMatricula').val()),
        Nota: parseFloat($('#Nota').val().replace(',', '.')),
        TipoParticipacion: $('#TipoParticipacion').val(),
        Observaciones: $('#Observaciones').val().trim(),
        Estado: $('#Estado').val()
    };

    // Deshabilitar botón
    var $btn = $('button[type="submit"]');
    $btn.prop('disabled', true);
    $('#btnTexto').addClass('d-none');
    $('#btnSpinner').removeClass('d-none');

    // Enviar a la API (PUT)
    ajaxConToken({
        url: API_URL + '/EvaluacionesApi/Edit/' + datos.IdEvaluacion,
        type: 'PUT',
        data: JSON.stringify(datos),
        success: function (response) {
            mostrarMensaje(response.mensaje, true);

            // Actualizar el estado en el campo
            $('#Estado').val(response.evaluacion.estado);
            actualizarEstado();

            // Rehabilitar botón
            $btn.prop('disabled', false);
            $('#btnTexto').removeClass('d-none');
            $('#btnSpinner').addClass('d-none');

          
        },
        error: function (xhr) {
            var mensaje = 'Error al actualizar la evaluación';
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