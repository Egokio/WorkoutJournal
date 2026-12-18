using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Services;
using WorkoutJournal.Core.Persistence;
using WorkoutJournal.WpfApp.Views;

namespace WorkoutJournal.WpfApp;

public partial class MainWindow : Window
{
    private readonly UserService userService;
    private readonly Dictionary<string, UserControl> pages;

    public MainWindow() : this(null) { }

    public MainWindow(JournalDbContext? database)
    {
        userService = new UserService(database);
        var workouts = new WorkoutService(database);
        var exercises = new ExerciseService(database);
        var competitions = new CompetitionService(database);
        var results = new CompetitionResultService(competitions, workouts, exercises, database);
        pages = new()
        {
            ["Home"] = new HomePage(userService, workouts, competitions),
            ["Workouts"] = new WorkoutsPage(workouts, exercises),
            ["Competitions"] = new CompetitionsPage(competitions, userService),
            ["Ranking"] = new RankingPage(competitions, results, userService),
            ["Profile"] = new ProfilePage(workouts, exercises)
        };

        InitializeComponent();
        ((ProfilePage)pages["Profile"]).EditUserRequested += EditUser;
        RefreshUsers(null);
        ShowPage("Home");
    }

    private void AddUser_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new UserDialog { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            User user = userService.Add(dialog.FirstName, dialog.LastName);
            RefreshUsers(user);
        }
    }

    private void EditUser(User user)
    {
        var dialog = new UserDialog(user) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            userService.Update(user, dialog.FirstName, dialog.LastName);
            RefreshUsers(user);
        }
    }

    private void RefreshUsers(User? preferredUser)
    {
        UserPicker.ItemsSource = userService.GetAll().ToArray();
        UserPicker.SelectedItem = preferredUser ?? userService.GetAll().FirstOrDefault();
        var selectedUser = UserPicker.SelectedItem as User;
        ((ProfilePage)pages["Profile"]).ShowUser(selectedUser);
        ((WorkoutsPage)pages["Workouts"]).ShowUser(selectedUser);
        ((CompetitionsPage)pages["Competitions"]).ShowUser(selectedUser);
    }

    private void UserPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedUser = UserPicker.SelectedItem as User;
        ((ProfilePage)pages["Profile"]).ShowUser(selectedUser);
        ((WorkoutsPage)pages["Workouts"]).ShowUser(selectedUser);
        ((CompetitionsPage)pages["Competitions"]).ShowUser(selectedUser);
    }

    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: string pageName })
        {
            ShowPage(pageName);
        }
    }

    private void ShowPage(string pageName)
    {
        if (pages.TryGetValue(pageName, out UserControl? page))
        {
            if (page is HomePage home) home.Refresh();
            if (page is RankingPage ranking) ranking.Refresh();
            if (page is ProfilePage profile) profile.Refresh();
            PageTitle.Text = pageName;
            PageContent.Content = page;
        }
    }
}
