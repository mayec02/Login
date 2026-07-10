namespace GestionUsuarios.Web.Models.ViewModels;

/// <summary>
/// Modelo de presentación del perfil de usuario. Contiene únicamente los datos
/// que la vista necesita mostrar, ya formateados para su visualización.
/// </summary>
public class ProfileViewModel
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;

    // Datos laborales (cabecera)
    public string Cargo { get; set; } = string.Empty;
    public string Dependencia { get; set; } = string.Empty;
    public string TipoContratacion { get; set; } = string.Empty;
    public string FechaContratacion { get; set; } = string.Empty;

    // Datos personales
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string TipoDocumento { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string Nacionalidad { get; set; } = string.Empty;
    public string FechaNacimiento { get; set; } = string.Empty;

    // Contacto
    public string CorreoInstitucional { get; set; } = string.Empty;
    public string CorreoSecundario { get; set; } = string.Empty;
    public string TelefonoMovil { get; set; } = string.Empty;
}
