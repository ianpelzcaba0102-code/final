let numeroConsultaLugares = 0;

async function cargarLugares(url, idEncuentro) {
    const resultadoLugares = document.getElementById("lugaresDisponibles");
    numeroConsultaLugares++;
    const consultaActual = numeroConsultaLugares;
    resultadoLugares.innerHTML = "Consultando lugares disponibles...";

    let datos;
    try {
        const respuesta = await fetch(url + "?idEncuentro=" + idEncuentro);
        datos = await respuesta.json();
    } catch (error) {
        if (consultaActual === numeroConsultaLugares) {
            resultadoLugares.textContent =
                "No se pudieron consultar los lugares disponibles. Intentá nuevamente.";
        }
        return;
    }

    if (consultaActual !== numeroConsultaLugares) {
        return;
    }

    if (datos === null || datos.ok === false) {
        resultadoLugares.textContent = datos && datos.mensaje
            ? datos.mensaje
            : "No se pudieron consultar los lugares disponibles.";
    } else if (datos.lugaresDisponibles === undefined) {
        resultadoLugares.textContent = "No se pudieron consultar los lugares disponibles.";
    } else {
        resultadoLugares.innerHTML =
            "Lugares disponibles: <strong>" + datos.lugaresDisponibles + "</strong>";
    }
}
