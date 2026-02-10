using VehicleManagement.Application.Exceptions;
using VehicleManagement.Application.Services.Interfaces;
using VehicleManagement.Domain.Entities;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Services;

public class UsuarioService(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher) : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;

    public async Task<Usuario> AdicionarAsync(string nome, string login, string senha)
    {
        if (await _usuarioRepository.LoginJaExisteAsync(login))
        {
            throw new BusinessException("Já existe um usuário com este login.");
        }

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = nome,
            Login = login,
            Senha = _passwordHasher.HashPassword(senha),
            DataCriacao = DateTime.UtcNow
        };

        await _usuarioRepository.AdicionarAsync(usuario);
        return usuario;
    }

    public async Task<Usuario> ObterPorIdAsync(Guid id)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(id);
        if (usuario is null)
        {
            throw new NotFoundException("Usuário não encontrado.");
        }

        return usuario;
    }

    public async Task<Usuario> AutenticarAsync(string login, string senha)
    {
        var usuario = await _usuarioRepository.ObterPorLoginAsync(login);
        if (usuario is null)
        {
            throw new UnauthorizedException("Credenciais inválidas.");
        }

        var senhaValida = _passwordHasher.VerifyPassword(senha, usuario.Senha);
        if (!senhaValida)
        {
            throw new UnauthorizedException("Credenciais inválidas.");
        }

        return usuario;
    }
}
