using AutoMapper;
using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Application.Services.Interfaces;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Commands.Usuarios;

public class AdicionarUsuarioCommandHandler(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher,
    IMapper mapper) : IRequestHandler<AdicionarUsuarioCommand, UsuarioResponse>
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;
    private readonly IMapper _mapper = mapper;

    public async Task<UsuarioResponse> Handle(AdicionarUsuarioCommand request, CancellationToken cancellationToken)
    {
        if (await _usuarioRepository.LoginJaExisteAsync(request.Login))
        {
            throw new BusinessException("Ja existe um usuario com este login.");
        }

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Login = request.Login,
            Senha = _passwordHasher.HashPassword(request.Senha),
            DataCriacao = DateTime.UtcNow
        };

        await _usuarioRepository.AdicionarAsync(usuario);

        return _mapper.Map<UsuarioResponse>(usuario);
    }
}
