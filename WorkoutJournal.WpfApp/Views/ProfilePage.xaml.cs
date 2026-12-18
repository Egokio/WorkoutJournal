using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Models;

namespace WorkoutJournal.WpfApp.Views;

public partial class ProfilePage : UserControl
{
    private User? currentUser;
    public event Action<User>? EditUserRequested;

    public ProfilePage()
    {
        InitializeComponent();
    }

    public void ShowUser(User? user)
    {
        currentUser = user;
        UserName.Text = user?.FullName ?? "Add a user to view their profile.";
        EditButton.IsEnabled = user != null;
    }

    private void EditUser_Click(object sender, RoutedEventArgs e)
    {
        if (currentUser != null)
        {
            EditUserRequested?.Invoke(currentUser);
        }
    }
}