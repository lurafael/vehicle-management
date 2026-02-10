namespace VehicleManagement.Application.DTOs.Responses;

public class VeiculoResponse
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
}

