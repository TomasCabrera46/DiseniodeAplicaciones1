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
        var adminUser = _users.FirstOrDefault(u => u.EmailAddress.Equals("emailadmin@gmail.com", StringComparison.OrdinalIgnoreCase));

        /*if (adminUser != null)
        {
            var task1 = new PanelTask()
            {
                TaskTitle = "Task 1",
                TaskDescription = "First task description",
                TaskStatus = "active",
                TaskPriority = "high",
                TaskExpirationDate = DateTime.Now.AddDays(7) // expira en 7 días
            };

            var task2 = new PanelTask()
            {
                TaskTitle = "Task 2",
                TaskDescription = "Second task description",
                TaskStatus = "active",
                TaskPriority = "medium",
                TaskExpirationDate = DateTime.Now.AddDays(14) // expira en 14 días
            };

            // Añadir las tareas a la papelera del usuario
            adminUser.BinUser.AddTask(task1);
            adminUser.BinUser.AddTask(task2);
            adminUser.BinUser.CantAct = 2;  // Actualizar la cantidad actual de tareas en la papelera
        }*/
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