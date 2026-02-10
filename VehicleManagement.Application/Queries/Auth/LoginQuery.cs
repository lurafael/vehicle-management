using MediatR;
using VehicleManagement.Application.DTOs.Responses;

namespace VehicleManagement.Application.Queries.Auth;

public class LoginQuery : IRequest<LoginResponse>
{
    public string Login { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
