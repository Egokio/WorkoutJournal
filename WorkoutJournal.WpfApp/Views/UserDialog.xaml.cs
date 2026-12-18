using System.Windows;
using WorkoutJournal.Core.Models;

namespace WorkoutJournal.WpfApp.Views;

public partial class UserDialog : Window
{
    public string FirstName => FirstNameBox.Text.Trim();
    public string LastName => LastNameBox.Text.Trim();

    public UserDialog(User? user = null)
    {
        InitializeComponent();
        Title = user == null ? "Add User" : "Edit User";
        FirstNameBox.Text = user?.Name ?? "";
        LastNameBox.Text = user?.LastName ?? "";
        Loaded += (_, _) => FirstNameBox.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (FirstName.Length == 0)
        {
            ErrorText.Text = "Enter a first name.";
            return;
        }

        DialogResult = true;
    }
}
