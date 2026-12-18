using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Services;


namespace WorkoutJournal.WpfApp.Views;

public partial class WorkoutsPage : UserControl
{
    private readonly WorkoutService service;
    private readonly ExerciseService exerciseService;
    private User? currentUser;

    public WorkoutsPage() : this(new WorkoutService(), new ExerciseService()) { }

    public WorkoutsPage(WorkoutService service, ExerciseService exerciseService)
    {
        this.service = service;
        this.exerciseService = exerciseService;
        InitializeComponent();
        RefreshCatalog();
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
        if (ExerciseEditor != null)
        {
            ExerciseEditor.IsEnabled = selected != null;
            ExerciseStatus.Text = "";
            RefreshEntries(selected);
        }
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

        try
        {
            RefreshWorkouts(service.Add(currentUser.UserId, date, NotesBox.Text));
            StatusText.Text = "Workout added.";
        }
        catch (ArgumentException error)
        {
            StatusText.Text = error.Message;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (WorkoutList.SelectedItem is not Workout workout) return;
        if (WorkoutDateBox.SelectedDate is not DateTime date)
        {
            StatusText.Text = "Choose a workout date.";
            return;
        }

        try
        {
            service.Update(workout, date, NotesBox.Text);
            RefreshWorkouts(workout);
            StatusText.Text = "Workout saved.";
        }
        catch (ArgumentException error)
        {
            StatusText.Text = error.Message;
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (WorkoutList.SelectedItem is not Workout workout) return;
        if (MessageBox.Show("Delete this workout?", "Delete Workout", MessageBoxButton.YesNo,
            MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        exerciseService.DeleteWorkoutEntries(workout.WorkoutId);
        service.Delete(workout);
        RefreshWorkouts();
        StatusText.Text = "Workout deleted.";
    }
    private void NewExercise_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ExerciseDialog(exerciseService.GetGroups()) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() != true || dialog.Group == null) return;
        try
        {
            var exercise = exerciseService.AddExercise(dialog.ExerciseName, dialog.Group.MuscleGroupId);
            RefreshCatalog(exercise);
        }
        catch (ArgumentException error)
        {
            ExerciseStatus.Text = error.Message;
        }
    }

    private void RefreshCatalog(Exercise? selected = null)
    {
        ExercisePicker.ItemsSource = exerciseService.GetExercises().ToArray();
        ExercisePicker.SelectedItem = selected ?? exerciseService.GetExercises().FirstOrDefault();
    }

    private void RefreshEntries(Workout? workout, WorkoutExercise? selected = null)
    {
        WorkoutExerciseRow[] rows = workout == null ? Array.Empty<WorkoutExerciseRow>() :
            exerciseService.GetEntries(workout.WorkoutId)
                .Select(entry => new WorkoutExerciseRow(entry, exerciseService.GetExercises()
                    .First(exercise => exercise.ExerciseId == entry.ExerciseId).ExerciseName))
                .ToArray();
        ExerciseList.ItemsSource = rows;
        ExerciseList.SelectedItem = rows.FirstOrDefault(row => row.Entry == selected);
    }

    private void ExerciseList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ExerciseList.SelectedItem is not WorkoutExerciseRow selected) return;
        var entry = selected.Entry;
        ExercisePicker.SelectedItem = exerciseService.GetExercises()
            .FirstOrDefault(exercise => exercise.ExerciseId == entry.ExerciseId);
        WeightBox.Text = entry.Weight.ToString();
        SetsBox.Text = entry.Sets.ToString();
        RepsBox.Text = entry.Repetitions.ToString();
    }

    private void AddEntry_Click(object sender, RoutedEventArgs e) => SaveEntry(false);
    private void SaveEntry_Click(object sender, RoutedEventArgs e) => SaveEntry(true);

    private void SaveEntry(bool edit)
    {
        if (WorkoutList.SelectedItem is not Workout workout) return;
        if (ExercisePicker.SelectedItem is not Exercise exercise)
        {
            ExerciseStatus.Text = "Select an exercise.";
            return;
        }

        if (!decimal.TryParse(WeightBox.Text, out decimal weight) ||
            !int.TryParse(SetsBox.Text, out int sets) ||
            !int.TryParse(RepsBox.Text, out int repetitions))
        {
            ExerciseStatus.Text = "Enter a weight and whole numbers for sets and reps.";
            return;
        }

        try
        {
            WorkoutExercise entry;
            if (edit)
            {
                if (ExerciseList.SelectedItem is not WorkoutExerciseRow row)
                {
                    ExerciseStatus.Text = "Select an entry to edit.";
                    return;
                }

                entry = row.Entry;
                exerciseService.UpdateEntry(entry, exercise.ExerciseId, weight, sets, repetitions);
            }
            else
            {
                entry = exerciseService.AddEntry(workout.WorkoutId, exercise.ExerciseId, weight, sets, repetitions);
            }

            RefreshEntries(workout, entry);
            ExerciseStatus.Text = "Exercise entry saved.";
        }
        catch (ArgumentException error)
        {
            ExerciseStatus.Text = error.Message;
        }
    }

    private void DeleteEntry_Click(object sender, RoutedEventArgs e)
    {
        if (WorkoutList.SelectedItem is not Workout workout ||
            ExerciseList.SelectedItem is not WorkoutExerciseRow row) return;

        exerciseService.DeleteEntry(row.Entry);
        RefreshEntries(workout);
        ExerciseStatus.Text = "Exercise entry removed.";
    }

    private record WorkoutExerciseRow(WorkoutExercise Entry, string ExerciseName);
}
