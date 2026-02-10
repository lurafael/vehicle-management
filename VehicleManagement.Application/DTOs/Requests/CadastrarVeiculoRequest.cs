namespace VehicleManagement.Application.DTOs.Requests;

public class CadastrarVeiculoRequest
{
    public string Descricao { get; set; } = string.Empty;
    public int Marca { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
}

