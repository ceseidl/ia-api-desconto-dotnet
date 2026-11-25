var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/price", (decimal price, int percent) =>
    Results.Ok(new { final = Discount.Apply(price, percent) }));

app.Run();

public partial class Program { }
