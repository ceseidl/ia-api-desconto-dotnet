# Resposta real da IA ao prompt do V038 (registrada em 18/11/2026)

**Origem:** uma sessão nova do Claude Code (assistente de IA), sem acesso ao roteiro do vídeo, sem ferramentas, que recebeu só o pedido abaixo. Resposta copiada sem alteração.
**Pedido (prompt exato):** "Crie um endpoint GET /price em ASP.NET Core minimal API (.NET 10) que recebe price e percent e devolve o preço final com desconto."
**Regra do vídeo:** não citar o nome da ferramenta de IA na tela nem na fala; dizer só "uma IA".

---

**Program.cs** (.NET 10, minimal API)

```csharp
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
```

**Projeto (.csproj)**

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

**Exemplo:** `GET /price?price=200&percent=15` retorna `{ "price": 200, "percent": 15, "discount": 30.00, "finalPrice": 170.00 }`

**Explicação (resumo da IA):** price e percent vêm da query string e viram decimal pelo binding; se faltar parâmetro ou não for numérico, o framework responde 400; usa decimal porque é valor monetário; valida price >= 0 e percent entre 0 e 100 (400 com mensagem); arredonda o desconto em 2 casas (AwayFromZero).
