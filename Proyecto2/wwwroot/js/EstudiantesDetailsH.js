// CARGAR DETALLES AL INICIAR
$(document).ready(function () {
    cargarDetallesCompletos(idEstudiante);
});

// FUNCIÓN: Cargar detalles completos del estudiante
function cargarDetallesCompletos(idEstudiante) {
    $('#spinner').show();
    $('#contenido').addClass('d-none');

    // Cargar información del estudiante (incluye cursos)
    ajaxConToken({
        url: API_URL + '/EstudiantesApi/' + idEstudiante,
        type: 'GET',
        success: function (data) {
            llenarInfoBasica(data);
            cargarHistorialAcademico(data.cursosMatriculados);
        },
        error: function (xhr, status, error) {
            $('#spinner').hide();
            alert('Error al cargar información del estudiante: ' + error);
            window.location.href = '/Estudiantes/Index';
        }
    });
}

// FUNCIÓN: Llenar información básica del estudiante
function llenarInfoBasica(data) {
    $('#identificacion').text(data.identificacion);
    $('#nombreCompleto').text(data.nombre + ' ' + data.apellidos);
    $('#fechaNacimiento').text(formatearFecha(data.fechaNacimiento));
    $('#email').text(data.email);
    $('#provincia').text(data.provincia);
    $('#canton').text(data.canton);
    $('#distrito').text(data.distrito);

    var estadoBadge = data.activo
        ? '<span class="badge bg-success">Activo</span>'
        : '<span class="badge bg-secondary">Inactivo</span>';
    $('#estado').html(estadoBadge);
}

// FUNCIÓN: Cargar historial académico (AHORA RECIBE LOS CURSOS DIRECTAMENTE)
function cargarHistorialAcademico(cursosMatriculados) {
    $('#spinner').hide();
    $('#contenido').removeClass('d-none');

    console.log("CURSOS para historial:", cursosMatriculados);
    console.log("Número de cursos:", cursosMatriculados ? cursosMatriculados.length : 0);

    if (!cursosMatriculados || cursosMatriculados.length === 0) {
        $('#sinHistorial').removeClass('d-none');
        $('#totalCursos').text('0');
        $('#cursosAprobados').text('0');
        $('#cursosReprobados').text('0');
        $('#promedioGeneral').text('0.00');

        // Mostrar mensaje específico de NO CURSOS
        $('#historialPorCuatrimestre').html(`
            <div class="alert alert-info text-center">
                <i class="fas fa-info-circle fa-2x mb-2"></i>
                <h5>No hay cursos matriculados</h5>
                <p>El estudiante no tiene cursos matriculados en el sistema.</p>
                <a href="/Matriculas/Create?idEstudiante=${idEstudiante}" class="btn btn-primary mt-2">
                    <i class="fas fa-plus"></i> Matricular en cursos
                </a>
            </div>
        `);
        return;
    }

    calcularEstadisticas(cursosMatriculados);
    mostrarHistorialPorCuatrimestre(cursosMatriculados);
}

// FUNCIÓN: Calcular estadísticas
function calcularEstadisticas(cursos) {
    var total = cursos.length;
    var aprobados = 0;
    var sumaNotas = 0;
    var cursosConEvaluacion = 0;

    $.each(cursos, function (i, curso) {
        // Solo contar cursos que tienen evaluación
        if (curso.idEvaluacion) {
            cursosConEvaluacion++;
            if (curso.estado === 'Aprobado') {
                aprobados++;
            }
            sumaNotas += parseFloat(curso.nota || 0);
        }
    });

    var reprobados = cursosConEvaluacion - aprobados;
    var promedio = cursosConEvaluacion > 0 ? (sumaNotas / cursosConEvaluacion).toFixed(2) : '0.00';

    $('#totalCursos').text(total);
    $('#cursosAprobados').text(aprobados);
    $('#cursosReprobados').text(reprobados);
    $('#promedioGeneral').text(promedio);

    console.log(`Estadísticas: Total=${total}, Con evaluación=${cursosConEvaluacion}, Aprobados=${aprobados}, Promedio=${promedio}`);
}

