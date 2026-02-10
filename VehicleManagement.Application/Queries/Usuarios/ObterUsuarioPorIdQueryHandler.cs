using AutoMapper;
using MediatR;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Exceptions;
using VehicleManagement.Domain.Repositories;

namespace VehicleManagement.Application.Queries.Usuarios;

public class ObterUsuarioPorIdQueryHandler(
    IUsuarioRepository usuarioRepository,
    IMapper mapper) : IRequestHandler<ObterUsuarioPorIdQuery, UsuarioResponse>
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<UsuarioResponse> Handle(ObterUsuarioPorIdQuery request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(request.Id);
        if (usuario is null)
        {
            throw new NotFoundException("Usuario nao encontrado.");
        }

        return _mapper.Map<UsuarioResponse>(usuario);
    }
}
