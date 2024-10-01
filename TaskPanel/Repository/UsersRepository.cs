using Domain;

namespace Repository;

public class UsersRepository : IRepository<User>
{
    private readonly List<User> _users = new List<User>();
    
    public void Add(User u)
    {
        _users.Add(u);
    }

    public void Remove(User user)
    {
        _users.Remove(user);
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