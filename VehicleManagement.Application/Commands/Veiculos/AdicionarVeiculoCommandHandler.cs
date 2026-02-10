using AutoMapper;
using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Commands.Veiculos;

public class AdicionarVeiculoCommandHandler(
    IVeiculoRepository veiculoRepository,
    IMapper mapper) : IRequestHandler<AdicionarVeiculoCommand, VeiculoResponse>
{
    private readonly IVeiculoRepository _veiculoRepository = veiculoRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<VeiculoResponse> Handle(AdicionarVeiculoCommand request, CancellationToken cancellationToken)
    {
        var veiculo = new Veiculo
        {
            Id = Guid.NewGuid(),
            Descricao = request.Descricao,
            Marca = (Marca)request.Marca,
            Modelo = request.Modelo,
            Valor = request.Valor,
            DataCriacao = DateTime.UtcNow
        };

        await _veiculoRepository.AdicionarAsync(veiculo);

        return _mapper.Map<VeiculoResponse>(veiculo);
    }
}
