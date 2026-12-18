using WorkoutJournal.Core.Models;
using WorkoutJournal.Core.Persistence;

namespace WorkoutJournal.Core.Services;

public class UserService
{
    private readonly JournalDbContext? database;
    private readonly List<User> users;

    public UserService(JournalDbContext? database = null)
    {
        this.database = database;
        users = database?.Users.ToList() ?? new List<User>();
    }

    public IReadOnlyList<User> GetAll() => users.AsReadOnly();

    public User Add(string name, string lastName)
    {
        name = InputValidation.RequiredText(name, 80, "a first name");
        lastName = InputValidation.OptionalText(lastName, 80, "Last name");

        int nextId = users.Count == 0 ? 1 : users.Max(user => user.UserId) + 1;
        var user = new User { UserId = nextId, Name = name, LastName = lastName };
        database?.Users.Add(user);
        database?.SaveChanges();
        users.Add(user);
        return user;
    }

    public void Update(User user, string name, string lastName)
    {
        if (!users.Contains(user))
        {
            throw new ArgumentException("Select an existing user.");
        }

        name = InputValidation.RequiredText(name, 80, "a first name");
        lastName = InputValidation.OptionalText(lastName, 80, "Last name");

        user.Name = name;
        user.LastName = lastName;
        database?.SaveChanges();
    }
}
