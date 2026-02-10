using VehicleManagement.Domain.Enums;

namespace VehicleManagement.Domain.Entities;

public class Vehicle
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public Brand Brand { get; set; }
    public string Model { get; set; } = string.Empty;
    public string? Optionals { get; set; }
    public decimal? Price { get; set; }
    public DateTime AddDate { get; set; }
    public DateTime? AlterDate { get; set; }
}
