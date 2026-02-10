using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Infra.Data;

public static class DataSeeder
{
    public static void SeedData(AppDbContext context)
    {
        var adminExists = context.Usuarios.Any(user => user.Login == "admin");
        if (adminExists)
        {
            return;
        }

        var admin = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = "Administrador",
            Login = "admin",
            Senha = BCrypt.Net.BCrypt.HashPassword("admin123"),
            DataCriacao = DateTime.UtcNow,
            DataAlteracao = null
        };

        context.Usuarios.Add(admin);
        context.SaveChanges();
    }
}


