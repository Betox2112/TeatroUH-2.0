using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeatroUH.Application.DTOs;
using TeatroUH.Application.Interfaces;
using TeatroUH.Domain.Entities;
using TeatroUH.Infrastructure.Data;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace TeatroUH.Web.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IAuthService _authService;
        private readonly TeatroUHDbContext _db;

        public CuentaController(IAuthService authService, TeatroUHDbContext db)
        {
            _authService = authService;
            _db = db;
        }

        // ---------- PÁGINA PRINCIPAL ----------
        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("USER_EMAIL");
            var role = HttpContext.Session.GetString("USER_ROLE");

            ViewBag.Email = email;
            ViewBag.Role = role;

            return View();
        }

        // ---------- HISTORIAL DE RESERVAS ----------
        public async Task<IActionResult> MisReservas()
        {
            var email = HttpContext.Session.GetString("USER_EMAIL");
            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction("Login");

            email = email.Trim().ToLower();

            var reservas = await _db.Reservations
                .Include(r => r.Items)
                    .ThenInclude(i => i.Showtime)
                        .ThenInclude(s => s.Play)
                .Where(r => r.CustomerEmail != null && r.CustomerEmail.ToLower() == email)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reservas);
        }

        // ---------- REGISTER ----------
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterDTO());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO model)
        {
            var captchaResponse = Request.Form["g-recaptcha-response"];
            using (var httpClient = new HttpClient())
            {
                var values = new Dictionary<string, string>
                {
                    { "secret", "6Lc7p2gsAAAAAL9gwLhacrDp-sjqBlz9qeIKtTOZ" },
                    { "response", captchaResponse }
                };

                var content = new FormUrlEncodedContent(values);
                var response = await httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
                var jsonString = await response.Content.ReadAsStringAsync();
                dynamic jsonData = JsonConvert.DeserializeObject(jsonString);

                if (jsonData.success != true)
                {
                    ModelState.AddModelError("", "Captcha inválido, intente de nuevo.");
                    return View(model);
                }
            }

            if (!ModelState.IsValid) return View(model);

            var user = new User
            {
                Nombre = model.Nombre.Trim(),
                Email = model.Email.Trim(),
                Password = model.Password,
                Role = Role.Comprador
            };

            var ok = _authService.Register(user);
            if (!ok)
            {
                ModelState.AddModelError("", "Ese correo ya está registrado.");
                return View(model);
            }

            HttpContext.Session.SetString("USER_EMAIL", user.Email);
            HttpContext.Session.SetString("USER_ROLE", user.Role.ToString());

            TempData["SuccessMessage"] = "¡Registro exitoso!";
            return RedirectToAction("Index");
        }

        // ---------- LOGIN ----------
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginDTO());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _authService.Login(model.Email.Trim(), model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Credenciales incorrectas.");
                return View(model);
            }

            HttpContext.Session.SetString("USER_EMAIL", user.Email);
            HttpContext.Session.SetString("USER_ROLE", user.Role.ToString());

            TempData["SuccessMessage"] = "¡Bienvenido!";
            return RedirectToAction("Index");
        }

        // ---------- LOGOUT (CORREGIDO Y SIN ERRORES) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // 1. Limpia la sesión del servidor
            HttpContext.Session.Clear();

            // 2. Cerramos sesión usando el nombre "CookieAuth" que pide tu proyecto
            await HttpContext.SignOutAsync("CookieAuth");

            TempData["SuccessMessage"] = "Has cerrado sesión correctamente.";

            // 3. Redirige al Home para refrescar el Layout
            return RedirectToAction("Index", "Home");
        }
    }
}