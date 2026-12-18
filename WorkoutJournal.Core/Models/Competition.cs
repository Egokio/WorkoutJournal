namespace WorkoutJournal.Core.Models;

public class Competition
{
    public int CompetitionId { get; set; }
    public string CompetitionName { get; set; } = "";
    public int Month { get; set; }
    public int Year { get; set; }

    public DateTime StartsOn => new(Year, Month, 1);
    public DateTime EndsBefore => StartsOn.AddMonths(1);
    public string DisplayName => $"{CompetitionName} ({StartsOn:MMMM yyyy})";
}
