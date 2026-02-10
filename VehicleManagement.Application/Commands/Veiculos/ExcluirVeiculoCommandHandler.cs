using MediatR;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Commands.Veiculos;

public class ExcluirVeiculoCommandHandler(
    IVeiculoRepository veiculoRepository) : IRequestHandler<ExcluirVeiculoCommand, Unit>
{
    private readonly IVeiculoRepository _veiculoRepository = veiculoRepository;

    public async Task<Unit> Handle(ExcluirVeiculoCommand request, CancellationToken cancellationToken)
    {
        var veiculo = await _veiculoRepository.ObterPorIdAsync(request.Id);
        if (veiculo is null)
        {
            throw new NotFoundException("Veículo não encontrado.");
        }

        await _veiculoRepository.RemoverAsync(request.Id);

        return Unit.Value;
    }
}
