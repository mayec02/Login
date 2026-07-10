namespace GestionUsuarios.Infrastructure.Services;

/// <summary>
/// Configuración del servidor SMTP. Los valores de host/puerto tienen defaults seguros
/// en appsettings.json; el correo y la contraseña del remitente se completan en
/// appsettings.Local.json (no versionado - ver appsettings.Local.json.example).
/// </summary>
public class EmailSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string SenderName { get; set; } = "Gestión de Usuarios - CEPLAN";
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderPassword { get; set; } = string.Empty;
}
