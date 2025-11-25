$(document).ready(function () {
    // Cargar datos completos del curso al iniciar
    cargarDatosCursoCompleto(idCurso);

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

    function validarNombre() {
        var nombre = $('#Nombre').val().trim();
        if (!nombre || nombre.length < 3) {
            muestraError('#Nombre', 'El nombre es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Nombre');
        return true;
    }

    function validarDescripcion() {
        var descripcion = $('#Descripcion').val().trim();
        if (!descripcion || descripcion.length < 3) {
            muestraError('#Descripcion', 'La descripción es obligatoria (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Descripcion');
        return true;
    }

    function validarCodigo() {
        var codigo = $('#Codigo').val().trim();
        if (!codigo || codigo.length < 2) {
            muestraError('#Codigo', 'El código es obligatorio (mínimo 2 caracteres)');
            return false;
        }
        limpiar('#Codigo');
        return true;
    }

    function validarCreditos() {
        var creditos = $('#Creditos').val().trim();
        if (!creditos || isNaN(creditos) || parseInt(creditos) <= 0) {
            muestraError('#Creditos', 'Debe ingresar un número válido de créditos');
            return false;
        }
        limpiar('#Creditos');
        return true;
    }

    function validarCuatrisSeleccionados() {
        var cursosCuatris = $('input[name="IdCuatrimestre"]:checked').length;
        if (cursosCuatris === 0) {
            mostrarMensaje('Debe seleccionar al menos un cuatrimestre', false);
            return false;
        }
        return true;
    }

    // Eventos para validar
    $('#Nombre').blur(validarNombre).keyup(validarNombre);
    $('#Descripcion').blur(validarDescripcion).keyup(validarDescripcion);
    $('#Codigo').blur(validarCodigo).keyup(validarCodigo);
    $('#Creditos').blur(validarCreditos).keyup(validarCreditos);

    // Validación completa
    window.ValidarCursoCompleto = function () {
        var valido = true;
        $('.alert').remove();

        if (!validarNombre()) valido = false;
        if (!validarDescripcion()) valido = false;
        if (!validarCodigo()) valido = false;
        if (!validarCreditos()) valido = false;
        if (!validarCuatrisSeleccionados()) valido = false;

        return valido;
    }

    // Envío del formulario - EDITAR
    $('#FormularioCurso').submit(function (e) {
        e.preventDefault();

        if (!window.ValidarCursoCompleto()) {
            return;
        }

        // Recopilar cuatrimestres seleccionados
        var idsCuatrimestres = [];
        $('input[name="IdCuatrimestre"]:checked').each(function () {
            idsCuatrimestres.push(parseInt($(this).val()));
        });

        var datos = {
            IdCurso: idCurso,
            Nombre: $('#Nombre').val().trim(),
            Descripcion: $('#Descripcion').val().trim(),
            Codigo: $('#Codigo').val().trim(),
            Creditos: parseInt($('#Creditos').val().trim()),
            Activo: $('#Activo').val() === 'true',
            IdsCuatrimestres: idsCuatrimestres
        };

        console.log("Datos a enviar para editar:", datos);

        // Deshabilitar botón
        $('#btnTexto').addClass('d-none');
        $('#btnSpinner').removeClass('d-none');
        $('button[type="submit"]').prop('disabled', true);

        ajaxConToken({
            url: API_URL + '/CursosApi/' + idCurso,
            type: 'PUT',
            data: JSON.stringify(datos),
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                console.log("ÉXITO:", response);
                mostrarMensaje(response.mensaje, true);

                // Rehabilitar botón
                $('#btnTexto').removeClass('d-none');
                $('#btnSpinner').addClass('d-none');
                $('button[type="submit"]').prop('disabled', false);

               
            },
            error: function (xhr, status, error) {
                console.log("ERROR COMPLETO:", xhr);
                console.log("Response JSON:", xhr.responseJSON);

                let mensaje = 'Error al actualizar el curso.';
                if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                    mensaje = xhr.responseJSON.mensaje;
                } else if (xhr.responseJSON && xhr.responseJSON.errors) {
                    mensaje = "Errores de validación: " + JSON.stringify(xhr.responseJSON.errors);
                }
                mostrarMensaje(mensaje, false);

                // Rehabilitar botón
                $('#btnTexto').removeClass('d-none');
                $('#btnSpinner').addClass('d-none');
                $('button[type="submit"]').prop('disabled', false);
            }
        });
    });

    function mostrarMensaje(texto, exito) {
        var tipo = exito ? 'alert-success' : 'alert-danger';
        $('.alert').remove();
        $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
            .text(texto)
            .hide()
            .appendTo('.card')
            .fadeIn(300)
            .delay(3000)
            .fadeOut(600, function () {
                $(this).remove();
            });
    }

    // Seleccionar y deseleccionar cursos
    $('#btnSeleccionarTodos').click(function () {
        $('input[name="IdCuatrimestre"]').prop('checked', true);
    });

    $('#btnDeseleccionarTodos').click(function () {
        $('input[name="IdCuatrimestre"]').prop('checked', false);
    });
});

// Cargar datos completos del curso (curso + cuatrimestres)
function cargarDatosCursoCompleto(idCurso) {
    ajaxConToken({
        url: API_URL + '/CursosApi/Completo/' + idCurso,
        type: 'GET',
        success: function (data) {
            console.log("Datos del curso cargados:", data);

            // Llenar datos básicos del curso
            $('#Nombre').val(data.curso.nombre);
            $('#Descripcion').val(data.curso.descripcion);
            $('#Codigo').val(data.curso.codigo);
            $('#Creditos').val(data.curso.creditos);
            $('#Activo').val(data.curso.activo.toString());

            // Cargar cuatrimestres y marcar los seleccionados
            cargarCuatris().then(function () {
                if (data.cuatrimestres && data.cuatrimestres.length > 0) {
                    console.log("Marcando cuatrimestres:", data.cuatrimestres);
                    data.cuatrimestres.forEach(function (cuatri) {
                        $(`input[name="IdCuatrimestre"][value="${cuatri.idCuatrimestre}"]`).prop('checked', true);
                    });
                }
            }).catch(function () {
                console.log("Error al cargar cuatrimestres");
            });
        },
        error: function (xhr, status, error) {
            console.log("Error al cargar curso completo:", xhr);
            mostrarMensaje("No se pudo cargar la información del curso", false);
        }
    });
}

// Cargar cuatrimestres disponibles
function cargarCuatris() {
    return new Promise((resolve, reject) => {
        ajaxConToken({
            url: API_URL + '/EstudiantesApi/DropDownCuatris',
            type: 'GET',
            success: function (cuatrimestres) {
                var divCuatris = $('#divCuatris');
                divCuatris.empty();

                if (!cuatrimestres || cuatrimestres.length === 0) {
                    divCuatris.html('<div class="text-muted">No hay cuatrimestres disponibles</div>');
                    resolve();
                    return;
                }

                $.each(cuatrimestres, function (index, item) {
                    var checkbox = `
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" 
                                   name="IdCuatrimestre" value="${item.value}" id="cuatri_${item.value}">
                            <label class="form-check-label" for="cuatri_${item.value}">
                                ${item.text}
                            </label>
                        </div>
                    `;
                    divCuatris.append(checkbox);
                });
                resolve();
            },
            error: function () {
                $('#divCuatris').html('<div class="text-danger">Error al cargar cuatrimestres</div>');
                reject();
            }
        });
    });
}