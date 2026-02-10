using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands.Veiculos;
using VehicleManagement.Application.DTOs.Requests;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Queries.Veiculos;

namespace VehicleManagement.WebApi.Controllers;

[ApiController]
[Route("api/veiculos")]
[Authorize]
public class VeiculosController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(VeiculoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<VeiculoResponse>> Post([FromBody] CadastrarVeiculoRequest request, CancellationToken cancellationToken)
    {
        var command = new AdicionarVeiculoCommand
        {
            Descricao = request.Descricao,
            Marca = request.Marca,
            Modelo = request.Modelo,
            Valor = request.Valor
        };

        var response = await sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoResponse>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new ObterVeiculoPorIdQuery
        {
            Id = id
        };

        var response = await sender.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VeiculoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<VeiculoResponse>>> Get(CancellationToken cancellationToken)
    {
        var query = new ListarVeiculosQuery();
        var response = await sender.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoResponse>> Put([FromRoute] Guid id, [FromBody] AtualizarVeiculoRequest request, CancellationToken cancellationToken)
    {
        var command = new AtualizarVeiculoCommand
        {
            Id = id,
            Descricao = request.Descricao,
            Marca = request.Marca,
            Modelo = request.Modelo,
            Valor = request.Valor
        };

        var response = await sender.Send(command, cancellationToken);

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new ExcluirVeiculoCommand
        {
            Id = id
        };

        await sender.Send(command, cancellationToken);

        return NoContent();
    }
}
