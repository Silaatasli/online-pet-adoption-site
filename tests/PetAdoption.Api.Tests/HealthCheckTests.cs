using System.Net;

namespace PetAdoption.Api.Tests;

public class HealthCheckTests : IClassFixture<PetAdoptionApiFactory>
{
    private readonly HttpClient _client;

    public HealthCheckTests(PetAdoptionApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_endpoint_returns_healthy()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
