using Domain;

namespace Repository;

public class UserRepositoryMemory : IRepository<User,string>
{
    private readonly List<User> _users;
    
    public static List<User> userPreLoad = new List<User>()
    {
        new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "administrator"),
        new User("User", "Lastname", "emailuser@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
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

    public User FindByName(string id)
    {
        throw new NotImplementedException();
    }

    public IList<User> GetList()
    {
        return _users;
    }

    public bool Exists(string key)
    {
        throw new NotImplementedException();
    }


    public User FindByParameter(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("Email cannot be null or empty", nameof(email));
        }
        return _users.FirstOrDefault(u => u.EmailAddress.ToLower().Equals(email.ToLower(), StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<User> GetAll()
    {
        return _users;
    }

    public void Update(User user)
    {
        var existingItem = FindByParameter(user.EmailAddress);
        if (existingItem != null)
        {
            _users.Remove(existingItem);
            _users.Add(user);
        }
    }
    
    public void Clear()
    {
        _users.Clear();  // Limpia la lista de usuarios
    }
    
}