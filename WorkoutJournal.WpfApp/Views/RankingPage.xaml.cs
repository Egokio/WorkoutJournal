using System.Windows.Controls;
using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Services;

namespace WorkoutJournal.WpfApp.Views;

public partial class RankingPage : UserControl
{
    private readonly CompetitionService competitions;
    private readonly CompetitionResultService results;
    private readonly UserService users;

    public RankingPage(CompetitionService competitions, CompetitionResultService results, UserService users)
    {
        this.competitions = competitions;
        this.results = results;
        this.users = users;
        InitializeComponent();
    }

    public void Refresh()
    {
        var selected = MonthPicker.SelectedItem as Competition;
        var months = competitions.GetAll();
        MonthPicker.ItemsSource = months;
        MonthPicker.SelectedItem = selected ?? months.FirstOrDefault();
        UpdateRanking();
    }

    private void MonthPicker_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateRanking();

    private void UpdateRanking()
    {
        if (Leaderboard == null || WinnerText == null) return;
        if (MonthPicker.SelectedItem is not Competition competition)
        {
            Leaderboard.ItemsSource = Array.Empty<RankingRow>();
            WinnerText.Text = "No monthly competitions yet.";
            return;
        }

        var participants = competitions.GetParticipants(competition.CompetitionId)
            .ToDictionary(participant => participant.ParticipantId, participant => participant.UserId);
        var names = users.GetAll().ToDictionary(user => user.UserId, user => user.FullName);
        var rows = results.Calculate(competition).Select(result => new RankingRow(
            result.Rank, names.GetValueOrDefault(participants[result.ParticipantId], "Unknown user"), result.Points)).ToList();
        Leaderboard.ItemsSource = rows;

        if (DateTime.Today < competition.EndsBefore)
        {
            WinnerText.Text = "The winner is announced after the month ends.";
            return;
        }

        var winners = rows.Where(row => row.Rank == 1 && row.Points > 0).Select(row => row.Name).ToList();
        WinnerText.Text = winners.Count switch
        {
            0 => "No winner: no points were scored.",
            1 => "Winner: " + winners[0],
            _ => "Joint winners: " + string.Join(", ", winners)
        };
    }

    public record RankingRow(int Rank, string Name, decimal Points);
}
