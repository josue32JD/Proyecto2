$(document).ready(function () {

    // Cargar estudiante + cursos desde API
    let idEstudiante = $("#IdEstudiante").val();
    if (idEstudiante > 0) {
        CargarDatosEstudiante(idEstudiante);
    }

    $('#Nota').on('input blur keyup', validarNota);
    $('#Observaciones').on('blur keyup', validarObservaciones);
    $('#TipoParticipacion').on('blur keyup', validarTipoParticipacion);
    $('#IdMatricula').on('blur keyup', validarCurso);

    // Enviar formulario
    $('#FormularioEvaluacion').submit(GuardarEvaluacion);
});


// Cargar datos desde la API
function CargarDatosEstudiante(idEstudiante) {

    ajaxConToken({
        url: API_URL + "/EvaluacionesApi/Create/" + idEstudiante,
        type: "GET",
        success: function (data) {

            // Llenar campos del estudiante
            $("#IdEstudiante").val(data.estudiante.idEstudiante);

            // Llenar cursos matriculados
            $("#IdMatricula").empty().append('<option value="">Seleccione</option>');
            $.each(data.cursos, function (i, item) {
                $("#IdMatricula").append(
                    `<option value="${item.idMatricula}">
                        ${item.nombreCuatrimestre} - ${item.nombreCurso}
                    </option>`
                );
            });
        },
        error: function () {
            mostrarMensaje("Error cargando datos del estudiante", "danger");
        }
    });
}

//  Validaciones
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

    // Calcular estado
    var estado = nota >= 7 ? "Aprobado" : "Reprobado";
    $('#Estado')
        .val(estado)
        .toggleClass("text-success", nota >= 7)
        .toggleClass("text-danger", nota < 7);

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
    if (!$('#IdMatricula').val()) {
        muestraError('#IdMatricula', 'Debe seleccionar un curso');
        return false;
    }
    limpiar('#IdMatricula');
    return true;
}

function ValidarEvaluacionCompleta() {
    return validarNota() &&
        validarObservaciones() &&
        validarTipoParticipacion() &&
        validarCurso();
}


// Guardar Evaluación vía API (POST)
function GuardarEvaluacion(e) {
    e.preventDefault();

    if (!ValidarEvaluacionCompleta()) return;

    var datos = {
        IdEstudiante: $('#IdEstudiante').val(),
        IdMatricula: $('#IdMatricula').val(),
        Nota: parseFloat($('#Nota').val().replace(',', '.')),
        TipoParticipacion: $('#TipoParticipacion').val(),
        Observaciones: $('#Observaciones').val(),
        Estado: $('#Estado').val()
    };

    var $btn = $('#btnGuardar');

    $btn.prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> Guardando...');

    ajaxConToken({
        url: API_URL + "/EvaluacionesApi/Crear",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(datos),
        success: function (response) {

            mostrarMensaje(response.mensaje, 'success');

            // Mostrar resumen final
            var resumen = `
                <div class="alert alert-success mt-3">
                    <h5><i class="fa fa-check-circle"></i> Evaluación Registrada</h5>
                    <p><strong>Nota:</strong> ${response.evaluacion.nota}</p>
                    <p><strong>Estado:</strong> ${response.evaluacion.estado}</p>
                    <p><strong>Participación:</strong> ${response.evaluacion.tipoParticipacion}</p>
                    <hr>
                    <a href="/Evaluaciones/Index" class="btn btn-primary">Evaluar otro estudiante</a>
                    <a href="/Evaluaciones/Edit/${response.idEvaluacion}" class="btn btn-warning">Modificar evaluación</a>
                </div>`;

            $('#mensaje').html(resumen);
            $('#FormularioEvaluacion').hide();
        },
        error: function (xhr) {
            mostrarMensaje(xhr.responseJSON?.mensaje || "Error al guardar la evaluación", "danger");
            $btn.prop('disabled', false).html('<i class="fa fa-save"></i> Guardar Evaluación');
        }
    });
}

// Mensajes visuales
function mostrarMensaje(texto, tipo) {
    var clase = tipo === "success" ? "alert-success" : "alert-danger";

    $('.alert').remove();
    $('<div class="alert ' + clase + ' text-center mt-3" role="alert"></div>')
        .text(texto)
        .hide()
        .appendTo('.card')
        .fadeIn(300)
        .delay(2500)
        .fadeOut(600, function () { $(this).remove(); });
}
