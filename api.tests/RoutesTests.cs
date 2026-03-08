using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Api.Tests;

public class RoutesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public RoutesTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetRoot_RendersHomePage()
    {
        var response = await _client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());

        var payload = await response.Content.ReadAsStringAsync();
        Assert.Contains("Codex Docker Demo API", payload);
        Assert.Contains("Status", payload);
        Assert.Contains("running", payload);
        Assert.Contains("Time (UTC)", payload);
    }

    [Fact]
    public async Task GetHealth_RendersHealthPage()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());

        var payload = await response.Content.ReadAsStringAsync();
        Assert.Contains("Service Health", payload);
        Assert.Contains("healthy", payload);
        Assert.Contains("true", payload);
        Assert.Contains("Time (UTC)", payload);
    }
}
