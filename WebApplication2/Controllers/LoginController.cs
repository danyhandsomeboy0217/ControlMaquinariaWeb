using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Entrar(string usuario, string password)
        {
            if (usuario == "admin" && password == "1234")
            {
                HttpContext.Session.SetString("Usuario", usuario);

                return RedirectToAction("Index", "Maquinas");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";

            return View("Index");
        }

        public IActionResult Salir()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
    }
}