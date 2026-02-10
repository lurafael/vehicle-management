using AutoMapper;
using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Queries.Veiculos;

public class ObterVeiculoPorIdQueryHandler(
    IVeiculoRepository veiculoRepository,
    IMapper mapper) : IRequestHandler<ObterVeiculoPorIdQuery, VeiculoResponse>
{
    private readonly IVeiculoRepository _veiculoRepository = veiculoRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<VeiculoResponse> Handle(ObterVeiculoPorIdQuery request, CancellationToken cancellationToken)
    {
        var veiculo = await _veiculoRepository.ObterPorIdAsync(request.Id);
        if (veiculo is null)
        {
            throw new NotFoundException("Veículo não encontrado.");
        }

        return _mapper.Map<VeiculoResponse>(veiculo);
    }
}
