using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Render asigna el puerto via variable de entorno PORT
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

var visaCardMap = new Dictionary<string, string>
{
    { "Pedro Picapiedra",   "4111111111111111" },
    { "Juan Perez",         "4532015112830366" },
    { "Maria Lopez",        "4012888888881881" },
    { "Carlos Gomez",       "4917300800000000" },
    { "Ana Torres",         "4539571147647251" }
};

var mastercardCardMap = new Dictionary<string, string>
{
    { "Pedro Picapiedra",   "5425233430109903" },
    { "Juan Perez",         "5555555555554444" },
    { "Maria Lopez",        "5105105105105100" },
    { "Carlos Gomez",       "5392968321554959" },
    { "Ana Torres",         "5392968321554959" }
};

app.MapPost("/api/visavalidate", async (HttpContext ctx) =>
{
    var body = await ctx.Request.ReadFromJsonAsync<CardRequest>();

    if (body == null || string.IsNullOrWhiteSpace(body.CardNumber)
                     || string.IsNullOrWhiteSpace(body.CardHolderName))
    {
        return Results.Ok(new
        {
            status = "REJECTED",
            message = "Datos de tarjeta inválidos"
        });
    }

    bool approved = visaCardMap.TryGetValue(body.CardHolderName, out var expected)
                    && expected == body.CardNumber;

    return Results.Ok(new
    {
        status = approved ? "APPROVED" : "REJECTED",
        message = approved ? "Pago aprobado por VISA" : "Pago rechazado por VISA"
    });
});

app.MapPost("/api/mastercardvalidate", async (HttpContext ctx) =>
{
    var body = await ctx.Request.ReadFromJsonAsync<CardRequest>();

    if (body == null || string.IsNullOrWhiteSpace(body.CardNumber)
                     || string.IsNullOrWhiteSpace(body.CardHolderName))
    {
        return Results.Ok(new
        {
            status = "REJECTED",
            message = "Datos de tarjeta inválidos"
        });
    }

    bool approved = mastercardCardMap.TryGetValue(body.CardHolderName, out var expected)
                    && expected == body.CardNumber;

    return Results.Ok(new
    {
        status = approved ? "APPROVED" : "REJECTED",
        message = approved ? "Pago aprobado por MasterCard" : "Pago rechazado por MasterCard"
    });
});

// Health check para Render
app.MapGet("/", () => Results.Ok("Bank cards simulation API is running"));

app.Run();

public record CardRequest(string CardNumber, string CardHolderName);
