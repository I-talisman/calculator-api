using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Calculator.Tests;

/// <summary>Тести HTTP-інтерфейсу: застосунок запускається в пам'яті, без мережі.</summary>
public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Theory]
    [InlineData("/api/add?a=2&b=3", 5)]
    [InlineData("/api/divide?a=10&b=4", 2.5)]
    [InlineData("/api/power?a=2&b=10", 1024)]
    [InlineData("/api/percent?a=200&b=15", 30)]
    [InlineData("/api/sqrt?a=16", 4)]
    [InlineData("/api/factorial?a=5", 120)]
    public async Task Operation_ReturnsResult(string url, double expected)
    {
        var json = await _client.GetFromJsonAsync<JsonElement>(url);

        Assert.Equal(expected, json.GetProperty("result").GetDouble());
    }

    [Theory]
    [InlineData("/api/divide?a=1&b=0", HttpStatusCode.BadRequest)]       // ділення на нуль
    [InlineData("/api/add?a=1", HttpStatusCode.BadRequest)]              // немає другого операнда
    [InlineData("/api/multiply?a=1e308&b=10", HttpStatusCode.BadRequest)] // переповнення double
    [InlineData("/api/factorial?a=2.5", HttpStatusCode.BadRequest)]      // не ціле число
    [InlineData("/api/unknown?a=1", HttpStatusCode.NotFound)]            // невідома операція
    public async Task InvalidRequest_ReturnsError(string url, HttpStatusCode expected)
    {
        var response = await _client.GetAsync(url);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(expected, response.StatusCode);
        Assert.DoesNotContain("Parameter", json.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Root_DescribesService()
    {
        var json = await _client.GetFromJsonAsync<JsonElement>("/");

        Assert.Equal("calculator-api", json.GetProperty("service").GetString());
        Assert.Contains("percent", json.GetProperty("operations").EnumerateArray().Select(x => x.GetString()));
        Assert.Contains("a=10&b=4", await _client.GetStringAsync("/"));
    }

    [Fact]
    public async Task HealthCheck_ReturnsOk()
    {
        var response = await _client.GetAsync("/healthz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
