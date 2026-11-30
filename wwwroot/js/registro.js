function validarRegistro() {
    const email = document.getElementById("Email").value;
    const nombreUsuario = document.getElementById("NombreUsuario").value;
    const contrasena = document.getElementById("Contrasena").value;
    const repetirContrasena = document.getElementById("RepetirContrasena").value;
    const nombre = document.getElementById("Nombre").value;
    const apellido = document.getElementById("Apellido").value;
    const contenedorErrores = document.getElementById("erroresValidacion");
    let errores = "";

    if (email === "") {
        errores += "<p>El correo electrónico es obligatorio.</p>";
    }
    if (email.length > 254) {
        errores += "<p>El correo electrónico no puede superar los 254 caracteres.</p>";
    }

    if (nombreUsuario === "") {
        errores += "<p>El nombre de usuario es obligatorio.</p>";
    }
    if (nombreUsuario.length > 50) {
        errores += "<p>El nombre de usuario no puede superar los 50 caracteres.</p>";
    }

    if (contrasena === "") {
        errores += "<p>La contraseña es obligatoria.</p>";
    }
    if (contrasena.length > 50) {
        errores += "<p>La contraseña no puede superar los 50 caracteres.</p>";
    }

    if (repetirContrasena === "") {
        errores += "<p>Repetir la contraseña es obligatorio.</p>";
    }
    if (repetirContrasena.length > 50) {
        errores += "<p>La repetición de la contraseña no puede superar los 50 caracteres.</p>";
    }

    if (nombre === "") {
        errores += "<p>El nombre es obligatorio.</p>";
    }
    if (nombre.length > 50) {
        errores += "<p>El nombre no puede superar los 50 caracteres.</p>";
    }

    if (apellido === "") {
        errores += "<p>El apellido es obligatorio.</p>";
    }
    if (apellido.length > 50) {
        errores += "<p>El apellido no puede superar los 50 caracteres.</p>";
    }

    if (contrasena !== repetirContrasena) {
        errores += "<p>Las contraseñas no coinciden.</p>";
    }

    contenedorErrores.innerHTML = errores;

    if (errores !== "") {
        return false;
    }

    return true;
}
