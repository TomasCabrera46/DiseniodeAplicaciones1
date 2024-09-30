using Domain;

namespace Repository;

public class UsersRepositories : IRepository<User>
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

    /*public User FindByEmail(string email)
    {
        return _users.FirstOrDefault(user => user.EmailAddress == email);
    }*/

    public IEnumerable<User> GetAll()
    {
        return _users;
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