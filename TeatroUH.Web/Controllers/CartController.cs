using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TeatroUH.Application.Interfaces;
using System.Security.Claims;

namespace TeatroUH.Web.Controllers
{
    [Authorize(Roles = "1")] // Solo clientes
    public class CartController : Controller
    {
        private readonly ICartService _cart;
        private readonly IEmailService _emailService;

        public CartController(ICartService cart, IEmailService emailService)
        {
            _cart = cart;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            var items = _cart.GetCart();
            ViewBag.Total = items.Sum(x => x.Quantity * 5000); // El precio debe venir del servicio idealmente
            return View(items);
        }

        [HttpPost]
        public IActionResult Add(int showtimeId, int qty = 1)
        {
            _cart.AddToCart(showtimeId, qty);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Confirmar()
        {
            var items = _cart.GetCart();
            if (items == null || !items.Any()) return RedirectToAction("Index");

            var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "cliente@teatro.com";
            var userName = User.Identity.Name ?? "Usuario";

            var total = items.Sum(x => x.Quantity * 5000);
            var listaProductos = items.Select(i => $"Función #{i.ShowtimeId} (Cant: {i.Quantity})").ToList();

            // Lógica principal de la entrega del 24-Feb
            await _emailService.EnviarConfirmacionCompra(userEmail, userName, listaProductos, total);

            _cart.ClearCart();

            TempData["Success"] = "¡Compra realizada con éxito! Se ha enviado un correo de confirmación.";
            return RedirectToAction("Index", "Home");
        }
    }
}