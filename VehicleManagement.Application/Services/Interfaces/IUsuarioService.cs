namespace VehicleManagement.Application.Services.Interfaces;

public interface IUsuarioService
{
    Task<Domain.Entities.Usuario> AdicionarAsync(string nome, string login, string senha);
    Task<Domain.Entities.Usuario> ObterPorIdAsync(Guid id);
    Task<Domain.Entities.Usuario> AutenticarAsync(string login, string senha);
}

