using System.Windows;
using System.Windows.Controls;
using WorkoutJournal.WpfApp.Views;

namespace WorkoutJournal.WpfApp;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, UserControl> pages = new()
    {
        ["Home"] = new HomePage(),
        ["Workouts"] = new WorkoutsPage(),
        ["Competitions"] = new CompetitionsPage(),
        ["Ranking"] = new RankingPage(),
        ["Profile"] = new ProfilePage()
    };

    public MainWindow()
    {
        InitializeComponent();
        ShowPage("Home");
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
            PageTitle.Text = pageName;
            PageContent.Content = page;
        }
    }
}
