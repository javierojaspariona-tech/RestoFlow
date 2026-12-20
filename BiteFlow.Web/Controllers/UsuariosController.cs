using System.Security.Claims;
using BiteFlow.Web.Data;
using BiteFlow.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiteFlow.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class UsuariosController : Controller
{
    private static readonly string[] RolesPermitidos = { Roles.Administrador, Roles.Cajero, Roles.Cliente };

    private readonly UsuarioRepository _service;
    public UsuariosController(UsuarioRepository service) => _service = service;

    private bool EsAjax() =>
        string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

    private int IdActual() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _service.ListarAsync(ct));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(UsuarioViewModel m, CancellationToken ct)
    {
        string? error = null;

        if (!ModelState.IsValid)
            error = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        else if (!RolesPermitidos.Contains(m.Rol))
            error = "Selecciona un rol válido.";
        else if (m.IdUsuario == 0 && string.IsNullOrWhiteSpace(m.Password))
            error = "Ingresa una contraseña.";
        else if (m.IdUsuario != 0 && m.IdUsuario == IdActual() && m.Rol != Roles.Administrador)
            error = "No puedes quitarte el rol de Administrador a ti mismo.";

        if (error is null)
        {
            try
            {
                await _service.GuardarAsync(m.IdUsuario, m.Nombres, m.Apellidos, m.Correo, m.Password, m.Rol, ct);
            }
            catch (InvalidOperationException ex) { error = ex.Message; }
            catch (DbUpdateException) { error = "No se pudo guardar el usuario. Verifica que el correo no esté repetido."; }
        }

        if (error is null)
        {
            TempData["Success"] = m.IdUsuario == 0 ? "Usuario creado." : "Usuario actualizado.";
            if (EsAjax()) return Json(new { ok = true });
        }
        else
        {
            if (EsAjax()) return BadRequest(new { ok = false, mensaje = error });
            TempData["Error"] = error;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, CancellationToken ct)
    {
        try
        {
            var activo = await _service.CambiarEstadoAsync(id, IdActual(), ct);
            if (EsAjax()) return Json(new { ok = true, activo });
            TempData["Success"] = activo ? "Usuario activado." : "Usuario desactivado.";
        }
        catch (InvalidOperationException ex)
        {
            if (EsAjax()) return BadRequest(new { ok = false, mensaje = ex.Message });
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
