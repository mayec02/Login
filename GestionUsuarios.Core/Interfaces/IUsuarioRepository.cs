using GestionUsuarios.Core.Entities;

namespace GestionUsuarios.Core.Interfaces;

/// <summary>
/// Repositorio para acceso a datos de usuarios.
/// </summary>
public interface IUsuarioRepository
{
    Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario);
    Task<Usuario?> GetByIdAsync(int id);
    Task UpdateAsync(Usuario usuario);
}
