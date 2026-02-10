using VehicleManagement.Application.Exceptions;
using VehicleManagement.Application.Services.Interfaces;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Services;

public class VeiculoService(IVeiculoRepository veiculoRepository) : IVeiculoService
{
    private readonly IVeiculoRepository _veiculoRepository = veiculoRepository;

    public async Task<Veiculo> AdicionarAsync(string descricao, int marca, string modelo, decimal? valor)
    {
        var veiculo = new Veiculo
        {
            Id = Guid.NewGuid(),
            Descricao = descricao,
            Marca = (Marca)marca,
            Modelo = modelo,
            Valor = valor,
            DataCriacao = DateTime.UtcNow
        };

        await _veiculoRepository.AdicionarAsync(veiculo);
        return veiculo;
    }

    public async Task<Veiculo> AtualizarAsync(Guid id, string descricao, int marca, string modelo, decimal? valor)
    {
        var veiculo = await _veiculoRepository.ObterPorIdAsync(id);
        if (veiculo is null)
        {
            throw new NotFoundException("Veiculo nao encontrado.");
        }

        veiculo.Descricao = descricao;
        veiculo.Marca = (Marca)marca;
        veiculo.Modelo = modelo;
        veiculo.Valor = valor;
        veiculo.DataAlteracao = DateTime.UtcNow;

        await _veiculoRepository.AtualizarAsync(veiculo);
        return veiculo;
    }

    public async Task ExcluirAsync(Guid id)
    {
        var veiculo = await _veiculoRepository.ObterPorIdAsync(id);
        if (veiculo is null)
        {
            throw new NotFoundException("Veiculo nao encontrado.");
        }

        await _veiculoRepository.RemoverAsync(id);
    }

    public async Task<Veiculo> ObterPorIdAsync(Guid id)
    {
        var veiculo = await _veiculoRepository.ObterPorIdAsync(id);
        if (veiculo is null)
        {
            throw new NotFoundException("Veículo não encontrado.");
        }

        return veiculo;
    }

    public Task<IEnumerable<Veiculo>> ListarAsync()
    {
        return _veiculoRepository.ListarAsync();
    }
}
