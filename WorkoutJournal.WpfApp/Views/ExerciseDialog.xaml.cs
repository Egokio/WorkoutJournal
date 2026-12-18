using System.Windows;
using WorkoutJournal.Core.Models;

namespace WorkoutJournal.WpfApp.Views;

public partial class ExerciseDialog : Window
{
    public string ExerciseName => NameBox.Text.Trim();
    public MuscleGroup? Group => GroupBox.SelectedItem as MuscleGroup;

    public ExerciseDialog(IReadOnlyList<MuscleGroup> groups)
    {
        InitializeComponent();
        GroupBox.ItemsSource = groups;
        GroupBox.SelectedIndex = groups.Count > 0 ? 0 : -1;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (ExerciseName.Length == 0 || Group == null)
        {
            ErrorText.Text = "Enter a name and choose a muscle group.";
            return;
        }

        DialogResult = true;
    }
}
