using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TallerescExtracurriculares.Models;

namespace TallerescExtracurriculares.Controllers;

public class TallerController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (HttpContext.Session.GetString("IdUsuario") is null)
        {
            context.ActionDescriptor.RouteValues.TryGetValue(
                "action",
                out string? nombreAccion
            );

            bool esCancelacion = string.Equals(
                nombreAccion,
                nameof(CancelarInscripcion),
                StringComparison.OrdinalIgnoreCase
            );
            bool esFetch = string.Equals(nombreAccion, nameof(VerMas), StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(nombreAccion, nameof(LugaresDisponibles), StringComparison.OrdinalIgnoreCase);

            if (esFetch)
            {
                Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Result = Json(new
                {
                    ok = false,
                    mensaje = "Tu sesión expiró. Iniciá sesión nuevamente."
                });
                return;
            }

            if (!esCancelacion)
            {
                TempData["ErrorSesion"] = "Tu sesión expiró. Iniciá sesión nuevamente.";
                context.Result = RedirectToAction("Login", "Cuenta");
                return;
            }
        }

        base.OnActionExecuting(context);
    }

    public IActionResult Catalogo()
    {
        List<Taller> talleres = BD.ObtenerTalleres(0);
        ViewBag.HayMas = BD.HayMasTalleres(talleres.Count);
        ViewBag.ErrorCatalogo = TempData["ErrorCatalogo"];
        return View(talleres);
    }

    [HttpGet]
    public IActionResult VerMas(int cantidadMostrada)
    {
        if (cantidadMostrada < 0)
        {
            return BadRequest();
        }

        List<Taller> talleres = BD.ObtenerTalleres(cantidadMostrada);
        List<object> talleresJson = new List<object>();

        foreach (Taller taller in talleres)
        {
            talleresJson.Add(new
            {
                id = taller.Id,
                nombre = taller.Nombre,
                imagen = taller.Imagen,
                nombreCategoria = taller.NombreCategoria
            });
        }

        bool hayMas = BD.HayMasTalleres(cantidadMostrada + talleres.Count);

        return Json(new { talleres = talleresJson, hayMas });
    }

    public IActionResult Detalle(int id)
    {
        Taller? taller = BD.ObtenerTaller(id);
        if (taller is null)
        {
            TempData["ErrorCatalogo"] = "El taller solicitado no existe.";
            return RedirectToAction(nameof(Catalogo));
        }
        if (!taller.Activo)
        {
            TempData["ErrorCatalogo"] = "Este taller está inactivo y no se puede ver ni reservar.";
            return RedirectToAction(nameof(Catalogo));
        }

        ViewBag.Taller = taller;
        ViewBag.Encuentros = BD.ObtenerEncuentrosFuturos(taller.Id);
        ViewBag.ErrorInscripcion = TempData["ErrorInscripcion"];
        ViewBag.MensajeInscripcion = TempData["MensajeInscripcion"];
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Inscribirse(int idEncuentro)
    {
        if (!int.TryParse(HttpContext.Session.GetString("IdUsuario"), out int idUsuario))
        {
            HttpContext.Session.Clear();
            TempData["ErrorSesion"] = "Tu sesión expiró. Iniciá sesión nuevamente.";
            return RedirectToAction("Login", "Cuenta");
        }

        Encuentro? encuentro = BD.ObtenerEncuentro(idEncuentro);
        if (encuentro is null)
        {
            TempData["ErrorCatalogo"] = "El encuentro seleccionado no existe.";
            return RedirectToAction(nameof(Catalogo));
        }
        if (!BD.TallerEstaActivo(encuentro.IdTaller))
        {
            TempData["ErrorCatalogo"] = "El taller está inactivo y no se puede reservar.";
            return RedirectToAction(nameof(Catalogo));
        }

        DateTime fechaHoraEncuentro = encuentro.FechaHora;
        if (fechaHoraEncuentro <= DateTime.Now)
        {
            TempData["ErrorInscripcion"] = "No podés inscribirte: el encuentro ya pasó.";
            return RedirectToAction(nameof(Detalle), new { id = encuentro.IdTaller });
        }

        int diasDesdeLunes = ((int)fechaHoraEncuentro.DayOfWeek + 6) % 7;
        DateTime lunes = fechaHoraEncuentro.Date.AddDays(-diasDesdeLunes);
        DateTime lunesSiguiente = lunes.AddDays(7);

        if (BD.ExisteInscripcionActiva(idUsuario, idEncuentro))
        {
            TempData["ErrorInscripcion"] = "Ya estás inscripto en este encuentro.";
        }
        else if (BD.ContarInscripcionesActivas(idEncuentro) >= encuentro.Cupo)
        {
            TempData["ErrorInscripcion"] = "El encuentro ya no tiene lugares disponibles.";
        }
        else if (BD.ContarInscripcionesDeLaSemana(idUsuario, lunes, lunesSiguiente) >= 2)
        {
            TempData["ErrorInscripcion"] =
                "Ya tenés 2 encuentros activos inscriptos durante esa semana. El máximo permitido es 2.";
        }
        else
        {
            int resultado = BD.RegistrarInscripcion(
                idEncuentro,
                idUsuario,
                lunes,
                lunesSiguiente
            );

            if (resultado == BD.InscripcionRegistrada)
            {
                TempData["MensajeInscripcion"] = "Te inscribiste correctamente.";
            }
            else if (resultado == BD.InscripcionDuplicada)
            {
                TempData["ErrorInscripcion"] = "Ya estás inscripto en este encuentro.";
            }
            else if (resultado == BD.InscripcionSinCupo)
            {
                TempData["ErrorInscripcion"] = "El encuentro ya no tiene lugares disponibles.";
            }
            else if (resultado == BD.LimiteSemanalAlcanzado)
            {
                TempData["ErrorInscripcion"] =
                    "Ya tenés 2 encuentros activos inscriptos durante esa semana. El máximo permitido es 2.";
            }
            else if (resultado == BD.TallerInactivo)
            {
                TempData["ErrorCatalogo"] = "El taller está inactivo y no se puede reservar.";
                return RedirectToAction(nameof(Catalogo));
            }
            else if (resultado == BD.EncuentroPasado)
            {
                TempData["ErrorInscripcion"] = "No podés inscribirte: el encuentro ya pasó.";
            }
            else if (resultado == BD.UsuarioInexistente)
            {
                HttpContext.Session.Clear();
                TempData["ErrorSesion"] = "Tu sesión expiró. Iniciá sesión nuevamente.";
                return RedirectToAction("Login", "Cuenta");
            }
            else if (resultado == BD.EncuentroInexistente)
            {
                TempData["ErrorCatalogo"] = "El encuentro seleccionado no existe.";
                return RedirectToAction(nameof(Catalogo));
            }
            else
            {
                TempData["ErrorInscripcion"] =
                    "No se pudo completar la inscripción. Intentá nuevamente.";
            }
        }

        return RedirectToAction(nameof(Detalle), new { id = encuentro.IdTaller });
    }

    [HttpGet]
    public IActionResult LugaresDisponibles(int idEncuentro)
    {
        int? lugaresDisponibles = BD.ObtenerLugaresDisponibles(idEncuentro);
        if (lugaresDisponibles is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Json(new { ok = false, mensaje = "El encuentro seleccionado no existe." });
        }

        return Json(new { lugaresDisponibles });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CancelarInscripcion(int idInscripcion)
    {
        if (!int.TryParse(HttpContext.Session.GetString("IdUsuario"), out int idUsuario))
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Json(new { ok = false, mensaje = "Tu sesión expiró. Iniciá sesión nuevamente." });
        }

        Inscripcion? inscripcion = BD.ObtenerInscripcionParaCancelar(idInscripcion, idUsuario);
        if (inscripcion is null)
        {
            return Json(new { ok = false, mensaje = "La inscripción no existe o no te pertenece." });
        }
        if (inscripcion.Cancelado)
        {
            return Json(new { ok = false, mensaje = "La inscripción ya fue cancelada." });
        }
        if (inscripcion.FechaHora <= DateTime.Now)
        {
            return Json(new { ok = false, mensaje = "No se puede cancelar: el encuentro ya comenzó o pasó." });
        }
        if (!BD.CancelarInscripcion(idInscripcion))
        {
            return Json(new { ok = false, mensaje = "La inscripción ya fue cancelada." });
        }

        return Json(new { ok = true, mensaje = "Inscripción cancelada." });
    }

    public IActionResult MisInscripciones()
    {
        if (!int.TryParse(HttpContext.Session.GetString("IdUsuario"), out int idUsuario))
        {
            HttpContext.Session.Clear();
            TempData["ErrorSesion"] = "Tu sesión expiró. Iniciá sesión nuevamente.";
            return RedirectToAction("Login", "Cuenta");
        }

        List<Inscripcion> inscripciones = BD.ObtenerInscripcionesUsuario(idUsuario);
        List<Inscripcion> proximas = new List<Inscripcion>();
        List<Inscripcion> pasadas = new List<Inscripcion>();
        DateTime ahora = DateTime.Now;

        foreach (Inscripcion inscripcion in inscripciones)
        {
            if (inscripcion.FechaHora > ahora && !inscripcion.Cancelado)
            {
                proximas.Add(inscripcion);
            }
            else
            {
                pasadas.Add(inscripcion);
            }
        }

        ViewBag.Proximas = proximas;
        ViewBag.Pasadas = pasadas;

        return View();
    }
}
