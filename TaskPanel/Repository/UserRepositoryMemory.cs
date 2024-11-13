using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class UserRepositoryMemory : IRepository<User,string>
{
    private readonly SqlContext _context;
    
    /*public static List<User> userPreLoad = new List<User>()
    {
        new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "administrator"),
        new User("User", "Lastname", "emailuser@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
        "user")
    };*/
        
    public UserRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public UserRepositoryMemory()
    {
        throw new NotImplementedException();
    }


    public User Add(User u)
    {
        _context.Users.Add(u);
        _context.SaveChanges();
        return u;
    }

    public void Remove(User user)
    {
        _context.Users.Remove(user);
        _context.SaveChanges();
    }

    public User FindByName(string id)
    {
        throw new NotImplementedException();
    }

    public IList<User> GetList()
    {
        return _context.Users.ToList();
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

        // Incluye la carga de `binUser`
            var user = _context.Users
            .Include(u => u.binUser)
            .ThenInclude(b=>b.Tasks)
            .FirstOrDefault(u => u.EmailAddress.ToLower() == email.ToLower());
        return user;
    }

    public IEnumerable<User> GetAll()
    {
        return _context.Users.ToList();
    }

    public void Update(User user)
    {
        //var existingItem = FindByParameter(user.EmailAddress);
        //if (existingItem != null)
        //{
        //_context.Remove(existingItem);
        //_context.Add(user);
        _context.Users.Update(user);
        _context.SaveChanges();
        //}
        
        
    }
    

    
    
    public void Clear()
    {
    }
}