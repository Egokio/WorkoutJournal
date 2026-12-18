using System.Windows;
using Microsoft.EntityFrameworkCore;
using WorkoutJournal.Core.Persistence;

namespace WorkoutJournal.WpfApp;

public partial class App : Application
{
    private JournalDbContext? database;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            database = new JournalDbContextFactory().CreateDbContext(Array.Empty<string>());
            database.Database.Migrate();
            MainWindow = new MainWindow(database);
            MainWindow.Show();
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            MessageBox.Show("Could not open the workout database. Check that SQL Server LocalDB is installed and running.",
                "Workout Journal", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        database?.Dispose();
        base.OnExit(e);
    }
}
