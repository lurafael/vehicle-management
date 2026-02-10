using Microsoft.EntityFrameworkCore;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;
using VehicleManagement.Infra.Data;

namespace VehicleManagement.Infra.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly AppDbContext _context;

    public VehicleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id)
    {
        return await _context.Vehicles.FirstOrDefaultAsync(vehicle => vehicle.Id == id);
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync()
    {
        return await _context.Vehicles
            .OrderByDescending(vehicle => vehicle.AddDate)
            .ToListAsync();
    }

    public async Task AddAsync(Vehicle vehicle)
    {
        await _context.Vehicles.AddAsync(vehicle);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Vehicle vehicle)
    {
        _context.Vehicles.Update(vehicle);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var existingVehicle = await _context.Vehicles.FirstOrDefaultAsync(vehicle => vehicle.Id == id);
        if (existingVehicle is null)
        {
            return;
        }

        _context.Vehicles.Remove(existingVehicle);
        await _context.SaveChangesAsync();
    }
}
