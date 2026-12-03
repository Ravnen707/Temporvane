namespace Temporvane.Models;

public class Countdown(int id, string title, string? description, DateTime targetDate)
{
    public int Id { get; set; } = id;
    public string Title { get; set; } = title;
    public string? Description { get; set; } = description;
    public DateTime TargetDate { get; set; } = targetDate;
    public string[] Units { get; set; } = ["days", "hours", "minutes", "seconds"];
}