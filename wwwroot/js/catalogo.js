async function verMas(boton, urlVerMas, urlDetalle, rutaImagenes) {
    const contenedorTalleres = document.getElementById("talleres");
    const mensajeError = document.getElementById("errorVerMas");
    const cantidadMostrada = document.getElementsByClassName("taller-card").length;

    boton.disabled = true;
    mensajeError.textContent = "";

    let resultado;
    try {
        const respuesta = await fetch(urlVerMas + "?cantidadMostrada=" + cantidadMostrada);
        resultado = await respuesta.json();
    } catch (error) {
        mensajeError.textContent = "No se pudieron cargar más talleres. Intentá nuevamente.";
        boton.disabled = false;
        return;
    }

    if (resultado === null || resultado.ok === false || !resultado.talleres) {
        mensajeError.textContent = resultado && resultado.mensaje
            ? resultado.mensaje
            : "No se pudieron cargar más talleres. Intentá nuevamente.";
        boton.disabled = false;
        return;
    }

    for (let i = 0; i < resultado.talleres.length; i++) {
        const taller = resultado.talleres[i];
        const tarjeta = document.createElement("a");
        tarjeta.className = "taller-card";
        tarjeta.href = urlDetalle + "?id=" + taller.id;

        const imagen = document.createElement("img");
        imagen.src = rutaImagenes + taller.imagen;
        imagen.alt = taller.nombre;

        const contenido = document.createElement("div");
        contenido.className = "taller-card-content";

        const nombre = document.createElement("h2");
        nombre.textContent = taller.nombre;

        const categoria = document.createElement("p");
        categoria.className = "taller-category";
        categoria.textContent = taller.nombreCategoria;

        contenido.appendChild(nombre);
        contenido.appendChild(categoria);
        tarjeta.appendChild(imagen);
        tarjeta.appendChild(contenido);
        contenedorTalleres.appendChild(tarjeta);
    }

    if (!resultado.hayMas) {
        boton.style.display = "none";
    } else {
        boton.disabled = false;
    }
}
