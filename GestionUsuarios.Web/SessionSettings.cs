namespace GestionUsuarios.Web;

/// <summary>
/// Tiempo de inactividad permitido antes de cerrar la sesión del usuario.
/// Único lugar donde se define este valor: lo usan la cookie de autenticación
/// (Program.cs, AccountController) y el aviso del lado del cliente (_Layout.cshtml + site.js).
/// </summary>
public static class SessionSettings
{
    public const int TimeoutMinutes = 20;
}
