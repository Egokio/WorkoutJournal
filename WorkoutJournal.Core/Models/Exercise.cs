namespace WorkoutJournal.Core.Models;

public class Exercise
{
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = "";
    public int MuscleGroupId { get; set; }
}
