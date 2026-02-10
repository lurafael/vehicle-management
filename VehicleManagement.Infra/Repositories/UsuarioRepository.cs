using Microsoft.EntityFrameworkCore;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;
using VehicleManagement.Infra.Data;

namespace VehicleManagement.Infra.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterPorIdAsync(Guid id)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id);
    }

    public async Task<Usuario?> ObterPorLoginAsync(string login)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Login == login);
    }

    public async Task<bool> LoginJaExisteAsync(string login)
    {
        return await _context.Usuarios.AnyAsync(usuario => usuario.Login == login);
    }

    public async Task AdicionarAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Guid id)
    {
        var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id);
        if (usuarioExistente is null)
        {
            return;
        }

        _context.Usuarios.Remove(usuarioExistente);
        await _context.SaveChangesAsync();
    }
}

