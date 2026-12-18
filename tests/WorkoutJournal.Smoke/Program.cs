using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Persistence;
using WorkoutJournal.Core.Services;
using WorkoutJournal.WpfApp;
using WorkoutJournal.WpfApp.Views;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var connection = new SqlConnectionStringBuilder(JournalDbContext.LocalConnection);
        connection.InitialCatalog = "WorkoutJournal_Smoke_" + Guid.NewGuid().ToString("N");
        connection.ConnectTimeout = 12;
        var options = new DbContextOptionsBuilder<JournalDbContext>()
            .UseSqlServer(connection.ConnectionString).Options;

        try
        {
            SeedAndCheck(options);
            VerifyReopenedApp(options);
            Console.WriteLine("All Workout Journal smoke checks passed.");
        }
        finally
        {
            // The test only removes its own randomly named temporary database.
            using var database = new JournalDbContext(options);
            if (connection.InitialCatalog.StartsWith("WorkoutJournal_Smoke_", StringComparison.Ordinal))
                database.Database.EnsureDeleted();
        }
    }

    private static void SeedAndCheck(DbContextOptions<JournalDbContext> options)
    {
        using var database = new JournalDbContext(options);
        database.Database.Migrate();
        Check(database.Model.GetEntityTypes().Count() == 8, "eight database models");
        var users = new UserService(database);
        var workouts = new WorkoutService(database);
        var exercises = new ExerciseService(database);
        var competitions = new CompetitionService(database);
        var results = new CompetitionResultService(competitions, workouts, exercises, database);

        var alex = users.Add("Alex", "Brown");
        var sam = users.Add("Sam", "Reed");
        var visitor = users.Add("Casey", "");
        var contest = competitions.Add("March strength", 3, 2025);
        var alexEntry = competitions.Join(contest, alex.UserId, new DateTime(2025, 3, 1));
        competitions.Join(contest, sam.UserId, new DateTime(2025, 3, 1));

        var valid = workouts.Add(alex.UserId, new DateTime(2025, 3, 31), "Evening");
        var entry = exercises.AddEntry(valid.WorkoutId, 2, 20, 2, 5);
        var marchSam = workouts.Add(sam.UserId, new DateTime(2025, 3, 18), "");
        exercises.AddEntry(marchSam.WorkoutId, 1, 10, 2, 5);
        exercises.AddEntry(workouts.Add(alex.UserId, new DateTime(2025, 4, 1), "").WorkoutId, 1, 999, 2, 5);
        exercises.AddEntry(workouts.Add(visitor.UserId, new DateTime(2025, 3, 20), "").WorkoutId, 1, 999, 2, 5);

        Check(exercises.GetEntries(valid.WorkoutId).Count == 1, "exercise saved");
        Check(results.Calculate(contest)[0].Points == 240m, "month and participant filtering");
        Check(results.GetWinners(contest, new DateTime(2025, 3, 31)).Count == 0, "winner withheld before month ends");
        Check(results.GetWinners(contest, new DateTime(2025, 4, 1)).Single().ParticipantId == alexEntry.ParticipantId,
            "winner after month ends");

        try
        {
            exercises.UpdateEntry(entry, 2, 0, 3, 6);
            throw new InvalidOperationException("Zero weight should not be accepted.");
        }
        catch (ArgumentException) { }

        Check(entry.Weight == 20m, "rejected edit does not alter entry");
        var scratch = workouts.Add(alex.UserId, new DateTime(2025, 3, 30), "To remove");
        exercises.AddEntry(scratch.WorkoutId, 1, 5, 1, 5);
        exercises.DeleteWorkoutEntries(scratch.WorkoutId);
        Check(workouts.Delete(scratch), "workout and its entries can be deleted");
    }

    private static void VerifyReopenedApp(DbContextOptions<JournalDbContext> options)
    {
        using var database = new JournalDbContext(options);
        Check(database.Users.Count() == 3 && database.Workouts.Count() == 4 &&
            database.CompetitionResults.Count() == 2, "data persists across connections");

        var app = new App();
        app.InitializeComponent();
        var window = new MainWindow(database);
        var title = (TextBlock)window.FindName("PageTitle");
        var content = (ContentControl)window.FindName("PageContent");
        var picker = (ComboBox)window.FindName("UserPicker");
        Check(title.Text == "Home", "Home opens first");
        foreach (string name in new[] { "Workouts", "Competitions", "Ranking", "Profile", "Home" })
        {
            var button = FindButtons(window).Single(button => Equals(button.Content, name));
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(title.Text == name && content.Content.GetType().Name == name + "Page", $"sidebar opens {name}");
            if (content.Content is RankingPage ranking)
            {
                var winner = (TextBlock)ranking.FindName("WinnerText");
                Check(winner.Text == "Winner: Alex Brown", "saved winner visible in WPF");
            }

            if (content.Content is ProfilePage profile)
            {
                picker.SelectedIndex = 1;
                Check(((TextBlock)profile.FindName("UserName")).Text == "Sam Reed", "profile follows user selection");
            }
        }

        window.Close();
    }

    private static IEnumerable<Button> FindButtons(DependencyObject root)
    {
        if (root is Button button) yield return button;
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
            foreach (var result in FindButtons(child))
                yield return result;
    }

    private static void Check(bool success, string name)
    {
        if (!success) throw new InvalidOperationException("Failed: " + name);
        Console.WriteLine("PASS " + name);
    }
}
