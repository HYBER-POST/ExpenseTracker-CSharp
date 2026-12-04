var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var Jopas = new List<Jopa>();

app.MapGet("/", () => "Hello World!");

app.MapPost("/add", (Jopa novaya) => 
{
    Jopas.Add(novaya);
    return Results.Ok(novaya);
});

app.MapGet("/all", () => 
{
    return Results.Ok(Jopas);
});

app.Run();