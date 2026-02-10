using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VehicleManagement.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task Post_Usuarios_Deve_Retornar_Created_Quando_Valido()
    {
        var login = $"usuario.{Guid.NewGuid():N}";
        var request = new
        {
            nome = "Usuario Integracao",
            login,
            senha = "senha123"
        };

        var response = await _client.PostAsJsonAsync("/api/usuarios", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_Usuarios_Deve_Retornar_Conflict_Quando_Login_Duplicado()
    {
        var login = $"duplicado.{Guid.NewGuid():N}";
        var request = new
        {
            nome = "Usuario Duplicado",
            login,
            senha = "senha123"
        };

        var firstResponse = await _client.PostAsJsonAsync("/api/usuarios", request);
        var secondResponse = await _client.PostAsJsonAsync("/api/usuarios", request);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task Post_Usuarios_Deve_Retornar_BadRequest_Quando_Invalido()
    {
        var request = new
        {
            nome = "ab",
            login = "xy",
            senha = "12345"
        };

        var response = await _client.PostAsJsonAsync("/api/usuarios", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_Auth_Login_Deve_Retornar_Ok_Com_Token_Quando_Valido()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            login = "admin",
            senha = "admin123"
        });

        var payload = await response.Content.ReadFromJsonAsync<LoginResponseContract>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload!.Token));
    }

    [Fact]
    public async Task Post_Auth_Login_Deve_Retornar_Unauthorized_Quando_Invalido()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            login = "admin",
            senha = "senha-errada"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Veiculos_Deve_Retornar_Unauthorized_Sem_Token()
    {
        var response = await _client.GetAsync("/api/veiculos");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Veiculos_Com_Token_Deve_Retornar_Created_E_NotFound_Em_Id_Inexistente()
    {
        var token = await ObterTokenAdminAsync();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createResponse = await _client.PostAsJsonAsync("/api/veiculos", new
        {
            descricao = "Veiculo Integracao",
            marca = 1,
            modelo = "Mobi",
            valor = 65000m
        });

        var notFoundResponse = await _client.GetAsync($"/api/veiculos/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notFoundResponse.StatusCode);
    }

    [Fact]
    public async Task Post_Veiculos_Deve_Retornar_BadRequest_Quando_Invalido()
    {
        var token = await ObterTokenAdminAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new
        {
            descricao = "",
            marca = 999,
            modelo = "",
            valor = -1m
        };

        var response = await _client.PostAsJsonAsync("/api/veiculos", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<string> ObterTokenAdminAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            login = "admin",
            senha = "admin123"
        });

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<LoginResponseContract>();

        return payload!.Token;
    }

    private sealed class LoginResponseContract
    {
        public string Token { get; set; } = string.Empty;
    }
}
