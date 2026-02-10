using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Domain.Entities;

public class Veiculo
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public Marca Marca { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public decimal? Valor { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAlteracao { get; set; }
}


