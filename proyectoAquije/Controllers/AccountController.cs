using Microsoft.AspNetCore.Mvc;
using proyectoAquije.Models;

namespace proyectoAquije.Controllers
{
    public class AccountController : Controller
    {
        //GET : /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //POST : /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UsuarioModel usuarioModel)
        {
            if (!ModelState.IsValid)
            {
                return View(usuarioModel);
            }

            TempData["Message"] = $"Usuario {usuarioModel.nombre} registrado correctamente.";
             return RedirectToAction("Index","Home");
        }

    }
}
