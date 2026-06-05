using Bibliotec_MVC.Interfaces;
using Bibliotec_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bibliotec_MVC.Controllers
{
    public class ReservaController : Controller
    {
        private readonly IReservaService _reservaService;

        public ReservaController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        public async Task<IActionResult> Index()
        {
            string? adminSessao = HttpContext.Session.GetString("Admin");
            int.TryParse(HttpContext.Session.GetString("UsuarioId"), out int usuarioId);

            if (adminSessao == null || (adminSessao != "true" && adminSessao != "True"))
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.Admin = adminSessao == "True" || adminSessao == "true";

            IEnumerable<Reserva> reservas;

            if (ViewBag.Admin)
            {
                reservas = await _reservaService.BuscarReservasAsync();
            }
            else
            {
                reservas = await _reservaService.BuscarReservasPorUsuarioAsync(usuarioId);
            }

            return View(reservas);
        }
    }
}