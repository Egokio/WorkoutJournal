namespace WorkoutJournal.Core.Models;

public class Workout
{
    public int WorkoutId { get; set; }
    public int UserId { get; set; }
    public DateTime WorkoutDate { get; set; }
    public string Notes { get; set; } = "";
}
