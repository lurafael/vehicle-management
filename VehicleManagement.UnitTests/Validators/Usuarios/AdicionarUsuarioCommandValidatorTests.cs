using VehicleManagement.Application.Commands.Usuarios;
using VehicleManagement.Application.Validators.Usuarios;

namespace VehicleManagement.UnitTests.Validators.Usuarios;

public class AdicionarUsuarioCommandValidatorTests
{
    private readonly AdicionarUsuarioCommandValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Senha_Menor_Que_Seis()
    {
        var command = CriarCommandValido();
        command.Senha = "12345";

        var resultado = _validator.Validate(command);

        Assert.Contains(resultado.Errors, erro => erro.PropertyName == nameof(command.Senha));
    }

    private static AdicionarUsuarioCommand CriarCommandValido()
    {
        return new AdicionarUsuarioCommand
        {
            Nome = "Usuario Teste",
            Login = "usuario.teste",
            Senha = "senha123"
        };
    }
}
