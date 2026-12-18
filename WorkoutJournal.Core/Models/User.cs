namespace WorkoutJournal.Core.Models;

public class User
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FullName => (Name + " " + LastName).Trim();
}
