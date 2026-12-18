using WorkoutJournal.Core.Models;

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

    private readonly List<WorkoutExercise> entries = new();

    public IReadOnlyList<MuscleGroup> GetGroups() => muscleGroups.AsReadOnly();
    public IReadOnlyList<Exercise> GetExercises() => exercises.AsReadOnly();
    public IReadOnlyList<WorkoutExercise> GetEntries(int workoutId) => entries
        .Where(entry => entry.WorkoutId == workoutId).ToList();

    public Exercise AddExercise(string name, int groupId)
    {
        name = name.Trim();
        if (name.Length == 0) throw new ArgumentException("Enter an exercise name.");
        if (!muscleGroups.Any(group => group.MuscleGroupId == groupId))
            throw new ArgumentException("Select a muscle group.");

        int id = exercises.Max(exercise => exercise.ExerciseId) + 1;
        var added = new Exercise { ExerciseId = id, ExerciseName = name, MuscleGroupId = groupId };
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
        entries.Add(entry);
        return entry;
    }

    public void UpdateEntry(WorkoutExercise entry, int exerciseId, decimal weight, int sets, int repetitions)
    {
        if (weight <= 0 || sets <= 0 || repetitions <= 0)
            throw new ArgumentException("Weight, sets, and reps must be greater than zero.");
        if (!exercises.Any(exercise => exercise.ExerciseId == exerciseId))
            throw new ArgumentException("Select an exercise.");

        entry.ExerciseId = exerciseId;
        entry.Weight = weight;
        entry.Sets = sets;
        entry.Repetitions = repetitions;
    }

    public bool DeleteEntry(WorkoutExercise entry) => entries.Remove(entry);
    public void DeleteWorkoutEntries(int workoutId) => entries.RemoveAll(entry => entry.WorkoutId == workoutId);
}