// FUNCIÓN: Mostrar historial agrupado por cuatrimestre
function mostrarHistorialPorCuatrimestre(cursos) {
    var container = $('#historialPorCuatrimestre');
    container.empty();

    console.log("Mostrando historial para", cursos.length, "cursos");

    // Agrupar por cuatrimestre
    var porCuatrimestre = {};
    $.each(cursos, function (i, curso) {
        console.log(`Curso ${i}:`, curso);
        console.log("Tiene evaluación?:", !!curso.idEvaluacion);
        console.log("idEvaluacion:", curso.idEvaluacion);
        console.log("idMatricula:", curso.idMatricula);

        var cuatri = curso.nombreCuatrimestre || 'Sin Cuatrimestre';
        if (!porCuatrimestre[cuatri]) {
            porCuatrimestre[cuatri] = [];
        }
        porCuatrimestre[cuatri].push(curso);
    });

    console.log("Agrupado por cuatrimestre:", porCuatrimestre);

    // Generar tablas por cuatrimestre
    $.each(porCuatrimestre, function (cuatrimestre, listaCursos) {
        var tablaHtml = `
            <h6 class="mt-3 mb-2">${cuatrimestre}</h6>
            <div class="table-responsive">
                <table class="table table-striped table-hover">
                    <thead class="table-dark">
                        <tr>
                            <th>Curso</th>
                            <th>Código</th>
                            <th class="text-center">Nota</th>
                            <th class="text-center">Estado</th>
                            <th>Participación</th>
                            <th>Fecha Evaluación</th>
                            <th class="text-center">Acciones</th>
                        </tr>
                    </thead>
                    <tbody>
        `;

        $.each(listaCursos, function (i, curso) {
            // Determinar si tiene evaluación
            var tieneEvaluacion = curso.idEvaluacion !== null && curso.idEvaluacion !== undefined;

            console.log(`Curso: ${curso.nombreCurso}, Tiene evaluación: ${tieneEvaluacion}, idEvaluacion: ${curso.idEvaluacion}`);

            var estadoBadge = '';
            var nota = '';
            var notaColor = '';
            var fechaEval = 'N/A';
            var tipoParticipacion = 'N/A';

            if (tieneEvaluacion) {
                // Tiene evaluación
                estadoBadge = curso.estado === 'Aprobado'
                    ? '<span class="badge bg-success">Aprobado</span>'
                    : '<span class="badge bg-danger">Reprobado</span>';

                nota = parseFloat(curso.nota || 0).toFixed(1);
                notaColor = curso.nota >= 7 ? 'text-success' : 'text-danger';
                fechaEval = curso.fechaEvaluacion ? formatearFecha(curso.fechaEvaluacion) : 'N/A';
                tipoParticipacion = curso.tipoParticipacion || 'N/A';
            } else {
                // No tiene evaluación
                estadoBadge = '<span class="badge bg-secondary">Sin evaluar</span>';
                nota = '-';
                notaColor = 'text-muted';
                tipoParticipacion = 'Sin evaluación';
            }

            // Generar botones de acción
            var accionHtml = '';
            if (tieneEvaluacion) {
                // Ya tiene evaluación - Botón editar
                accionHtml = `
                    <a href="/Evaluaciones/Edit/${curso.idEvaluacion}" class="btn btn-warning btn-sm">
                        <i class="fas fa-edit"></i> Editar
                    </a>
                `;
            } else {
                // No tiene evaluación - Botón evaluar
                accionHtml = `
                    <a href="/Evaluaciones/Create?idEstudiante=${idEstudiante}&idMatricula=${curso.idMatricula}" 
                       class="btn btn-success btn-sm">
                        <i class="fas fa-clipboard-check"></i> Evaluar
                    </a>
                `;
            }

            tablaHtml += `
                <tr>
                    <td>${curso.nombreCurso}</td>
                    <td>${curso.codigoCurso || 'N/A'}</td>
                    <td class="text-center ${notaColor} fw-bold">${nota}</td>
                    <td class="text-center">${estadoBadge}</td>
                    <td>${tipoParticipacion}</td>
                    <td>${fechaEval}</td>
                    <td class="text-center">${accionHtml}</td>
                </tr>
            `;
        });

        tablaHtml += `
                    </tbody>
                </table>
            </div>
        `;

        container.append(tablaHtml);
    });
}

// FUNCIÓN: Formatear fecha
function formatearFecha(fecha) {
    if (!fecha) return '';
    var d = new Date(fecha);
    var dia = ('0' + d.getDate()).slice(-2);
    var mes = ('0' + (d.getMonth() + 1)).slice(-2);
    var anio = d.getFullYear();
    return dia + '/' + mes + '/' + anio;
}