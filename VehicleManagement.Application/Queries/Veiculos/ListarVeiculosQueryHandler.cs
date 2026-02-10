using AutoMapper;
using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Queries.Veiculos;

public class ListarVeiculosQueryHandler(
    IVeiculoRepository veiculoRepository,
    IMapper mapper) : IRequestHandler<ListarVeiculosQuery, IEnumerable<VeiculoResponse>>
{
    private readonly IVeiculoRepository _veiculoRepository = veiculoRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<IEnumerable<VeiculoResponse>> Handle(ListarVeiculosQuery request, CancellationToken cancellationToken)
    {
        var veiculos = await _veiculoRepository.ListarAsync();
        var veiculosOrdenados = veiculos.OrderByDescending(veiculo => veiculo.DataCriacao);

        return _mapper.Map<IEnumerable<VeiculoResponse>>(veiculosOrdenados);
    }
}
