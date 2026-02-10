using VehicleManagement.Application.Queries.Auth;
using VehicleManagement.Application.Validators.Auth;

namespace VehicleManagement.UnitTests.Validators.Auth;

public class LoginQueryValidatorTests
{
    private readonly LoginQueryValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Login_Esta_Vazio()
    {
        var query = new LoginQuery
        {
            Login = string.Empty,
            Senha = "senha123"
        };

        var resultado = _validator.Validate(query);

        Assert.Contains(resultado.Errors, erro => erro.PropertyName == nameof(query.Login));
    }
}
