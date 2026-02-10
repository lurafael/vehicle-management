using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Domain.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorIdAsync(Guid id);
    Task<Usuario?> ObterPorLoginAsync(string login);
    Task<bool> LoginJaExisteAsync(string login);
    Task AdicionarAsync(Usuario user);
    Task AtualizarAsync(Usuario user);
    Task RemoverAsync(Guid id);
}

