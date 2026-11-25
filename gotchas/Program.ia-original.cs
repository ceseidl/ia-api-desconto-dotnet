var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET /price?price=100&percent=15
app.MapGet("/price", (decimal price, decimal percent) =>
{
    if (price < 0)
        return Results.BadRequest(new { error = "price must be >= 0." });

    if (percent < 0 || percent > 100)
        return Results.BadRequest(new { error = "percent must be between 0 and 100." });

    var discount = Math.Round(price * percent / 100m, 2, MidpointRounding.AwayFromZero);
    var finalPrice = price - discount;

    return Results.Ok(new PriceResponse(price, percent, discount, finalPrice));
});

app.Run();

record PriceResponse(decimal Price, decimal Percent, decimal Discount, decimal FinalPrice);
