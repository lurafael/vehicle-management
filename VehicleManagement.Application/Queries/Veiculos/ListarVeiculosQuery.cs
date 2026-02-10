using MediatR;
using VehicleManagement.Application.DTOs.Responses;

namespace VehicleManagement.Application.Queries.Veiculos;

public class ListarVeiculosQuery : IRequest<IEnumerable<VeiculoResponse>>
{
}
