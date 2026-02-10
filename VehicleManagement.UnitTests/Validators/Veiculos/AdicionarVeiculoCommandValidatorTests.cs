using VehicleManagement.Application.Commands.Veiculos;
using VehicleManagement.Application.Validators.Veiculos;

namespace VehicleManagement.UnitTests.Validators.Veiculos;

public class AdicionarVeiculoCommandValidatorTests
{
    private readonly AdicionarVeiculoCommandValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Marca_E_Invalida()
    {
        var command = CriarCommandValido();
        command.Marca = 999;

        var resultado = _validator.Validate(command);

        Assert.Contains(resultado.Errors, erro => erro.PropertyName == nameof(command.Marca));
    }

    private static AdicionarVeiculoCommand CriarCommandValido()
    {
        return new AdicionarVeiculoCommand
        {
            Descricao = "Sedan compacto",
            Marca = 1,
            Modelo = "Argo",
            Valor = 50000m
        };
    }
}
