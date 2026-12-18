using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Services;

namespace WorkoutJournal.WpfApp.Views;

public partial class WorkoutsPage : UserControl
{
    private readonly WorkoutService service = new();
    private User? currentUser;

    public WorkoutsPage()
    {
        InitializeComponent();
        WorkoutDateBox.SelectedDate = DateTime.Today;
    }

    public void ShowUser(User? user)
    {
        currentUser = user;
        UserHint.Text = user == null ? "Select a user to view workouts." : $"Workouts for {user.FullName}";
        WorkoutEditor.IsEnabled = user != null;
        StatusText.Text = "";
        RefreshWorkouts();
    }

    private void RefreshWorkouts(Workout? selected = null)
    {
        WorkoutList.ItemsSource = currentUser == null ? Array.Empty<Workout>() : service.GetByUser(currentUser.UserId);
        WorkoutList.SelectedItem = selected;
        if (selected == null)
        {
            WorkoutDateBox.SelectedDate = DateTime.Today;
            NotesBox.Clear();
        }
    }

    private void WorkoutList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = WorkoutList.SelectedItem as Workout;
        if (SaveButton == null || DeleteButton == null) return;
        SaveButton.IsEnabled = DeleteButton.IsEnabled = selected != null;
        if (selected == null) return;
        WorkoutDateBox.SelectedDate = selected.WorkoutDate;
        NotesBox.Text = selected.Notes;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (currentUser == null) return;
        if (WorkoutDateBox.SelectedDate is not DateTime date)
        {
            StatusText.Text = "Choose a workout date.";
            return;
        }

        RefreshWorkouts(service.Add(currentUser.UserId, date, NotesBox.Text));
        StatusText.Text = "Workout added.";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (WorkoutList.SelectedItem is not Workout workout) return;
        if (WorkoutDateBox.SelectedDate is not DateTime date)
        {
            StatusText.Text = "Choose a workout date.";
            return;
        }

        service.Update(workout, date, NotesBox.Text);
        RefreshWorkouts(workout);
        StatusText.Text = "Workout saved.";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (WorkoutList.SelectedItem is not Workout workout) return;
        if (MessageBox.Show("Delete this workout?", "Delete Workout", MessageBoxButton.YesNo,
            MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        service.Delete(workout);
        RefreshWorkouts();
        StatusText.Text = "Workout deleted.";
    }
}
