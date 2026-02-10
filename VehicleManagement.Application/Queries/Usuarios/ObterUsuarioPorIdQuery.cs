using MediatR;
using VehicleManagement.Application.DTOs.Responses;

namespace VehicleManagement.Application.Queries.Usuarios;

public class ObterUsuarioPorIdQuery : IRequest<UsuarioResponse>
{
    public Guid Id { get; set; }
}
