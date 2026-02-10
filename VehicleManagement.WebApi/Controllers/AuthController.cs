using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.DTOs.Requests;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Application.Queries.Auth;

namespace VehicleManagement.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var query = new LoginQuery
        {
            Login = request.Login,
            Senha = request.Senha
        };

        var response = await sender.Send(query, cancellationToken);

        return Ok(response);
    }
}
