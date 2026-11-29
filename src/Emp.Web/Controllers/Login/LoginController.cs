using Emp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Emp.Web.Controllers.Login;

public class LoginController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public ActionResult Index(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (model.Email == "admin@admin.com" && model.Password == "123456")
            // Criar sessão ou cookie de autenticação
            //Session["UsuarioLogadoEmail"] = model.Email;
            return RedirectToAction("Index", "Home");

        ModelState.AddModelError("", "E-mail ou senha inválidos.");
        return View(model);
    }

    public ActionResult Logout()
    {
        //Session.Clear();
        return RedirectToAction("Index", "Login");
    }
}