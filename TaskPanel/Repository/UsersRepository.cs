using Domain;

namespace Repository;

public class UserRepositoryMemory : IRepository<User>
{
    private readonly List<User> _users = new List<User>();
    //private List<User> _users;

    public static List<User> userPreLoad = new List<User>()
    {
        new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator"),
        new User("User", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
        "user")
    };
        
    public UserRepositoryMemory()
    {
        _users = new List<User>(userPreLoad);
    }
    
    public User Add(User u)
    {
        _users.Add(u);
        return u;
    }

    public void Remove(User user)
    {
        _users.Remove(user);
    }

    public IList<User> GetList()
    {
        return _users;
    }
    

    public User FindByParameter(User user)
    {
        return _users.FirstOrDefault(u => u.EmailAddress.Equals(user.EmailAddress, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<User> GetAll()
    {
        return _users;
    }

    public void Update(User user)
    {
        var existingItem = FindByParameter(user);
        if (existingItem != null)
        {
            _users.Remove(existingItem);
            _users.Add(user);
        }
    }
    
}