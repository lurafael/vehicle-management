using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Domain.Repositories;

public interface IVeiculoRepository
{
    Task<Veiculo?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Veiculo>> ListarAsync();
    Task AdicionarAsync(Veiculo vehicle);
    Task AtualizarAsync(Veiculo vehicle);
    Task RemoverAsync(Guid id);
}

