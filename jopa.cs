public class Jopa
{
    public Guid Id  { get; set; } = Guid.NewGuid();
    public string Name  { get; set; } = string.Empty;
    public decimal Costs { get; set; }
    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
}