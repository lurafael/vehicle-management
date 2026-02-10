namespace VehicleManagement.Application.Services.Interfaces;

public interface IVeiculoService
{
    Task<Domain.Entities.Veiculo> AdicionarAsync(string descricao, int marca, string modelo, decimal? valor);
    Task<Domain.Entities.Veiculo> AtualizarAsync(Guid id, string descricao, int marca, string modelo, decimal? valor);
    Task ExcluirAsync(Guid id);
    Task<Domain.Entities.Veiculo> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Domain.Entities.Veiculo>> ListarAsync();
}

