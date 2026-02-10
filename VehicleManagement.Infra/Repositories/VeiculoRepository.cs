using Microsoft.EntityFrameworkCore;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;
using VehicleManagement.Infra.Data;

namespace VehicleManagement.Infra.Repositories;

public class VeiculoRepository : IVeiculoRepository
{
    private readonly AppDbContext _context;

    public VeiculoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Veiculo?> ObterPorIdAsync(Guid id)
    {
        return await _context.Veiculos.FirstOrDefaultAsync(veiculo => veiculo.Id == id);
    }

    public async Task<IEnumerable<Veiculo>> ListarAsync()
    {
        return await _context.Veiculos
            .OrderByDescending(veiculo => veiculo.DataCriacao)
            .ToListAsync();
    }

    public async Task AdicionarAsync(Veiculo veiculo)
    {
        await _context.Veiculos.AddAsync(veiculo);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Veiculo veiculo)
    {
        _context.Veiculos.Update(veiculo);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Guid id)
    {
        var veiculoExistente = await _context.Veiculos.FirstOrDefaultAsync(veiculo => veiculo.Id == id);
        if (veiculoExistente is null)
        {
            return;
        }

        _context.Veiculos.Remove(veiculoExistente);
        await _context.SaveChangesAsync();
    }
}


