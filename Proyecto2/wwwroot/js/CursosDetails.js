// CursosDetails.js
$(document).ready(function () {
    cargarDetallesCurso(idCurso);
});

function cargarDetallesCurso(idCurso) {
    ajaxConToken({
        url: API_URL + '/CursosApi/Completo/' + idCurso,
        type: 'GET',
        success: function (data) {
            var contenido = `
                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Nombre del Curso:</label>
                            <p class="form-control-plaintext">${data.curso.nombre}</p>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Código:</label>
                            <p class="form-control-plaintext">${data.curso.codigo}</p>
                        </div>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-12">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Descripción:</label>
                            <p class="form-control-plaintext">${data.curso.descripcion}</p>
                        </div>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Créditos:</label>
                            <p class="form-control-plaintext">${data.curso.creditos}</p>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Estado:</label>
                            <p class="form-control-plaintext">
                                <span class="badge ${data.curso.activo ? 'bg-success' : 'bg-secondary'}">
                                    ${data.curso.activo ? 'Activo' : 'Inactivo'}
                                </span>
                            </p>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label fw-bold">ID del Curso:</label>
                            <p class="form-control-plaintext">${data.curso.idCurso}</p>
                        </div>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-12">
                        <div class="mb-3">
                            <label class="form-label fw-bold">Cuatrimestres Asociados:</label>
                            <div class="border rounded p-3 bg-light">
            `;

            if (data.cuatrimestres && data.cuatrimestres.length > 0) {
                data.cuatrimestres.forEach(function (cuatri) {
                    contenido += `
                        <span class="badge bg-primary me-2 mb-2 p-2">
                            <i class="fas fa-calendar me-1"></i>${cuatri.nombre}
                        </span>
                    `;
                });
            } else {
                contenido += `
                    <p class="text-muted mb-0">
                        <i class="fas fa-info-circle me-1"></i>
                        No tiene cuatrimestres asignados
                    </p>
                `;
            }

            contenido += `
                            </div>
                        </div>
                    </div>
                </div>
            `;

            $('#detallesContenido').html(contenido);
            $('#btnEditar').attr('href', '/Cursos/Edit/' + idCurso);
        },
        error: function (xhr, status, error) {
            console.log("Error al cargar detalles:", xhr);
            $('#detallesContenido').html(`
                <div class="alert alert-danger text-center">
                    <i class="fas fa-exclamation-triangle fa-2x mb-2"></i>
                    <h5>Error al cargar los detalles</h5>
                    <p>No se pudo cargar la información del curso.</p>
                    <small class="text-muted">${xhr.responseJSON?.mensaje || error}</small>
                </div>
            `);
        }
    });
}



