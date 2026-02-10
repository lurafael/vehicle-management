using MediatR;
using VehicleManagement.Application.DTOs.Responses;

namespace VehicleManagement.Application.Commands.Usuarios;

public class AdicionarUsuarioCommand : IRequest<UsuarioResponse>
{
    public string Nome { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
