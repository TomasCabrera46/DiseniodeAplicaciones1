using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class NotificationRepositoryMemory : IRepository<Notification, string>
{
    private readonly SqlContext _context;

    public NotificationRepositoryMemory(SqlContext context)
    {
        _context = context;
    }


    public Notification Add(Notification item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        
        _context.Notifications.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(Notification item)
    {
        
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Notifications.Remove(item);
        _context.SaveChanges();    
    }

    public Notification FindByParameter(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Message parameter cannot be null or empty.", nameof(message));
        }

        // Buscar la notificación por mensaje e incluir al usuario asociado
        return _context.Set<Notification>()
            .Include(n => n.User) // Incluye la relación con el usuario
            .FirstOrDefault(n => n.Message == message);
    }
    
    public Notification FindById(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("Id must be at least 1.", nameof(id));
        }

        // Buscar la notificación por mensaje e incluir al usuario asociado
        return _context.Set<Notification>()
            .Include(n => n.User) // Incluye la relación con el usuario
            .FirstOrDefault(n => n.Id == id);
    }
    
    public IList<Notification> GetList()
    {
        return _context.Notifications
            .Include(n => n.User) // Incluye la relación con el usuario
            .ToList();
    }


    public bool Exists(string key)
    {
        throw new NotImplementedException();
    }

    public void Update(Notification item)
    {
        throw new NotImplementedException();
    }
}