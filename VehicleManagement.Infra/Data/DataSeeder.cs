using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Infra.Data;

public static class DataSeeder
{
    public static void SeedData(AppDbContext context)
    {
        var adminExists = context.Users.Any(user => user.Login == "admin");
        if (adminExists)
        {
            return;
        }

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Name = "Administrador",
            Login = "admin",
            Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
            AddDate = DateTime.UtcNow,
            AlterDate = null
        };

        context.Users.Add(admin);
        context.SaveChanges();
    }
}
