// Cargar docentes al iniciar
$(document).ready(function () {
    cargarDocentes();
});

// Cargar lista de docentes
function cargarDocentes() {

    // Mostrar spinner
    $('#spinner').show();
    $('#sinDatos').addClass('d-none');

    ajaxConToken({
        url: API_URL + '/DocentesApi/',
        type: 'GET',
        success: function (docentes) {

            $('#spinner').hide();

            // Si no hay datos
            if (!docentes || docentes.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            var tbody = $('#tablaDocentes tbody');
            tbody.empty();

            // Llenar tabla
            $.each(docentes, function (index, item) {
                var fila = `
                    <tr>
                        <td>${item.usuario}</td>
                        <td>${item.nombre}</td>
                        <td>${item.apellidos}</td>
                        <td>${item.email}</td>
                        <td>${item.activo ? "Sí" : "No"}</td>
                        <td>
                            <a href="/Docentes/Details/${item.idDocente}" 
                               class="btn btn-sm btn-info">
                               <i class="bi bi-eye"></i> Ver
                            </a>

                            <a href="/Docentes/Edit/${item.idDocente}" 
                               class="btn btn-sm btn-warning ms-1">
                               <i class="bi bi-pencil"></i> Editar
                            </a>

                            <a href="/Docentes/Delete/${item.idDocente}" 
                               class="btn btn-sm btn-danger ms-1">
                               <i class="bi bi-trash"></i> Eliminar
                            </a>
                        </td>
                    </tr>
                `;
                tbody.append(fila);
            });
        },
        error: function (xhr, status, error) {
            $('#spinner').hide();
            alert('Error al cargar docentes: ' + error);
        }
    });
}
