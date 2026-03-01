using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace TeatroUH.Web.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View(); // Aquí podrías crear una vista simple con un botón
        }

        [HttpPost]
        public async Task<IActionResult> Entrar()
        {
            // Simulamos el login del "Cliente" (Rol 1) para tu entrega del 15-Feb
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, "Richard"),
                new Claim(ClaimTypes.Email, "cliente@email.com"),
                new Claim(ClaimTypes.Role, "1") // ¡IMPORTANTE! El Rol 1 de comprador
            };

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CookieAuth", principal);

            return RedirectToAction("Index", "Cart");
        }
    }
}