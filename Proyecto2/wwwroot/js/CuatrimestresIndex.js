$(document).ready(function () {
    cargarCuatrimestres();
});

// Cargar lista de docentes
function cargarCuatrimestres() {

    // Mostrar spinner
    $('#spinner').show();
    $('#sinDatos').addClass('d-none');

    ajaxConToken({
        url: API_URL + '/CuatrimestresApi/',
        type: 'GET',
        success: function (cuatrimestres) {

            $('#spinner').hide();

            // Si no hay datos
            if (!cuatrimestres || cuatrimestres.length === 0) {
                $('#sinDatos').removeClass('d-none');
                return;
            }

            var tbody = $('#tablaCuatrimestres tbody');
            tbody.empty();

            // Llenar tabla
            $.each(cuatrimestres, function (index, item) {
                var fila = `
                    <tr>
                        <td>${item.nombre}</td>
                        <td>${item.ano}</td>
                        <td>
                            <a href="/Cuatrimestres/Details/${item.idCuatrimestre}" 
                               class="btn btn-sm btn-info">
                               <i class="bi bi-eye"></i> Ver
                            </a>

                            <a href="/Cuatrimestres/Edit/${item.IdCuatrimestre}" 
                               class="btn btn-sm btn-warning ms-1">
                               <i class="bi bi-pencil"></i> Editar
                            </a>

                            <a href="/Cuatrimestres/Delete/${item.IdCuatrimestre}" 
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
