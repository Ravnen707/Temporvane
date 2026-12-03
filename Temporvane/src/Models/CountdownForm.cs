namespace Temporvane.Models;

public class CountdownForm
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? TargetDate { get; set; }
    public string[] Units { get; set; } = [];
}