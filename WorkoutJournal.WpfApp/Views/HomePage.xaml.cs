using System.Windows.Controls;
using WorkoutJournal.Core.Services;

namespace WorkoutJournal.WpfApp.Views;

public partial class HomePage : UserControl
{
    private readonly UserService users;
    private readonly WorkoutService workouts;
    private readonly CompetitionService competitions;

    public HomePage(UserService users, WorkoutService workouts, CompetitionService competitions)
    {
        this.users = users;
        this.workouts = workouts;
        this.competitions = competitions;
        InitializeComponent();
    }

    public void Refresh()
    {
        var friends = users.GetAll();
        var activity = friends.SelectMany(user => workouts.GetByUser(user.UserId)
            .Select(workout => new { Name = user.FullName, Date = workout.WorkoutDate })).ToList();

        Totals.Text = $"{friends.Count} friends   /   {activity.Count} workouts   /   {competitions.GetAll().Count} competitions";
        RecentWorkouts.ItemsSource = activity.Count == 0 ? new[] { "No workouts yet." } : activity
            .OrderByDescending(item => item.Date).Take(5).Select(item => $"{item.Date:d} — {item.Name}").ToArray();
    }
}
