using AutoMapper;
using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Commands.Veiculos;

public class AtualizarVeiculoCommandHandler(
    IVeiculoRepository veiculoRepository,
    IMapper mapper) : IRequestHandler<AtualizarVeiculoCommand, VeiculoResponse>
{
    private readonly IVeiculoRepository _veiculoRepository = veiculoRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<VeiculoResponse> Handle(AtualizarVeiculoCommand request, CancellationToken cancellationToken)
    {
        var veiculo = await _veiculoRepository.ObterPorIdAsync(request.Id);
        if (veiculo is null)
        {
            throw new NotFoundException("Veiculo nao encontrado.");
        }

        veiculo.Descricao = request.Descricao;
        veiculo.Marca = (Marca)request.Marca;
        veiculo.Modelo = request.Modelo;
        veiculo.Valor = request.Valor;
        veiculo.DataAlteracao = DateTime.UtcNow;

        await _veiculoRepository.AtualizarAsync(veiculo);

        return _mapper.Map<VeiculoResponse>(veiculo);
    }
}
