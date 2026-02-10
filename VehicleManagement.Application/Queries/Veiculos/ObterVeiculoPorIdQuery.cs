using MediatR;
using VehicleManagement.Application.DTOs.Responses;

namespace VehicleManagement.Application.Queries.Veiculos;

public class ObterVeiculoPorIdQuery : IRequest<VeiculoResponse>
{
    public Guid Id { get; set; }
}
