using Domain;

namespace Repository;

public class UserRepositoryMemory : IRepository<User>
{
    //private readonly List<User> _users = new List<User>();
    private List<User> _user;

    public static List<User> userPreLoad = new List<User>()
    {
        new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator"),
        new User("User", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
        "user")
    };
        
    public UserRepositoryMemory()
    {
        _user = new List<User>(userPreLoad);
    }
    
    public User Add(User u)
    {
        _user.Add(u);
        return u;
    }

    public void Remove(User user)
    {
        _user.Remove(user);
    }

    public IList<User> GetList()
    {
        return _user;
    }
    

    /*public User FindByEmail(string email)
    {
        return _users.FirstOrDefault(user => user.EmailAddress == email);
    }*/

    public IEnumerable<User> GetAll()
    {
        return _user;
    }

    /*public void Update(User user)
    {
        //var existingItem = FindByEmail(user.EmailAddress);
        var existingItem;
        if (existingItem != null)
        {
            _users.Remove(existingItem);
            _users.Add(user);
        }
    }*/
    
}