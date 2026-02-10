using AutoMapper;
using Moq;
using VehicleManagement.Application.Commands.Usuarios;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Application.Services.Interfaces;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.UnitTests.Handlers.Usuarios;

public class AdicionarUsuarioCommandHandlerTests
{
    [Fact]
    public async Task Deve_Retornar_Erro_De_Negocio_Quando_Login_Ja_Existe()
    {
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var mapperMock = new Mock<IMapper>();
        var command = CriarCommandValido();

        usuarioRepositoryMock
            .Setup(repository => repository.LoginJaExisteAsync(command.Login))
            .ReturnsAsync(true);

        var handler = new AdicionarUsuarioCommandHandler(
            usuarioRepositoryMock.Object,
            passwordHasherMock.Object,
            mapperMock.Object);

        await Assert.ThrowsAsync<BusinessException>(() => handler.Handle(command, CancellationToken.None));

        usuarioRepositoryMock.Verify(repository => repository.AdicionarAsync(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task Deve_Criar_Usuario_Com_Senha_Hash()
    {
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var mapperMock = new Mock<IMapper>();
        var command = CriarCommandValido();
        Usuario? usuarioAdicionado = null;

        usuarioRepositoryMock
            .Setup(repository => repository.LoginJaExisteAsync(command.Login))
            .ReturnsAsync(false);

        passwordHasherMock
            .Setup(hasher => hasher.HashPassword(command.Senha))
            .Returns("senha-hash");

        usuarioRepositoryMock
            .Setup(repository => repository.AdicionarAsync(It.IsAny<Usuario>()))
            .Callback<Usuario>(usuario => usuarioAdicionado = usuario)
            .Returns(Task.CompletedTask);

        mapperMock
            .Setup(mapper => mapper.Map<UsuarioResponse>(It.IsAny<Usuario>()))
            .Returns<Usuario>(usuario => new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Login = usuario.Login
            });

        var handler = new AdicionarUsuarioCommandHandler(
            usuarioRepositoryMock.Object,
            passwordHasherMock.Object,
            mapperMock.Object);

        var response = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(usuarioAdicionado);
        Assert.Equal("senha-hash", usuarioAdicionado!.Senha);
        Assert.Equal(command.Nome, usuarioAdicionado.Nome);
        Assert.Equal(command.Login, usuarioAdicionado.Login);
        Assert.NotEqual(Guid.Empty, usuarioAdicionado.Id);

        Assert.Equal(command.Nome, response.Nome);
        Assert.Equal(command.Login, response.Login);

        usuarioRepositoryMock.Verify(repository => repository.AdicionarAsync(It.IsAny<Usuario>()), Times.Once);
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
