using BusinessLogic.ExceptionBusinessLogic;
using Microsoft.EntityFrameworkCore;
using Domain;   
using Dtos;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class NotificationBusinessLogicTests
{
    private SqlContext _context;
    private NotificationBusinessLogic _notificationLogic;
    private UserRepositoryMemory _userRepository;
    private NotificationRepositoryMemory _notificationRepository;
    private User _admin;

    [TestInitialize]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        _userRepository = new UserRepositoryMemory(_context);
        _notificationRepository = new NotificationRepositoryMemory(_context);

        _notificationLogic = new NotificationBusinessLogic(_userRepository, _notificationRepository);

        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();

        _admin = new User
        {
            Name = "Juan",
            LastName = "Smith",
            EmailAddress = "juan.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator"
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void DeleteNotification_ValidNotification_DeletesNotification()
    {
        _context.Users.Add(_admin);
        var notification = new Notification { Message = "Test Message", UserId = _admin.Id, User = _admin };
        _context.Notifications.Add(notification);
        _context.SaveChanges();
        _notificationLogic.DeleteNotification("Test Message");

        var deletedNotification = _context.Notifications.FirstOrDefault(n => n.Message == "Test Message");
        Assert.IsNull(deletedNotification);
    }

    [TestMethod]
    [ExpectedException(typeof(NotificationLogicException))]
    public void DeleteNotification_InvalidNotification_ThrowsException()
    {
        _notificationLogic.DeleteNotification("Nonexistent Message");
    }

    [TestMethod]
    public void ConvertToDto_ValidNotification_ReturnsDto()
    {
        var notification = new Notification { Message = "Test Message" };

        var dto = _notificationLogic.ConvertToDto(notification);

        Assert.IsNotNull(dto);
        Assert.AreEqual("Test Message", dto.message);
    }

    [TestMethod]
    public void ConvertToDomain_ValidDtoAndUser_ReturnsNotification()
    {
        var dto = new NotificationDto { message = "Test Message" };

        var notification = _notificationLogic.ConvertToDomain(dto, _admin);
        Assert.IsNotNull(notification);
        Assert.AreEqual("Test Message", notification.Message);
        Assert.AreEqual(_admin.Id, notification.UserId);
    }

    [TestMethod]
    public void GetAllNotificationsForUser_UserWithNotifications_ReturnsDtoList()
    {
        _context.Users.Add(_admin);
        var notification1 = new Notification { Message = "Message 1", UserId = _admin.Id, User = _admin };
        var notification2 = new Notification { Message = "Message 2", UserId = _admin.Id, User = _admin };
        _context.Notifications.AddRange(notification1, notification2);
        _context.SaveChanges();

        var notifications = _notificationLogic.GetAllNotificationsForUser(_admin);
        Assert.IsNotNull(notifications);
        Assert.AreEqual(2, notifications.Count);
        Assert.AreEqual("Message 1", notifications[0].message);
        Assert.AreEqual("Message 2", notifications[1].message);
    }

    [TestMethod]
    [ExpectedException(typeof(NotificationLogicException))]
    public void ConvertListToDto_EmptyNotificationList_ThrowsException()
    {
        _notificationLogic.ConvertListToDto(new List<Notification>());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDomain_NullDto_ThrowsArgumentNullException()
    {
        _notificationLogic.ConvertToDomain(null, _admin);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDomain_NullUser_ThrowsArgumentNullException()
    {
        var dto = new NotificationDto { message = "Test Message" };
        _notificationLogic.ConvertToDomain(dto, null);
    }

    [TestMethod]
    public void ConvertListToDomain_ValidListAndUser_ReturnsNotificationList()
    {
        var dtos = new List<NotificationDto>
        {
            new NotificationDto { message = "Message 1" },
            new NotificationDto { message = "Message 2" }
        };

        var notifications = _notificationLogic.ConvertListToDomain(dtos, _admin);

        Assert.IsNotNull(notifications);
        Assert.AreEqual(2, notifications.Count);
        Assert.AreEqual("Message 1", notifications[0].Message);
        Assert.AreEqual("Message 2", notifications[1].Message);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertListToDomain_NullDtoList_ThrowsArgumentNullException()
    {
        _notificationLogic.ConvertListToDomain(null, _admin);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertListToDomain_NullUser_ThrowsArgumentNullException()
    {
        var dtos = new List<NotificationDto>
        {
            new NotificationDto { message = "Message 1" }
        };

        _notificationLogic.ConvertListToDomain(dtos, null);
    }

    [TestMethod]
    [ExpectedException(typeof(NotificationLogicException))]
    public void GetAllNotificationsForUser_NoNotifications_ThrowsException()
    {
        _context.Users.Add(_admin);
        _context.SaveChanges();

        _notificationLogic.GetAllNotificationsForUser(_admin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void GetAllNotificationsForUser_NullUser_ThrowsException()
    {
        _notificationLogic.GetAllNotificationsForUser(null);
    }

    [TestMethod]
    public void GetAllNotificationsForUser_MultipleNotifications_ReturnsCorrectDtos()
    {
        _context.Users.Add(_admin);
        var notification1 = new Notification
        {
            Message = "Message 1",
            UserId = _admin.Id,
            User = _admin
        };
        var notification2 = new Notification
        {
            Message = "Message 2",
            UserId = _admin.Id,
            User = _admin
        };
        _context.Notifications.AddRange(notification1, notification2);
        _context.SaveChanges();
        var notifications = _notificationLogic.GetAllNotificationsForUser(_admin);

        Assert.IsNotNull(notifications);
        Assert.AreEqual(2, notifications.Count);
        Assert.AreEqual("Message 1", notifications[0].message);
        Assert.AreEqual("Message 2", notifications[1].message);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDto_NullNotification_ThrowsException()
    {
        _notificationLogic.ConvertToDto(null);
    }

    [TestMethod]
    public void ConvertToDto_NotificationWithProperties_ReturnsCorrectDto()
    {
        var notification = new Notification
        {
            Message = "Detailed Message"
        };
        var dto = _notificationLogic.ConvertToDto(notification);
        Assert.IsNotNull(dto);
        Assert.AreEqual("Detailed Message", dto.message);
    }
}

