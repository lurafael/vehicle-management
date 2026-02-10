using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Application.Services.Interfaces;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Queries.Auth;

public class LoginQueryHandler(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher,
    IAuthService authService) : IRequestHandler<LoginQuery, LoginResponse>
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;
    private readonly IAuthService _authService = authService;

    public async Task<LoginResponse> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.ObterPorLoginAsync(request.Login);
        if (usuario is null)
        {
            throw new UnauthorizedException("Credenciais inválidas.");
        }

        var senhaValida = _passwordHasher.VerifyPassword(request.Senha, usuario.Senha);
        if (!senhaValida)
        {
            throw new UnauthorizedException("Credenciais inválidas.");
        }

        var token = _authService.GerarTokenJwt(usuario);

        return new LoginResponse
        {
            Token = token,
            ExpiresIn = 3600
        };
    }
}
