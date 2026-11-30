async function cargarLugares(url, idEncuentro) {
    const resultadoLugares = document.getElementById("lugaresDisponibles");
    resultadoLugares.innerHTML = "Consultando lugares disponibles...";

    const respuesta = await fetch(url + "?idEncuentro=" + idEncuentro);
    const datos = await respuesta.json();

    if (datos.ok === false) {
        resultadoLugares.textContent = datos.mensaje;
    } else {
        resultadoLugares.innerHTML =
            "Lugares disponibles: <strong>" + datos.lugaresDisponibles + "</strong>";
    }
}
