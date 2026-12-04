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

app.MapGet("/total", () =>
{
    return Jopas.Sum(x => x.Costs);
});

app.MapDelete("/del/{id:guid}", (Guid id) => 
{
    var jopaToDelete = Jopas.FirstOrDefault(x => x.Id == id);
    if (jopaToDelete is null) return Results.NotFound($"Item with id {id} not founded");
    Jopas.Remove(jopaToDelete);
    return Results.Ok("asdfgh");
});

app.Run();