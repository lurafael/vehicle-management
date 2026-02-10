using MediatR;

namespace VehicleManagement.Application.Commands.Veiculos;

public class ExcluirVeiculoCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
}
