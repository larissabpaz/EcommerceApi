using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EcommerceApi.UnitTests.Integration;

public class RateLimitingTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_QuandoExcederLimiteDeTentativas_DeveRetornar429TooManyRequests()
    {
        var payload = new { email = "teste@email.com", password = "SenhaErrada123" };
        HttpStatusCode lastStatus = HttpStatusCode.OK;

        // Dispara 6 requisições seguidas (o limite configurado na auth-policy é 5/minuto)
        for (int i = 0; i < 6; i++)
        {
            var response = await _client.PostAsJsonAsync("/api/Auth/login", payload);
            lastStatus = response.StatusCode;
        }

        // A 6ª tentativa deve ser bloqueada com 429 Too Many Requests
        Assert.Equal(HttpStatusCode.TooManyRequests, lastStatus);
    }
}
