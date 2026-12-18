using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Services;

namespace WorkoutJournal.WpfApp.Views;

public partial class CompetitionsPage : UserControl
{
    private readonly CompetitionService competitions;
    private readonly UserService users;
    private User? currentUser;

    public CompetitionsPage() : this(new CompetitionService(), new UserService()) { }

    public CompetitionsPage(CompetitionService competitions, UserService users)
    {
        this.competitions = competitions;
        this.users = users;
        InitializeComponent();
        MonthBox.SelectedDate = DateTime.Today;
        RefreshCompetitions();
    }

    public void ShowUser(User? user)
    {
        currentUser = user;
        RefreshParticipants();
    }

    private void RefreshCompetitions(Competition? selected = null)
    {
        CompetitionPicker.ItemsSource = competitions.GetAll();
        CompetitionPicker.SelectedItem = selected ?? competitions.GetAll().FirstOrDefault();
        RefreshParticipants();
    }

    private void RefreshParticipants()
    {
        if (ParticipantList == null || CompetitionPicker == null) return;
        var competition = CompetitionPicker.SelectedItem as Competition;
        var ids = competition == null ? Array.Empty<int>() : competitions.GetParticipants(competition.CompetitionId)
            .Select(participant => participant.UserId).ToArray();
        ParticipantList.ItemsSource = users.GetAll().Where(user => ids.Contains(user.UserId))
            .Select(user => user.FullName).ToList();
    }

    private void CompetitionPicker_SelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshParticipants();

    private void Create_Click(object sender, RoutedEventArgs e)
    {
        if (MonthBox.SelectedDate is not DateTime date)
        {
            StatusText.Text = "Choose a month.";
            return;
        }

        try
        {
            RefreshCompetitions(competitions.Add(NameBox.Text, date.Month, date.Year));
            NameBox.Clear();
            StatusText.Text = "Competition created.";
        }
        catch (ArgumentException error)
        {
            StatusText.Text = error.Message;
        }
    }

    private void Join_Click(object sender, RoutedEventArgs e)
    {
        if (currentUser == null || CompetitionPicker.SelectedItem is not Competition competition)
        {
            StatusText.Text = "Select a user and a competition.";
            return;
        }

        try
        {
            competitions.Join(competition, currentUser.UserId, DateTime.Today);
            RefreshParticipants();
            StatusText.Text = $"{currentUser.FullName} joined the competition.";
        }
        catch (ArgumentException error)
        {
            StatusText.Text = error.Message;
        }
    }
}
