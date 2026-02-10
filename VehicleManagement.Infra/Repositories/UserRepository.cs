using Microsoft.EntityFrameworkCore;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;
using VehicleManagement.Infra.Data;

namespace VehicleManagement.Infra.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<User?> GetByLoginAsync(string login)
    {
        return await _context.Users.FirstOrDefaultAsync(user => user.Login == login);
    }

    public async Task<bool> LoginExistsAsync(string login)
    {
        return await _context.Users.AnyAsync(user => user.Login == login);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(user => user.Id == id);
        if (existingUser is null)
        {
            return;
        }

        _context.Users.Remove(existingUser);
        await _context.SaveChangesAsync();
    }
}
