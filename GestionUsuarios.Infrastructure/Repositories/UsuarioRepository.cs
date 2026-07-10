using GestionUsuarios.Core.Entities;
using GestionUsuarios.Core.Interfaces;
using GestionUsuarios.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionUsuarios.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de usuarios usando Entity Framework Core.
/// </summary>
public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        return await _context.Usuarios.FindAsync(id);
    }

    public async Task UpdateAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }
}
