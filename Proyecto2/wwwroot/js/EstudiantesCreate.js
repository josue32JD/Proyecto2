$(document).ready(function () {

    cargarCuatrimestres();
    cargarCursos();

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

    function validarIdentificacion() {
        var identificacion = $('#Identificacion').val().trim();
        if (!identificacion || identificacion.length !== 9) {
            muestraError('#Identificacion', 'La identificación debe tener exactamente 9 dígitos');
            return false;
        }
        if (!/^\d+$/.test(identificacion)) {
            muestraError('#Identificacion', 'La identificación solo debe contener números');
            return false;
        }
        limpiar('#Identificacion');
        return true;
    }

    function validarNombre() {
        var nombre = $('#Nombre').val().trim();
        if (!nombre || nombre.length < 2) {
            muestraError('#Nombre', 'El nombre es obligatorio (mínimo 2 caracteres)');
            return false;
        }
        limpiar('#Nombre');
        return true;
    }

    function validarApellidos() {
        var apellidos = $('#Apellidos').val().trim();
        if (!apellidos || apellidos.length < 2) {
            muestraError('#Apellidos', 'Los apellidos son obligatorios (mínimo 2 caracteres)');
            return false;
        }
        limpiar('#Apellidos');
        return true;
    }

    function validarProvincia() {
        var provincia = $('#Provincia').val().trim();
        if (!provincia || provincia.length < 3) {
            muestraError('#Provincia', 'La provincia es obligatoria (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Provincia');
        return true;
    }

    function validarCanton() {
        var canton = $('#Canton').val().trim();
        if (!canton || canton.length < 3) {
            muestraError('#Canton', 'El cantón es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Canton');
        return true;
    }

    function validarDistrito() {
        var distrito = $('#Distrito').val().trim();
        if (!distrito || distrito.length < 3) {
            muestraError('#Distrito', 'El distrito es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Distrito');
        return true;
    }

    function validarCuatrimestre() {
        if (!$('#ddlCuatrimestre').val()) {
            muestraError('#ddlCuatrimestre', 'Debe seleccionar un cuatrimestre');
            return false;
        }
        limpiar('#ddlCuatrimestre');
        return true;
    }

    function validarEmail() {
        var email = $('#Email').val().trim();
        var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!email || !regex.test(email)) {
            muestraError('#Email', 'Ingrese un correo electrónico válido');
            return false;
        }
        limpiar('#Email');
        return true;
    }

    function validarFechaNacimiento() {
        var fecha = $('#FechaNacimiento').val();
        if (!fecha) {
            muestraError('#FechaNacimiento', 'La fecha de nacimiento es obligatoria');
            return false;
        }
        limpiar('#FechaNacimiento');
        return true;
    }

    function validarCursosSeleccionados() {
        var cursosSeleccionados = $('input[name="IdCursos"]:checked').length;
        if (cursosSeleccionados === 0) {
            mostrarMensaje('Debe seleccionar al menos un curso', false);
            return false;
        }
        return true;
    }

    // Eventos en tiempo real
    $('#Identificacion').blur(validarIdentificacion).keyup(validarIdentificacion);
    $('#Nombre').blur(validarNombre).keyup(validarNombre);
    $('#Apellidos').blur(validarApellidos).keyup(validarApellidos);
    $('#FechaNacimiento').blur(validarFechaNacimiento).change(validarFechaNacimiento);
    $('#Provincia').blur(validarProvincia).keyup(validarProvincia);
    $('#Canton').blur(validarCanton).keyup(validarCanton);
    $('#Distrito').blur(validarDistrito).keyup(validarDistrito);
    $('#Email').blur(validarEmail).keyup(validarEmail);
    $('#ddlCuatrimestre').blur(validarCuatrimestre).change(validarCuatrimestre);

    // Validacion de identificacion duplicada
    $('#Identificacion').on('blur', function () {
        var identificacion = $(this).val().trim();
        if (identificacion.length === 9) {
            ajaxConToken({
                url: API_URL + '/EstudiantesApi/validar-usuario',
                type: 'POST',
                data: JSON.stringify({ Identificacion: identificacion }),
                success: function (data) {
                    if (!data.disponible) {
                        muestraError('#Identificacion', 'Esta identificación ya está registrada');
                    } else {
                        limpiar('#Identificacion');
                    }
                }
            });
        }
    });

    // Validacion de correo duplicado
    $('#Email').on('blur', function () {
        var email = $(this).val().trim();
        var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (regex.test(email)) {
            ajaxConToken({
                url: API_URL + '/EstudiantesApi/validar-correo',
                type: 'POST',
                data: JSON.stringify({ correo: email }),
                success: function (data) {
                    if (!data.disponible) {
                        muestraError('#Email', 'Este correo ya está registrado');
                    } else {
                        limpiar('#Email');
                    }
                }
            });
        }
    });

    // Cargar cuatrimestres
    function cargarCuatrimestres() {
        ajaxConToken({
            url: API_URL + '/EstudiantesApi/DropDownCuatris',
            type: 'GET',
            success: function (cuatrimestres) {
                var select = $('#ddlCuatrimestre');
                select.empty().append('<option value="">Seleccione...</option>');

                $.each(cuatrimestres, function (index, item) {
                    select.append(`<option value="${item.value}">${item.text}</option>`);
                });
            },
            error: function () {
                alert('Error al cargar cuatrimestres');
            }
        });
    }

    // CARGAR CURSOS
    function cargarCursos() {
        ajaxConToken({
            url: API_URL + '/EstudiantesApi/DropDownCursos',
            type: 'GET',
            success: function (cursos) {
                var divCursos = $('#divCursos');
                divCursos.empty();

                $.each(cursos, function (index, item) {
                    var checkbox = `
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" 
                                   name="IdCursos" value="${item.value}" id="curso_${item.value}">
                            <label class="form-check-label" for="curso_${item.value}">
                                ${item.text}
                            </label>
                        </div>
                    `;
                    divCursos.append(checkbox);
                });
            },
            error: function () {
                alert('Error al cargar cursos');
            }
        });
    }

    // Seleccionar y des seleccionar cursos
    $('#btnSeleccionarTodos').click(function () {
        $('input[name="IdCursos"]').prop('checked', true);
    });

    $('#btnDeseleccionarTodos').click(function () {
        $('input[name="IdCursos"]').prop('checked', false);
    });

    // ENVÍO DEL FORMULARIO (API)
    $('#FormularioEstudiante').submit(function (e) {
        e.preventDefault();

        // Validar todo
        if (!validarIdentificacion() || !validarNombre() || !validarApellidos() ||
            !validarFechaNacimiento() || !validarProvincia() || !validarCanton() ||
            !validarDistrito() || !validarEmail() || !validarCuatrimestre() ||
            !validarCursosSeleccionados()) {
            return;
        }

        // Recopilar cursos seleccionados
        var cursosSeleccionados = [];
        $('input[name="IdCursos"]:checked').each(function () {
            cursosSeleccionados.push(parseInt($(this).val()));
        });

        // Preparar datos
        var datos = {
            estudiante: {
                Identificacion: $('#Identificacion').val().trim(),
                Nombre: $('#Nombre').val().trim(),
                Apellidos: $('#Apellidos').val().trim(),
                FechaNacimiento: $('#FechaNacimiento').val(),
                Provincia: $('#Provincia').val().trim(),
                Canton: $('#Canton').val().trim(),
                Distrito: $('#Distrito').val().trim(),
                Email: $('#Email').val().trim(),
                IdCuatrimestre: parseInt($('#ddlCuatrimestre').val()),
                Activo: true
            },
            idCursos: cursosSeleccionados
        };

        // Enviar a la API
        ajaxConToken({
            url: API_URL + '/EstudiantesApi',
            type: 'POST',
            data: JSON.stringify(datos),
            success: function (response) {
                mostrarMensaje(response.mensaje, true);
                $('#FormularioEstudiante')[0].reset();
                $('input[name="IdCursos"]').prop('checked', false);
            },
            error: function (xhr) {
                var mensaje = 'Error al registrar estudiante';
                if (xhr.responseJSON && xhr.responseJSON.mensaje) {
                    mensaje = xhr.responseJSON.mensaje;
                }
                mostrarMensaje(mensaje, false);
            }
        });
    });

    // Mostrar mensajes
    function mostrarMensaje(texto, exito) {
        var tipo = exito ? 'alert-success' : 'alert-danger';
        $('.alert').remove();
        $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
            .text(texto)
            .hide()
            .appendTo('.card-body')
            .fadeIn(300)
            .delay(3000)
            .fadeOut(600, function () { $(this).remove(); });
    }
});