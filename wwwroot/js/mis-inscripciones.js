async function cancelarInscripcion(boton, idInscripcion, urlCancelar) {
    const fila = boton.parentNode.parentNode;
    const mensaje = fila.getElementsByClassName("mensaje-cancelacion")[0];
    const inputs = document.getElementsByTagName("input");
    let tokenAntiforgery = "";

    for (let i = 0; i < inputs.length; i++) {
        if (inputs[i].name === "__RequestVerificationToken") {
            tokenAntiforgery = inputs[i].value;
            break;
        }
    }

    boton.disabled = true;
    mensaje.textContent = "";

    const respuesta = await fetch(urlCancelar, {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded",
            "RequestVerificationToken": tokenAntiforgery
        },
        body: "idInscripcion=" + idInscripcion
    });
    const resultado = await respuesta.json();

    if (resultado.ok) {
        fila.parentNode.removeChild(fila);
    } else {
        mensaje.textContent = resultado.mensaje;
        boton.disabled = false;
    }
}
