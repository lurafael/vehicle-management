using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Application.Services.Interfaces;

public interface IAuthService
{
    string GerarTokenJwt(Usuario usuario);
}

