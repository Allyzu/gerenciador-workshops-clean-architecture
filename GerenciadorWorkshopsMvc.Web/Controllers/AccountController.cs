using GerenciadorWorkshopsMvc.Domain;
using GerenciadorWorkshopsMvc.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GerenciadorWorkshopsMvc.Controllers;

public class AccountController : Controller
{
    private static readonly List<UsuarioModels> Usuarios =
    [
        new() { Id = 1, Nome = "Admin", Email = "admin@teste.com", Senha = "1234", Role = "Admin" },
        new() { Id = 2, Nome = "Usuario", Email = "user@teste.com", Senha = "1234", Role = "Usuario" }
    ];

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = Usuarios.FirstOrDefault(u =>
            string.Equals(u.Email, model.Email, StringComparison.OrdinalIgnoreCase) &&
            u.Senha == model.Senha);

        if (usuario is null)
        {
            model.MensagemErro = "Credenciais invalidas.";
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties { IsPersistent = true };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}


