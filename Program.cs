using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<JopaDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));
var app = builder.Build();
var Jopas = new List<Jopa>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<JopaDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "Hello World!");

app.MapPost("/add", async (Jopa novaya, JopaDbContext db) => 
{
    db.Jopas.Add(novaya);
    await db.SaveChangesAsync();
    return Results.Ok(novaya);
});

app.MapGet("/all", async (JopaDbContext db) => 
{
    return Results.Ok(await db.Jopas.ToListAsync());
});

app.MapGet("/total", async (JopaDbContext db) =>
{
    return await db.Jopas.SumAsync(x => x.Costs);
});

app.MapDelete("/del/{id:guid}", async (Guid id, JopaDbContext db) => 
{
    var jopaToDelete = await db.Jopas.FirstOrDefaultAsync(x => x.Id == id);
    if (jopaToDelete is null) return Results.NotFound($"Item with id {id} not found");
    db.Jopas.Remove(jopaToDelete);
    await db.SaveChangesAsync();
    return Results.Ok("asdfgh");
});

app.Run();