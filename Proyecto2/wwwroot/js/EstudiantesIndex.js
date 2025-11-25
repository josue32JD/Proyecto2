
// Cargar estudiantes al iniciar
$(document).ready(function () {
    cargarEstudiantes();
});

// Cargar lista de estudiantes
function cargarEstudiantes() {

    // Mostrar spinner
    $('#spinner').show();
    $('#sinDatos').addClass('d-none');

    // Llamar a la API con token
    ajaxConToken({
        url: API_URL + '/EstudiantesApi/Index',
        type: 'GET',
        success: function (estudiantes) {
            // Ocultar spinner
            $('#spinner').hide();

            // Verificar si hay datos
            if (estudiantes.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            // Llenar la tabla
            var tbody = $('#tablaEstudiantes tbody');
            tbody.empty();

            $.each(estudiantes, function (index, item) {
                var fila = `
                    <tr>
                        <td>${item.identificacion}</td>
                        <td>${item.nombre}</td>
                        <td>${item.apellidos}</td>
                        <td>${item.email}</td>
                        <td>
                            <a href="/Estudiantes/Details/${item.idEstudiante}" 
                               class="btn btn-sm btn-info">
                                <i class="bi bi-eye"></i> Ver Detalles
                            </a>
                        </td>
                    </tr>
                `;
                tbody.append(fila);
            });
        },
        error: function (xhr, status, error) {
            $('#spinner').hide();
            alert('Error al cargar estudiantes: ' + error);
        }
    });
}