using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Persistence;

namespace WorkoutJournal.Core.Services;

public class CompetitionResultService
{
    private readonly CompetitionService competitions;
    private readonly WorkoutService workouts;
    private readonly ExerciseService exercises;
    private readonly JournalDbContext? database;
    private readonly List<CompetitionResult> results;

    public CompetitionResultService(CompetitionService competitions, WorkoutService workouts,
        ExerciseService exercises, JournalDbContext? database = null)
    {
        this.competitions = competitions;
        this.workouts = workouts;
        this.exercises = exercises;
        this.database = database;
        results = database?.CompetitionResults.ToList() ?? new List<CompetitionResult>();
    }

    public IReadOnlyList<CompetitionResult> Calculate(Competition competition)
    {
        var catalog = exercises.GetExercises().ToDictionary(exercise => exercise.ExerciseId);
        var groups = exercises.GetGroups().ToDictionary(group => group.MuscleGroupId);
        int nextId = results.Count == 0 ? 1 : results.Max(result => result.ResultId) + 1;
        var table = new List<CompetitionResult>();

        foreach (var participant in competitions.GetParticipants(competition.CompetitionId))
        {
            decimal points = 0;
            foreach (var workout in workouts.GetByUser(participant.UserId))
            {
                if (workout.WorkoutDate < competition.StartsOn || workout.WorkoutDate >= competition.EndsBefore) continue;
                foreach (var entry in exercises.GetEntries(workout.WorkoutId))
                {
                    if (catalog.TryGetValue(entry.ExerciseId, out var exercise) &&
                        groups.TryGetValue(exercise.MuscleGroupId, out var group))
                    {
                        points += entry.Weight * entry.Sets * entry.Repetitions * group.DifficultyCoefficient;
                    }
                }
            }

            var result = results.FirstOrDefault(row => row.ParticipantId == participant.ParticipantId);
            if (result == null)
            {
                result = new CompetitionResult { ResultId = nextId++, ParticipantId = participant.ParticipantId };
                results.Add(result);
                database?.CompetitionResults.Add(result);
            }

            result.Points = decimal.Round(points, 2, MidpointRounding.AwayFromZero);
            table.Add(result);
        }

        table = table.OrderByDescending(row => row.Points).ThenBy(row => row.ParticipantId).ToList();
        for (int i = 0; i < table.Count; i++)
        {
            table[i].Rank = i > 0 && table[i - 1].Points == table[i].Points ? table[i - 1].Rank : i + 1;
        }

        database?.SaveChanges();
        return table;
    }

    public IReadOnlyList<CompetitionResult> GetWinners(Competition competition, DateTime today)
    {
        if (today.Date < competition.EndsBefore) return Array.Empty<CompetitionResult>();
        return Calculate(competition).Where(row => row.Rank == 1 && row.Points > 0).ToList();
    }
}
