using Microsoft.AspNetCore.Mvc;
using TPTDL2.Interfaces;
using TPTDL2.ViewModels;

namespace TPTDL2.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthenticationService _authService;

        // Inyectamos el servicio de autenticación
        public LoginController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        // GET: Muestra la pantalla de Login
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        // POST: Procesa el Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            // 1. Validar campos vacíos
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // 2. Intentar loguearse con el servicio
            var loginExitoso = _authService.Login(model.Username, model.Password);

            if (loginExitoso)
            {
                // Si sale bien, vamos al Home
                return RedirectToAction("Index", "Home");
            }

            // 3. Si sale mal, mostramos error
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return View("Index", model);
        }

        // GET: Logout
        public IActionResult Logout()
        {
            _authService.Logout();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}