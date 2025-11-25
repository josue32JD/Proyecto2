
// Verificar si está autenticado
function estaAutenticado() {
    // Obtiene el token del almacenamiento local
    const token = localStorage.getItem('token');
    // Si no hay token, significa que no está autenticado
    if (!token) {
        return false;
    }

    // Verificar si expiró
    const expiracion = localStorage.getItem('expiracion');
    if (expiracion && new Date(expiracion) < new Date()) {
        cerrarSesion();
        return false;
    }

    return true;
}


// Obtener token
function obtenerToken() {
    // Devuelve el token del almacenamiento local
    return localStorage.getItem('token');
}

// Obtener roles
function obtenerRoles() {
    // Roles guardados en localStorage
    const roles = localStorage.getItem('roles');
     // Convierte de JSON a array, si no hay devuelve array vacío
    return roles ? JSON.parse(roles) : [];
}

// Verificar si tiene un rol
function tieneRol(rol) {
    return obtenerRoles().includes(rol);
}

// AJAX con token (función PRINCIPAL)
function ajaxConToken(opciones) {
    if (!estaAutenticado()) {
        alert('Sesión expirada');
        window.location.href = '/Loggin/Create';
        return;
    }

    const token = obtenerToken();

    const config = {
        ...opciones,
        headers: {
            'Authorization': 'Bearer ' + token,
            'Content-Type': 'application/json'
        },
        beforeSend: function (xhr) {
            xhr.setRequestHeader('Authorization', 'Bearer ' + token);
            if (opciones.beforeSend) {
                opciones.beforeSend(xhr);
            }
        },
        error: function (xhr, status, error) {
            if (xhr.status === 401) {
                alert('Sesión expirada');
                cerrarSesion();
            } else if (xhr.status === 403) {
                alert('No tienes permisos para realizar esta acción');
            } else if (opciones.error) {
                opciones.error(xhr, status, error);
            }
        }
    };

    return $.ajax(config);
}

// Cerrar sesión
function cerrarSesion() {
    localStorage.clear();
    window.location.href = '/Loggin/Create';
}

// Aplicar permisos
function aplicarPermisosUI() {
    // Ocultar elementos según rol
    if (!tieneRol('Administrador')) {
        $('.solo-admin').hide();
    }

    if (!tieneRol('Docente')) {
        $('.solo-docente').hide();
    }

    if (!tieneRol('Coordinador')) {
        $('.solo-coordinador').hide();
    }

    if (!tieneRol('Administrador') && !tieneRol('Coordinador')) {
        $('.solo-admin-coordinador').hide();
    }

    if (!tieneRol('Administrador') && !tieneRol('Docente')) {
        $('.solo-admin-docente').hide(); 
    }

    if (!tieneRol('Administrador') && !tieneRol('Docente') && !tieneRol('Coordinador')) {
        $('.solo-admin-coordinador-docente').hide(); 
    }

}

// Verificar autenticación al cargar página
$(document).ready(function () {
    // Si no está en login, verificar autenticación
    if (!window.location.pathname.includes('/Loggin/')) {
        if (!estaAutenticado()) {
            window.location.href = '/Loggin/Create';
        } else {
            aplicarPermisosUI();
        }
    }
});