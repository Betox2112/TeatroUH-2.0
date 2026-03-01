using Microsoft.AspNetCore.Mvc;
using TeatroUH.Application.Interfaces;

namespace TeatroUH.Web.Controllers
{
    public class FuncionesController : Controller
    {
        private readonly IShowtimeService _showtimeService;

        public FuncionesController(IShowtimeService showtimeService)
        {
            _showtimeService = showtimeService;
        }

        // Muestra todas las funciones activas y futuras
        public async Task<IActionResult> Index()
        {
            ViewBag.IsAdmin = false;
            var funciones = await _showtimeService.GetAvailableAsync();
            return View(funciones);
        }

        // Filtra funciones por una obra específica
        public async Task<IActionResult> PorObra(int playId)
        {
            ViewBag.IsAdmin = false;
            var funciones = await _showtimeService.GetAvailableByPlayIdAsync(playId);
            ViewBag.PlayId = playId;
            return View(funciones);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            ViewBag.IsAdmin = false;
            var fn = await _showtimeService.GetByIdAsync(id);
            if (fn == null) return NotFound();
            return View(fn);
        }
    }
}