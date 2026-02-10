using AutoMapper;
using Moq;
using VehicleManagement.Application.Commands.Veiculos;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.UnitTests.Handlers.Veiculos;

public class AdicionarVeiculoCommandHandlerTests
{
    [Fact]
    public async Task Deve_Retornar_Sucesso_Em_Fluxo_Valido()
    {
        var veiculoRepositoryMock = new Mock<IVeiculoRepository>();
        var mapperMock = new Mock<IMapper>();
        Veiculo? veiculoAdicionado = null;
        var command = new AdicionarVeiculoCommand
        {
            Descricao = "SUV",
            Marca = (int)Marca.Toyota,
            Modelo = "Corolla Cross",
            Valor = 160000m
        };

        veiculoRepositoryMock
            .Setup(repository => repository.AdicionarAsync(It.IsAny<Veiculo>()))
            .Callback<Veiculo>(veiculo => veiculoAdicionado = veiculo)
            .Returns(Task.CompletedTask);

        mapperMock
            .Setup(mapper => mapper.Map<VeiculoResponse>(It.IsAny<Veiculo>()))
            .Returns<Veiculo>(veiculo => new VeiculoResponse
            {
                Id = veiculo.Id,
                Descricao = veiculo.Descricao,
                Marca = veiculo.Marca.ToString(),
                Modelo = veiculo.Modelo,
                Valor = veiculo.Valor
            });

        var handler = new AdicionarVeiculoCommandHandler(veiculoRepositoryMock.Object, mapperMock.Object);

        var response = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(veiculoAdicionado);
        Assert.Equal(command.Descricao, veiculoAdicionado!.Descricao);
        Assert.Equal((Marca)command.Marca, veiculoAdicionado.Marca);
        Assert.Equal(command.Modelo, veiculoAdicionado.Modelo);
        Assert.Equal(command.Valor, veiculoAdicionado.Valor);
        Assert.NotEqual(Guid.Empty, veiculoAdicionado.Id);

        Assert.Equal(command.Descricao, response.Descricao);
        Assert.Equal(nameof(Marca.Toyota), response.Marca);
        Assert.Equal(command.Modelo, response.Modelo);
        Assert.Equal(command.Valor, response.Valor);
    }
}
