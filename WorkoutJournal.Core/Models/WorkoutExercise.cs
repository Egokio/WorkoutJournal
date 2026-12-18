namespace WorkoutJournal.Core.Models;

public class WorkoutExercise
{
    public int WorkoutExerciseId { get; set; }
    public int WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public decimal Weight { get; set; }
    public int Sets { get; set; }
    public int Repetitions { get; set; }
}
