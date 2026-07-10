using GestionUsuarios.Core.Interfaces;
using GestionUsuarios.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionUsuarios.Web.Controllers;

/// <summary>
/// Controlador para el perfil de usuario (requiere autenticación).
/// </summary>
[Authorize]
public class ProfileController : Controller
{
    private readonly IUsuarioRepository _repository;

    public ProfileController(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
            return RedirectToAction("Login", "Account");

        var user = await _repository.GetByIdAsync(userId);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var viewModel = new ProfileViewModel
        {
            Id = user.Id,
            NombreCompleto = user.NombreCompleto,
            Estado = user.Estado,
            Cargo = user.Cargo ?? "",
            Dependencia = user.Dependencia ?? "",
            TipoContratacion = user.TipoContratacion ?? "",
            FechaContratacion = user.FechaContratacion?.ToString("dd / MM / yyyy") ?? "",
            Nombres = user.Nombres,
            ApellidoPaterno = user.ApellidoPaterno,
            ApellidoMaterno = user.ApellidoMaterno,
            TipoDocumento = user.TipoDocumento,
            NumeroDocumento = user.NumeroDocumento,
            Sexo = user.Sexo ?? "",
            Nacionalidad = user.Nacionalidad ?? "",
            FechaNacimiento = user.FechaNacimiento?.ToString("dd / MM / yyyy") ?? "",
            CorreoInstitucional = user.CorreoInstitucional ?? "",
            CorreoSecundario = user.CorreoSecundario ?? "",
            TelefonoMovil = user.TelefonoMovil ?? ""
        };

        return View(viewModel);
    }

    /// <summary>
    /// Endpoint AJAX para extender la sesión del usuario.
    /// </summary>
    [HttpPost]
    public IActionResult ExtendSession()
    {
        return Json(new { success = true, message = "Sesión extendida correctamente." });
    }
}
