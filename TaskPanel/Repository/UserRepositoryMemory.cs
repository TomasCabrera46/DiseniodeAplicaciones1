using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class UserRepositoryMemory : IRepository<User, string>
{
    private readonly SqlContext _context;
    
        
    public UserRepositoryMemory(SqlContext context)
    {
        _context = context;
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

    public IList<User> GetList()
    {
        return _context.Users.ToList();
    }

    public bool Exists(string key)
    {
    if (string.IsNullOrEmpty(key)) throw new ArgumentException("Key cannot be null or empty.", nameof(key));

    return _context.Users.Any(u => u.EmailAddress.Equals(key, StringComparison.OrdinalIgnoreCase));
    }


    public User FindByParameter(string email)
    {
        if (string.IsNullOrEmpty(email)) throw new ArgumentException("Email cannot be null or empty", nameof(email));

            var user = _context.Users
            .Include(u => u.binUser)
            .ThenInclude(b => b.Tasks)
            .FirstOrDefault(u => u.EmailAddress.ToLower() == email.ToLower());
        return user;
    }

    public IEnumerable<User> GetAll()
    {
        return _context.Users.ToList();
    }

    public User FindById(int id)
    {
        if (id == 0)
        {
            throw new ArgumentException("id cannot be 0", nameof(id));
        }

        var user = _context.Users
            .Include(u => u.binUser)
            .ThenInclude(b=>b.Tasks)
            .FirstOrDefault(u => u.Id == id);
        return user;
    }

    public void Update(User user)
    {
        var existingUser = _context.Users
            .Include(u => u.Teams)    
            .Include(u => u.binUser)  
            .FirstOrDefault(u => u.Id == user.Id);

        if (existingUser == null)
        {
            throw new ArgumentException($"No se encontró el usuario con el Id '{user.Id}'.");
        }

        existingUser.Name = user.Name;
        existingUser.LastName = user.LastName;
        existingUser.DateOfBirth = user.DateOfBirth;
        existingUser.EmailAddress = user.EmailAddress;
        existingUser.Password = user.Password;
        existingUser.Rol = user.Rol;

        try
        {
            _context.Users.Update(existingUser);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al actualizar el usuario: {ex.Message}");
            throw new InvalidOperationException("Hubo un problema al actualizar el usuario.", ex);
        }
    }
    
    public void Clear()
    {
        _context.Users.RemoveRange(_context.Users);
        _context.SaveChanges();
    }
}