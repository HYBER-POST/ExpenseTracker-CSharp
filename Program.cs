var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var jopa = new Dictionary<string, int> {};

app.MapGet("/", () => "Hello World!");

app.MapGet("/add/{name}/{costs}", (string name, int costs) => 
{
    jopa[name] = costs;
    Console.WriteLine($"added {name}: {jopa[name]}");
    Console.WriteLine($"{string.Join(", ", jopa.Select(x => $"{x.Key}: {x.Value}"))}");
    return $"added: {name} ({costs}) added";
});

app.MapDelete("/delete/{name}", (string name) => 
{
    jopa.Remove(name);
    Console.WriteLine($"removed {name}");
    Console.WriteLine($"{string.Join(", ", jopa.Select(x => $"{x.Key}: {x.Value}"))}");
});
app.MapGet("/allCosts/", () =>
{
    int i = 0;
    foreach(var (_, cost) in jopa)
    {
        i += cost;
    }
    return i;
});

app.Run();