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

    function validarUsuario() {
        var nombre = $('#filtroUsuario').val().trim();
        if (!nombre || nombre.length < 2) {
            muestraError('#filtroUsuario', 'Debe ingresar un nombre de usuario (mínimo 2 caracteres)');
            return false;
        }
        limpiar('#filtroUsuario');
        return true;
    }

    function validarFiltroModulo() {
        if (!$('#filtroModulo').val()) {
            muestraError('#filtroModulo', 'Debe seleccionar un módulo');
            return false;
        }
        limpiar('#filtroModulo');
        return true;
    }

    $('#filtroUsuario').blur(validarUsuario).keyup(validarUsuario);
    $('#filtroModulo').blur(validarFiltroModulo).change(validarFiltroModulo);

    window.ValidarBitacora = function () {
        return validarUsuario() && validarFiltroModulo();
    }
});

// Botón filtrar
$('#btnFiltrar').click(function () {
    if (!window.ValidarBitacora()) {
        return;
    }
    cargarRegistros();
});


// Cargar registros con filtros
function cargarRegistros() {
    // Obtener valores de filtros
    var usuario = $('#filtroUsuario').val().trim();
    var modulo = $('#filtroModulo').val();
    var fechaInicio = $('#filtroFechaInicio').val();
    var fechaFin = $('#filtroFechaFin').val();

    // Construir URL con parámetros
    const inicio = fechaInicio ? `${fechaInicio}T00:00:00` : null;
    const fin = fechaFin ? `${fechaFin}T23:59:59` : null;

    var url = API_URL + '/BitacoraApi/obtener';
    var params = [];

    // Agregar parámetros obligatorios (usuario y modulo ya están validados)
    params.push('usuario=' + encodeURIComponent(usuario));
    params.push('modulo=' + encodeURIComponent(modulo));

    if (inicio) {
        params.push('fechaInicio=' + encodeURIComponent(inicio));
    }
    if (fin) {
        params.push('fechaFin=' + encodeURIComponent(fin));
    }

    if (params.length > 0) {
        url += '?' + params.join('&');
    }

    // Mostrar spinner
    $('#spinner').removeClass('d-none');
    $('#sinDatos').addClass('d-none');

    ajaxConToken(
        url,
        'GET',
        null,
        function (response) {
            $('#spinner').addClass('d-none');

            var registros = response.data || response;

            if (!registros || registros.length === 0) {
                $('#sinDatos').removeClass('d-none');
                $('#tablaBitacora tbody').empty();
                mostrarMensaje('No se encontraron registros', false);
                return;
            }

            var tbody = $('#tablaBitacora tbody');
            tbody.empty();

            $.each(registros, function (index, item) {
                var fila = `
                    <tr>
                        <td>${formatearFechaHora(item.fechaHora)}</td>
                        <td>${item.usuario}</td>
                        <td><span class="badge bg-secondary">${item.modulo}</span></td>
                        <td>${item.accion}</td>
                        <td><small class="text-muted">${item.direccionIP || 'N/A'}</small></td>
                    </tr>
                `;
                tbody.append(fila);
            });

            mostrarMensaje(`Se encontraron ${registros.length} registro(s)`, true);
        },
        function (xhr) {
            $('#spinner').addClass('d-none');

            let mensaje = 'Error al cargar registros de bitácora';
            if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                mensaje = xhr.responseJSON.mensaje;
            }
            mostrarMensaje(mensaje, false);
        }
    );
}

function ajaxConToken(url, method, data, successCallback, errorCallback) {
    var token = localStorage.getItem('token');

    $.ajax({
        url: url,
        type: method,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + token
        },
        success: function (response) {
            if (successCallback) successCallback(response);
        },
        error: function (xhr, status, error) {
            if (errorCallback) errorCallback(xhr);
        }
    });
}

function mostrarMensaje(texto, exito) {
    var tipo = exito ? 'alert-success' : 'alert-danger';
    $('.alert').remove();
    $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
        .text(texto)
        .hide()
        .appendTo('.card-body')
        .fadeIn(300)
        .delay(2500)
        .fadeOut(600, function () { $(this).remove(); });
}

function formatearFechaHora(fecha) {
    if (!fecha) return '';
    var d = new Date(fecha);
    var dia = ('0' + d.getDate()).slice(-2);
    var mes = ('0' + (d.getMonth() + 1)).slice(-2);
    var anio = d.getFullYear();
    var hora = ('0' + d.getHours()).slice(-2);
    var minutos = ('0' + d.getMinutes()).slice(-2);
    return `${dia}/${mes}/${anio} ${hora}:${minutos}`;
}