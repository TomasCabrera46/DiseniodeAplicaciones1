using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class NotificationBusinessLogic
{
    private readonly IRepository<User, String> _userRepository;
    private readonly IRepository<Notification, String> _notificationRepository;

    
    public NotificationBusinessLogic(IRepository<User, String> userRepository, IRepository<Notification,string> notificationRepository)
    {
        _userRepository = userRepository;
        _notificationRepository = notificationRepository;
    }
    
    
    
    public void DeleteNotification(string message)
    {
        Notification notification = _notificationRepository.FindByParameter(message);
        if (notification == null)
        {
            throw new NotificationLogicException("Notification not found.");
        }

        _notificationRepository.Remove(notification);
    }
    
    public NotificationDto ConvertToDto(Notification notification)
    {
        if (notification == null)
        {
            throw new ArgumentNullException(nameof(notification), "Notification cannot be null.");
        }

        return new NotificationDto
        {
            message = notification.Message
        };
    }
    
    public Notification ConvertToDomain(NotificationDto notificationDto, User user)
    {
        if (notificationDto == null)
        {
            throw new ArgumentNullException(nameof(notificationDto), "NotificationDto cannot be null.");
        }

        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }

        return new Notification
        {
            UserId = user.Id,
            User = user,
            Message = notificationDto.message,
        };
    }

    public List<NotificationDto> ConvertListToDto(List<Notification> notifications){
        
        if (!notifications.Any())
        {
            throw new NotificationLogicException("You dont have notifications.");
        }

        return notifications.Select(ConvertToDto).ToList();
    }

    public List<Notification> ConvertListToDomain(List<NotificationDto> notificationDtos, User user)
    {
        if (notificationDtos == null)
        {
            throw new ArgumentNullException(nameof(notificationDtos), "NotificationDtos list cannot be null.");
        }

        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }

        return notificationDtos.Select(dto => ConvertToDomain(dto, user)).ToList();
    }

    public List<NotificationDto> GetAllNotificationsForUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }

        // Obtener todas las notificaciones
        List<Notification> allNotifications = _notificationRepository.GetList().ToList();

        // Filtrar por usuario
        List<Notification> userNotifications = allNotifications
            .Where(n => n.User != null && 
                        n.User.Id == user.Id) // Asegurar que la notificación pertenece al usuario
            .ToList();

        // Convertir a DTOs
        return ConvertListToDto(userNotifications);
    }


    
}