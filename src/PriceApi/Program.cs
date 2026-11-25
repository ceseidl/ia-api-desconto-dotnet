using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET /price?price=100&percent=15
app.MapGet("/price", (string price, string percent) =>
{
    const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

    if (!decimal.TryParse(price, style, CultureInfo.InvariantCulture, out var priceValue) ||
        !decimal.TryParse(percent, style, CultureInfo.InvariantCulture, out var percentValue))
        return Results.BadRequest(new { error = "use a dot for decimals, e.g. 99.90." });

    if (priceValue < 0)
        return Results.BadRequest(new { error = "price must be >= 0." });

    if (percentValue < 0 || percentValue > 100)
        return Results.BadRequest(new { error = "percent must be between 0 and 100." });

    var discount = Math.Round(priceValue * percentValue / 100m, 2, MidpointRounding.AwayFromZero);
    var finalPrice = priceValue - discount;

    return Results.Ok(new PriceResponse(priceValue, percentValue, discount, finalPrice));
});

app.Run();

record PriceResponse(decimal Price, decimal Percent, decimal Discount, decimal FinalPrice);
