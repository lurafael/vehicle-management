using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands.Usuarios;
using VehicleManagement.Application.DTOs.Requests;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Queries.Usuarios;

namespace VehicleManagement.WebApi.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Post([FromBody] CadastrarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var command = new AdicionarUsuarioCommand
        {
            Nome = request.Nome,
            Login = request.Login,
            Senha = request.Senha
        };

        var response = await sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioResponse>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new ObterUsuarioPorIdQuery
        {
            Id = id
        };

        var response = await sender.Send(query, cancellationToken);

        return Ok(response);
    }
}
