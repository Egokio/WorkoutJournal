using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Services;

namespace WorkoutJournal.WpfApp.Views;

public partial class ProfilePage : UserControl
{
    private readonly WorkoutService workouts;
    private readonly ExerciseService exercises;
    private User? currentUser;
    public event Action<User>? EditUserRequested;

    public ProfilePage() : this(new WorkoutService(), new ExerciseService()) { }

    public ProfilePage(WorkoutService workouts, ExerciseService exercises)
    {
        this.workouts = workouts;
        this.exercises = exercises;
        InitializeComponent();
    }

    public void ShowUser(User? user)
    {
        currentUser = user;
        UserName.Text = user?.FullName ?? "Add a user to view their profile.";
        EditButton.IsEnabled = user != null;
        Refresh();
    }

    public void Refresh()
    {
        var history = currentUser == null ? Array.Empty<Workout>() : workouts.GetByUser(currentUser.UserId);
        var catalog = exercises.GetExercises().ToDictionary(exercise => exercise.ExerciseId);
        var entries = history.SelectMany(workout => exercises.GetEntries(workout.WorkoutId)
            .Select(entry => new ProgressRow(workout.WorkoutDate, catalog[entry.ExerciseId].ExerciseName,
                entry.Weight, entry.Sets, entry.Repetitions))).ToList();

        ProgressList.ItemsSource = entries;
        decimal totalVolume = entries.Sum(entry => entry.Weight * entry.Sets * entry.Reps);
        ProgressSummary.Text = currentUser == null ? "" :
            $"{history.Count} workouts   /   {entries.Count} entries   /   {totalVolume:N2} kg total volume";
    }

    private void EditUser_Click(object sender, RoutedEventArgs e)
    {
        if (currentUser != null)
        {
            EditUserRequested?.Invoke(currentUser);
        }
    }

    public record ProgressRow(DateTime Date, string Exercise, decimal Weight, int Sets, int Reps);
}
