using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class PriceTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PriceTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Discount_of_15_percent_on_200_gives_170()
    {
        var response = await _client.GetAsync("/price?price=200&percent=15");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(170m, json.RootElement.GetProperty("finalPrice").GetDecimal());
    }

    [Theory]
    [InlineData("price=100&percent=110")]
    [InlineData("price=-5&percent=10")]
    public async Task Out_of_range_values_return_400(string query)
    {
        var response = await _client.GetAsync("/price?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Comma_decimal_is_rejected_not_read_as_thousands()
    {
        var response = await _client.GetAsync("/price?price=99,90&percent=10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
