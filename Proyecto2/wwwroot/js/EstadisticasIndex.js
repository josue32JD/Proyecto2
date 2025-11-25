
// CARGAR COMBOS AL INICIAR
$(document).ready(function () {
    cargarCombos();
});


// Cargar combos de cuatrimestres y cursos

function cargarCombos() {
    ajaxConToken({
        url: API_URL + '/EstadisticasApi/ObtenerCombos',
        type: 'GET',
        success: function (data) {
            // Llenar combo de cuatrimestres
            var cmbCuatrimestre = $('#cmbCuatrimestre');
            cmbCuatrimestre.empty().append('<option value="">-- Seleccione --</option>');
            $.each(data.cuatrimestres, function (index, item) {
                cmbCuatrimestre.append(`<option value="${item.value}">${item.text}</option>`);
            });

            // Llenar combo de cursos
            var cmbCurso = $('#cmbCurso');
            cmbCurso.empty().append('<option value="">-- Seleccione --</option>');
            $.each(data.cursos, function (index, item) {
                cmbCurso.append(`<option value="${item.value}">${item.text}</option>`);
            });
        },
        error: function () {
            alert('Error al cargar los combos');
        }
    });
}


// VALIDACIONES
function muestraError(input, mensaje) {
    $(input).addClass('is-invalid');
    if ($(input).next('.error-msg').length === 0) {
        $(input).after('<span class="error-msg text-danger small d-block">' + mensaje + '</span>');
    } else {
        $(input).next('.error-msg').text(mensaje);
    }
}

function limpiar(input) {
    $(input).removeClass('is-invalid');
    $(input).next('.error-msg').remove();
}

function validarCuatrimestre() {
    var cuatrimestre = $('#cmbCuatrimestre').val();
    if (!cuatrimestre) {
        muestraError('#cmbCuatrimestre', 'Debe seleccionar un cuatrimestre');
        return false;
    }
    limpiar('#cmbCuatrimestre');
    return true;
}

function validarCurso() {
    var curso = $('#cmbCurso').val();
    if (!curso) {
        muestraError('#cmbCurso', 'Debe seleccionar un curso');
        return false;
    }
    limpiar('#cmbCurso');
    return true;
}

// Eventos en tiempo real
$('#cmbCuatrimestre').blur(validarCuatrimestre).change(validarCuatrimestre);
$('#cmbCurso').blur(validarCurso).change(validarCurso);

// EVENTO: Botón consultar
$('#btnConsultar').click(function () {
    consultar();
});

// Consultar estadísticas
function consultar() {
    // Validar
    if (!validarCuatrimestre() || !validarCurso()) {
        return;
    }

    var datos = {
        IdCuatrimestre: parseInt($('#cmbCuatrimestre').val()),
        IdCurso: parseInt($('#cmbCurso').val())
    };

    // Mostrar spinner
    $('#spinner').removeClass('d-none');
    $('#resultados').addClass('d-none');
    $('#sinDatos').addClass('d-none');

    // Llamar a la API
    ajaxConToken({
        url: API_URL + '/EstadisticasApi/Consultar',
        type: 'POST',
        data: JSON.stringify(datos),
        success: function (estadisticas) {
            // Ocultar spinner
            $('#spinner').addClass('d-none');

            // Mostrar resultados
            mostrarResultados(estadisticas);
        },
        error: function (xhr) {
            $('#spinner').addClass('d-none');

            var mensaje = 'Error al obtener estadísticas';
            if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }

            alert(mensaje);
        }
    });
}

// Mostrar resultados
function mostrarResultados(data) {
    // Llenar datos básicos
    $('#totalEstudiantes').text(data.totalEstudiantes || 0);
    $('#evaluados').text(data.evaluados || 0);
    $('#porcParticipacion').text((data.porcentajeParticipacion || 0).toFixed(1));
    $('#aprobados').text(data.aprobados || 0);
    $('#porcAprobados').text((data.porcentajeAprobacion || 0).toFixed(1));
    $('#reprobados').text(data.reprobados || 0);

    // Calcular porcentaje de reprobados
    var porcReprobados = 100 - (data.porcentajeAprobacion || 0);
    $('#porcReprobados').text(porcReprobados.toFixed(1));

    // Promedio
    $('#promedio').text((data.promedioGeneral || 0).toFixed(2));

    // Participación
    $('#partAlta').text(data.participacionAlta || 0);
    $('#partMedia').text(data.participacionMedia || 0);
    $('#partBaja').text(data.participacionBaja || 0);

    // Mostrar resultados
    $('#resultados').removeClass('d-none');
}