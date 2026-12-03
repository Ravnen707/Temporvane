namespace Temporvane.Models;

public record CountdownDashboard(
    IReadOnlyList<Countdown> Countdowns,
    CountdownForm Form,
    IReadOnlyList<string> AvailableUnits);