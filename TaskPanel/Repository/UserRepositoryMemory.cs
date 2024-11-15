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
        // Buscar el usuario existente en la base de datos usando el Id e incluyendo las relaciones
        var existingUser = _context.Users
            .Include(u => u.Teams)    // Incluir los equipos asociados al usuario
            .Include(u => u.binUser)  // Incluir el objeto binUser
            .FirstOrDefault(u => u.Id == user.Id);

        if (existingUser == null)
        {
            throw new ArgumentException($"No se encontró el usuario con el Id '{user.Id}'.");
        }

        // Actualizar solo los campos que han cambiado
        existingUser.Name = user.Name;
        existingUser.LastName = user.LastName;
        existingUser.DateOfBirth = user.DateOfBirth;
        existingUser.EmailAddress = user.EmailAddress;
        existingUser.Password = user.Password;
        existingUser.Rol = user.Rol;

        try
        {
            // Guardar cambios en el contexto
            _context.Users.Update(existingUser);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            // Manejo de excepciones
            Console.WriteLine($"Error al actualizar el usuario: {ex.Message}");
            throw new InvalidOperationException("Hubo un problema al actualizar el usuario.", ex);
        }
    }

    

    
    
    public void Clear()
    {
    }
}