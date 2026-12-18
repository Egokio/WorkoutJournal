namespace WorkoutJournal.Core.Models;

public class MuscleGroup
{
    public int MuscleGroupId { get; set; }
    public string GroupName { get; set; } = "";
    public decimal DifficultyCoefficient { get; set; }
}
