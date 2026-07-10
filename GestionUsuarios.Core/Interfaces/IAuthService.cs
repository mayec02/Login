namespace GestionUsuarios.Core.Interfaces;

/// <summary>
/// Servicio de autenticación y control de acceso.
/// </summary>
public interface IAuthService
{
    Task<AuthResult> ValidateCredentialsAsync(string nombreUsuario, string contrasena);
    Task<bool> ActivateAccountAsync(int userId);
    Task<bool> IsAccountBlockedAsync(string nombreUsuario);
}

/// <summary>
/// Resultado de un intento de autenticación.
/// </summary>
public class AuthResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int? UserId { get; set; }
    public bool IsBlocked { get; set; }
    public bool NeedsActivation { get; set; }
    public int FailedAttempts { get; set; }

    /// <summary>Indica si el nombre de usuario ingresado no existe (para resaltar ese campo en el formulario).</summary>
    public bool InvalidUsername { get; set; }

    /// <summary>Indica si la contraseña ingresada es incorrecta (para resaltar ese campo en el formulario).</summary>
    public bool InvalidPassword { get; set; }

    /// <summary>Intentos restantes antes del bloqueo de cuenta (solo tiene sentido cuando InvalidPassword es true).</summary>
    public int RemainingAttempts { get; set; }
}
