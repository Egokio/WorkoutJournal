using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Persistence;

namespace WorkoutJournal.Core.Services;

public class WorkoutService
{
    private readonly JournalDbContext? database;
    private readonly List<Workout> workouts;

    public WorkoutService(JournalDbContext? database = null)
    {
        this.database = database;
        workouts = database?.Workouts.ToList() ?? new List<Workout>();
    }

    public IReadOnlyList<Workout> GetByUser(int userId) => workouts
        .Where(workout => workout.UserId == userId)
        .OrderByDescending(workout => workout.WorkoutDate)
        .ThenByDescending(workout => workout.WorkoutId)
        .ToList();

    public Workout Add(int userId, DateTime date, string notes)
    {
        if (userId <= 0) throw new ArgumentException("Select a user first.");

        int id = workouts.Count == 0 ? 1 : workouts.Max(workout => workout.WorkoutId) + 1;
        var workout = new Workout { WorkoutId = id, UserId = userId };
        Update(workout, date, notes);
        database?.Workouts.Add(workout);
        database?.SaveChanges();
        workouts.Add(workout);
        return workout;
    }

    public void Update(Workout workout, DateTime date, string notes)
    {
        DateTime normalizedDate = InputValidation.WorkoutDate(date);
        string normalizedNotes = InputValidation.OptionalText(notes, 250, "Notes");
        workout.WorkoutDate = normalizedDate;
        workout.Notes = normalizedNotes;
        if (workouts.Contains(workout)) database?.SaveChanges();
    }

    public bool Delete(Workout workout)
    {
        if (!workouts.Contains(workout)) return false;
        database?.Workouts.Remove(workout);
        database?.SaveChanges();
        return workouts.Remove(workout);
    }
}
