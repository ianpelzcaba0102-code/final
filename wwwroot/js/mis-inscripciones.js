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

    let resultado;
    try {
        const respuesta = await fetch(urlCancelar, {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded",
                "RequestVerificationToken": tokenAntiforgery
            },
            body: "idInscripcion=" + idInscripcion
        });
        resultado = await respuesta.json();
    } catch (error) {
        mensaje.textContent = "No se pudo cancelar la inscripción. Intentá nuevamente.";
        boton.disabled = false;
        return;
    }

    if (resultado && resultado.ok) {
        fila.parentNode.removeChild(fila);
    } else {
        mensaje.textContent = resultado && resultado.mensaje
            ? resultado.mensaje
            : "No se pudo cancelar la inscripción. Intentá nuevamente.";
        boton.disabled = false;
    }
}
