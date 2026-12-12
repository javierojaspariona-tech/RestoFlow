using System.Security.Claims;
using BiteFlow.Web.Models;
using BiteFlow.Web.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiteFlow.Web.Controllers;

public class AccountController : Controller
{
    private readonly AuthRepository _auth;
    public AccountController(AuthRepository auth) => _auth = auth;

    // ---------------- LOGIN ----------------
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null, CancellationToken ct = default)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var user = await _auth.ValidarAsync(model.Correo, model.Password, ct);
        if (user == null)
        {
            ModelState.AddModelError("", "Correo o contraseña incorrectos.");
            return View(model);
        }

        await IniciarSesionAsync(user, model.Recordarme);
        return RedirigirTrasAcceso(user, returnUrl);
    }

    // ---------------- REGISTRO ----------------
    [HttpGet, AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new RegistroClienteViewModel());
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegistroClienteViewModel model, string? returnUrl = null, CancellationToken ct = default)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _auth.RegistrarClienteAsync(model.Nombres, model.Apellidos, model.Correo,
                model.Password, model.Telefono, model.Direccion, ct);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }

        // Inicia sesion automaticamente y lo devuelve a donde estaba
        var user = await _auth.ValidarAsync(model.Correo, model.Password, ct);
        if (user == null)
        {
            // Plan B: si por algo no se pudo iniciar sesion, lo manda al login conservando el destino
            TempData["Success"] = "Cuenta creada. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        await IniciarSesionAsync(user, false);
        TempData["Success"] = $"Cuenta creada. ¡Bienvenid@, {user.Nombres}!";
        return RedirigirTrasAcceso(user, returnUrl);
    }

    // ---------------- LOGOUT / ACCESO DENEGADO ----------------
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    // ---------------- Ayudantes ----------------
    private async Task IniciarSesionAsync(Usuario user, bool persistente)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
            new(ClaimTypes.Name, $"{user.Nombres} {user.Apellidos}"),
            new(ClaimTypes.Email, user.Correo),
            new(ClaimTypes.Role, user.Rol!.Nombre)
        };
        if (user.Cliente is not null)
            claims.Add(new Claim("IdCliente", user.Cliente.IdCliente.ToString()));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = persistente });
    }

    private IActionResult RedirigirTrasAcceso(Usuario user, string? returnUrl)
    {
        // Solo direcciones del propio sitio (evita redirecciones a paginas externas)
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return user.Rol!.Nombre switch
        {
            Roles.Administrador => RedirectToAction("Admin", "Home"),
            Roles.Cajero => RedirectToAction("Index", "Pagos"),
            _ => RedirectToAction("Index", "Home")
        };
    }
}
