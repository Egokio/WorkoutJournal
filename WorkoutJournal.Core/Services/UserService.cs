using WorkoutJournal.Core.Models;

namespace WorkoutJournal.Core.Services;

public class UserService
{
    private readonly List<User> users = new();

    public IReadOnlyList<User> GetAll() => users.AsReadOnly();

    public User Add(string name, string lastName)
    {
        name = name.Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Enter a first name.");
        }

        int nextId = users.Count == 0 ? 1 : users.Max(user => user.UserId) + 1;
        var user = new User { UserId = nextId, Name = name, LastName = lastName.Trim() };
        users.Add(user);
        return user;
    }

    public void Update(User user, string name, string lastName)
    {
        if (!users.Contains(user))
        {
            throw new ArgumentException("Select an existing user.");
        }

        name = name.Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Enter a first name.");
        }

        user.Name = name;
        user.LastName = lastName.Trim();
    }
}
