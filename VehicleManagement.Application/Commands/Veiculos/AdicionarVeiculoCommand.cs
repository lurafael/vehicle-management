using MediatR;
using VehicleManagement.Application.DTOs.Responses;

namespace VehicleManagement.Application.Commands.Veiculos;

public class AdicionarVeiculoCommand : IRequest<VeiculoResponse>
{
    public string Descricao { get; set; } = string.Empty;
    public int Marca { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
}
