using Moq;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Application.Queries.Auth;
using VehicleManagement.Application.Services.Interfaces;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.UnitTests.Handlers.Auth;

public class LoginQueryHandlerTests
{
    [Fact]
    public async Task Deve_Retornar_Nao_Autorizado_Quando_Senha_Invalida()
    {
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var authServiceMock = new Mock<IAuthService>();
        var query = new LoginQuery
        {
            Login = "usuario.teste",
            Senha = "senha-errada"
        };
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = "Usuario Teste",
            Login = query.Login,
            Senha = "senha-hash"
        };

        usuarioRepositoryMock
            .Setup(repository => repository.ObterPorLoginAsync(query.Login))
            .ReturnsAsync(usuario);

        passwordHasherMock
            .Setup(hasher => hasher.VerifyPassword(query.Senha, usuario.Senha))
            .Returns(false);

        var handler = new LoginQueryHandler(
            usuarioRepositoryMock.Object,
            passwordHasherMock.Object,
            authServiceMock.Object);

        await Assert.ThrowsAsync<UnauthorizedException>(() => handler.Handle(query, CancellationToken.None));

        authServiceMock.Verify(authService => authService.GerarTokenJwt(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task Deve_Retornar_Token_Quando_Credenciais_Sao_Validas()
    {
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var authServiceMock = new Mock<IAuthService>();
        var query = new LoginQuery
        {
            Login = "usuario.teste",
            Senha = "senha123"
        };
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = "Usuario Teste",
            Login = query.Login,
            Senha = "senha-hash"
        };

        usuarioRepositoryMock
            .Setup(repository => repository.ObterPorLoginAsync(query.Login))
            .ReturnsAsync(usuario);

        passwordHasherMock
            .Setup(hasher => hasher.VerifyPassword(query.Senha, usuario.Senha))
            .Returns(true);

        authServiceMock
            .Setup(authService => authService.GerarTokenJwt(usuario))
            .Returns("token-jwt");

        var handler = new LoginQueryHandler(
            usuarioRepositoryMock.Object,
            passwordHasherMock.Object,
            authServiceMock.Object);

        var response = await handler.Handle(query, CancellationToken.None);

        Assert.Equal("token-jwt", response.Token);
        Assert.Equal(3600, response.ExpiresIn);
        authServiceMock.Verify(authService => authService.GerarTokenJwt(usuario), Times.Once);
    }
}
