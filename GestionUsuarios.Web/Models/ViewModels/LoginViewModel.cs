using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Web.Models.ViewModels;

public class LoginViewModel
{
    /// <summary>Tipo de documento seleccionado en el toggle (DNI / CE). Decorativo/extensible.</summary>
    [Display(Name = "Tipo de documento")]
    public string TipoDocumento { get; set; } = "DNI";

    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Recordar credenciales")]
    public bool RecordarCredenciales { get; set; }

    /// <summary>Mensaje de error global devuelto por el servicio de autenticación.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Número de intentos fallidos acumulados (control de bloqueo).</summary>
    public int FailedAttempts { get; set; }

    /// <summary>El usuario ingresado no existe (resalta el campo Usuario en rojo).</summary>
    public bool InvalidUsername { get; set; }

    /// <summary>La contraseña ingresada es incorrecta (resalta el campo Contraseña en rojo).</summary>
    public bool InvalidPassword { get; set; }

    /// <summary>Intentos restantes antes del bloqueo de cuenta.</summary>
    public int RemainingAttempts { get; set; }
}
