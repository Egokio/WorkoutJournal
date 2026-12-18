namespace WorkoutJournal.Core.Models;

public class CompetitionResult
{
    public int ResultId { get; set; }
    public int ParticipantId { get; set; }
    public decimal Points { get; set; }
    public int Rank { get; set; }
}
