using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Persistence;

namespace WorkoutJournal.Core.Services;

public class CompetitionService
{
    private readonly JournalDbContext? database;
    private readonly List<Competition> competitions;
    private readonly List<CompetitionParticipant> participants;

    public CompetitionService(JournalDbContext? database = null)
    {
        this.database = database;
        competitions = database?.Competitions.ToList() ?? new List<Competition>();
        participants = database?.CompetitionParticipants.ToList() ?? new List<CompetitionParticipant>();
    }

    public IReadOnlyList<Competition> GetAll() => competitions
        .OrderByDescending(competition => competition.Year)
        .ThenByDescending(competition => competition.Month).ToList();

    public IReadOnlyList<CompetitionParticipant> GetParticipants(int competitionId) => participants
        .Where(participant => participant.CompetitionId == competitionId).ToList();

    public Competition Add(string name, int month, int year)
    {
        name = InputValidation.RequiredText(name, 80, "a competition name");
        if (month < 1 || month > 12 || year < 1900 || year > 2100)
            throw new ArgumentException("Choose a valid month and year.");
        if (competitions.Any(competition => competition.Year == year && competition.Month == month))
            throw new ArgumentException("A competition already exists for that month.");

        int id = competitions.Count == 0 ? 1 : competitions.Max(competition => competition.CompetitionId) + 1;
        var added = new Competition { CompetitionId = id, CompetitionName = name, Month = month, Year = year };
        database?.Competitions.Add(added);
        database?.SaveChanges();
        competitions.Add(added);
        return added;
    }

    public CompetitionParticipant Join(Competition competition, int userId, DateTime today)
    {
        if (!competitions.Contains(competition)) throw new ArgumentException("Select a competition.");
        if (userId <= 0) throw new ArgumentException("Select a user first.");
        if (today.Date >= competition.EndsBefore) throw new ArgumentException("This competition has ended.");
        if (participants.Any(participant => participant.CompetitionId == competition.CompetitionId && participant.UserId == userId))
            throw new ArgumentException("This user already joined the competition.");

        int id = participants.Count == 0 ? 1 : participants.Max(participant => participant.ParticipantId) + 1;
        var added = new CompetitionParticipant { ParticipantId = id, CompetitionId = competition.CompetitionId, UserId = userId };
        database?.CompetitionParticipants.Add(added);
        database?.SaveChanges();
        participants.Add(added);
        return added;
    }
}
