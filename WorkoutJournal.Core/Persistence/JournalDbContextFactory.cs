using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WorkoutJournal.Core.Persistence;

public class JournalDbContextFactory : IDesignTimeDbContextFactory<JournalDbContext>
{
    public JournalDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<JournalDbContext>()
            .UseSqlServer(JournalDbContext.LocalConnection).Options;
        return new JournalDbContext(options);
    }
}
