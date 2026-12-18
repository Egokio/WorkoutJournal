namespace WorkoutJournal.Core.Models;

public class CompetitionParticipant
{
    public int ParticipantId { get; set; }
    public int CompetitionId { get; set; }
    public int UserId { get; set; }
}
