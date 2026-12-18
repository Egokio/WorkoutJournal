using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Persistence;

namespace WorkoutJournal.Core.Services;

public class ExerciseService
{
    private readonly List<MuscleGroup> muscleGroups = new()
    {
        new() { MuscleGroupId = 1, GroupName = "Arms", DifficultyCoefficient = 1.0m },
        new() { MuscleGroupId = 2, GroupName = "Legs", DifficultyCoefficient = 1.2m },
        new() { MuscleGroupId = 3, GroupName = "Abs", DifficultyCoefficient = 1.1m }
    };

    private readonly List<Exercise> exercises = new()
    {
        new() { ExerciseId = 1, ExerciseName = "Bicep Curl", MuscleGroupId = 1 },
        new() { ExerciseId = 2, ExerciseName = "Squat", MuscleGroupId = 2 },
        new() { ExerciseId = 3, ExerciseName = "Weighted Crunch", MuscleGroupId = 3 }
    };

    private readonly JournalDbContext? database;
    private readonly List<WorkoutExercise> entries = new();

    public ExerciseService(JournalDbContext? database = null)
    {
        this.database = database;
        if (database == null) return;
        muscleGroups = database.MuscleGroups.ToList();
        exercises = database.Exercises.ToList();
        entries = database.WorkoutExercises.ToList();
    }

    public IReadOnlyList<MuscleGroup> GetGroups() => muscleGroups.AsReadOnly();
    public IReadOnlyList<Exercise> GetExercises() => exercises.AsReadOnly();
    public IReadOnlyList<WorkoutExercise> GetEntries(int workoutId) => entries
        .Where(entry => entry.WorkoutId == workoutId).ToList();

    public Exercise AddExercise(string name, int groupId)
    {
        name = InputValidation.RequiredText(name, 80, "an exercise name");
        if (!muscleGroups.Any(group => group.MuscleGroupId == groupId))
            throw new ArgumentException("Select a muscle group.");

        int id = exercises.Max(exercise => exercise.ExerciseId) + 1;
        var added = new Exercise { ExerciseId = id, ExerciseName = name, MuscleGroupId = groupId };
        database?.Exercises.Add(added);
        database?.SaveChanges();
        exercises.Add(added);
        return added;
    }

    public WorkoutExercise AddEntry(int workoutId, int exerciseId, decimal weight, int sets, int repetitions)
    {
        if (workoutId <= 0) throw new ArgumentException("Select a workout first.");
        if (!exercises.Any(exercise => exercise.ExerciseId == exerciseId))
            throw new ArgumentException("Select an exercise.");

        int id = entries.Count == 0 ? 1 : entries.Max(entry => entry.WorkoutExerciseId) + 1;
        var entry = new WorkoutExercise { WorkoutExerciseId = id, WorkoutId = workoutId };
        UpdateEntry(entry, exerciseId, weight, sets, repetitions);
        database?.WorkoutExercises.Add(entry);
        database?.SaveChanges();
        entries.Add(entry);
        return entry;
    }

    public void UpdateEntry(WorkoutExercise entry, int exerciseId, decimal weight, int sets, int repetitions)
    {
        InputValidation.ExerciseNumbers(weight, sets, repetitions);
        if (!exercises.Any(exercise => exercise.ExerciseId == exerciseId))
            throw new ArgumentException("Select an exercise.");

        entry.ExerciseId = exerciseId;
        entry.Weight = weight;
        entry.Sets = sets;
        entry.Repetitions = repetitions;
        if (entries.Contains(entry)) database?.SaveChanges();
    }

    public bool DeleteEntry(WorkoutExercise entry)
    {
        if (!entries.Contains(entry)) return false;
        database?.WorkoutExercises.Remove(entry);
        database?.SaveChanges();
        return entries.Remove(entry);
    }

    public void DeleteWorkoutEntries(int workoutId)
    {
        if (database != null)
        {
            database.WorkoutExercises.RemoveRange(entries.Where(entry => entry.WorkoutId == workoutId));
            database.SaveChanges();
        }

        entries.RemoveAll(entry => entry.WorkoutId == workoutId);
    }
}
