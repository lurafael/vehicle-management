using AutoMapper;
using Moq;
using VehicleManagement.Application.Commands.Veiculos;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Enums;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.UnitTests.Handlers.Veiculos;

public class AtualizarVeiculoCommandHandlerTests
{
    [Fact]
    public async Task Deve_Retornar_NotFound_Quando_Veiculo_Nao_Existe()
    {
        var veiculoRepositoryMock = new Mock<IVeiculoRepository>();
        var mapperMock = new Mock<IMapper>();
        var command = new AtualizarVeiculoCommand
        {
            Id = Guid.NewGuid(),
            Descricao = "Descricao",
            Marca = (int)Marca.Ford,
            Modelo = "Modelo",
            Valor = 100m
        };

        veiculoRepositoryMock
            .Setup(repository => repository.ObterPorIdAsync(command.Id))
            .ReturnsAsync((Veiculo?)null);

        var handler = new AtualizarVeiculoCommandHandler(veiculoRepositoryMock.Object, mapperMock.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));
        veiculoRepositoryMock.Verify(repository => repository.AtualizarAsync(It.IsAny<Veiculo>()), Times.Never);
    }
}
