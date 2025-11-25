$(document).ready(function () {
    var typingTimer;
    var doneTypingInterval = 500; 

    // Buscar mientras el usuario escribe
    $('#txtBuscar').on('keyup', function () {
        clearTimeout(typingTimer);
        var termino = $(this).val().trim();

        if (termino.length >= 3) {
            typingTimer = setTimeout(function () {
                buscarEstudiantes(termino);
            }, doneTypingInterval);
        } else if (termino.length === 0) {
            $('#resultadosBusqueda').html('');
        } else {
            $('#resultadosBusqueda').html('<div class="alert alert-info">Ingrese al menos 3 caracteres para buscar</div>');
        }
    });

    // Limpiar al presionar una tecla
    $('#txtBuscar').on('keydown', function () {
        clearTimeout(typingTimer);
    });

    function buscarEstudiantes(termino) {
        ajaxConToken({
            url: API_URL + '/EvaluacionesApi/Buscar',
            type: 'GET',
            data: { termino: termino },
            beforeSend: function () {
                $('#resultadosBusqueda').html(
                    '<div class="text-center p-3">' +
                    '<i class="fa fa-spinner fa-spin fa-2x"></i>' +
                    '<p class="mt-2">Buscando...</p>' +
                    '</div>'
                );
            },
            success: function (data) {
                if (data.error) {
                    $('#resultadosBusqueda').html(
                        '<div class="alert alert-danger">Error: ' + data.error + '</div>'
                    );
                } else if (data.length === 0) {
                    $('#resultadosBusqueda').html(
                        '<div class="alert alert-warning">' +
                        '<i class="fa fa-exclamation-triangle"></i> ' +
                        'No se encontraron estudiantes con ese criterio' +
                        '</div>'
                    );
                } else {
                    mostrarResultados(data);
                }
            },
            error: function (xhr, status, error) {
                $('#resultadosBusqueda').html(
                    '<div class="alert alert-danger">Error al realizar la búsqueda: ' + error + '</div>'
                );
            }
        });
    }

    function mostrarResultados(estudiantes) {
        var html = '<div class="table-responsive">';
        html += '<table class="table table-hover table-bordered">';
        html += '<thead class="thead-light">';
        html += '<tr>';
        html += '<th>Identificación</th>';
        html += '<th>Nombre Completo</th>';
        html += '<th>Email</th>';
        html += '<th class="text-center">Acción</th>';
        html += '</tr>';
        html += '</thead>';
        html += '<tbody>';

        $.each(estudiantes, function (i, est) {
            html += '<tr>';
            html += '<td>' + est.identificacion + '</td>';
            html += '<td>' + est.nombre + ' ' + est.apellidos + '</td>';
            html += '<td>' + est.email + '</td>';
            html += '<td class="text-center">';
            /* html += '<a href="/Evaluaciones/Create?idEstudiante=' + est.IdEstudiante + '" ';*/
            html += '<a href="/Estudiantes/Details/' + est.idEstudiante + '" ';
            html += 'class="btn btn-success btn-sm">';
            html += '<i class="fa fa-edit"></i> Evaluar';
            html += '</a>';
            html += '</td>';
            html += '</tr>';
        });

        html += '</tbody>';
        html += '</table>';
        html += '</div>';
        html += '<p class="text-muted"><small>Se encontraron ' + estudiantes.length + ' estudiante(s)</small></p>';

        $('#resultadosBusqueda').html(html);
    }
});
