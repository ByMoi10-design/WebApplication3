using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;
using WebApplication3.Services;

namespace WebApplication3.Controllers
{
    public class LoginController : Controller
    {

        private readonly AuthService _authService;


        public LoginController(AuthService authService)
        {
            _authService = authService;
        }


        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }


            bool valido = _authService.ValidarUsuario(
                model.Usuario,
                model.Password
            );

            if (valido)
            {
                HttpContext.Session.SetString("Usuario", model.Usuario);

                return RedirectToAction("Welcome");
            }


            return RedirectToAction("Error");
        }


        public IActionResult Welcome()
        {
            var usuario = HttpContext.Session.GetString("Usuario");

            if (usuario == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Usuario = usuario;

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }


        public IActionResult Error()
        {
            return View();
        }

    }
}