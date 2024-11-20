using Microsoft.EntityFrameworkCore;
using Domain;

namespace Repository.Test;

[TestClass]
public class NotificationRepositoryMemoryTests
{
    private NotificationRepositoryMemory _notificationRepository;
    private SqlContext _context;
    private User _user;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        _notificationRepository = new NotificationRepositoryMemory(_context);
        
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        
        _user = new User
        {
            Id = -1,
            Name = "John",
            LastName = "Doe",
            EmailAddress = "john.doe@example.com",
            Password = "Passw_@123",
            Rol = "administrator",
            DateOfBirth = new DateTime(1990, 1, 1)
        };
    }
    
    [TestMethod]
    public void Add_Notification_Should_Add_Notification_To_Repository()
    {
        var notification = new Notification
        {
            Message = "Test Notification",
            User = _user
        };

        var result = _notificationRepository.Add(notification);

        Assert.IsNotNull(result, "The returned notification should not be null.");
        Assert.AreEqual("Test Notification", result.Message, "The notification message does not match.");
        Assert.AreEqual(_user.Id, result.User.Id, "The associated user does not match.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Add_Notification_Should_Throw_ArgumentNullException_When_Notification_Is_Null()
    {
        _notificationRepository.Add(null);
    }
    
    [TestMethod]
    public void Remove_Notification_Should_Remove_Notification_From_Repository()
    {
        var notification = new Notification
        {
            Message = "Notification to Remove",
            User = _user
        };
        _notificationRepository.Add(notification);

        _notificationRepository.Remove(notification);

        var result = _notificationRepository.GetList();
        Assert.IsFalse(result.Any(n => n.Message == "Notification to Remove"), "The notification was not removed.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Remove_Notification_Should_Throw_ArgumentNullException_When_Notification_Is_Null()
    {
        _notificationRepository.Remove(null);
    }
    
    [TestMethod]
    public void FindByParameter_Should_Return_Notification_By_Message()
    {
        var notification = new Notification
        {
            Message = "Unique Notification",
            User = _user
        };
        _notificationRepository.Add(notification);

        var result = _notificationRepository.FindByParameter("Unique Notification");

        Assert.IsNotNull(result, "The notification was not found.");
        Assert.AreEqual("Unique Notification", result.Message, "The notification message does not match.");
        Assert.AreEqual(_user.Id, result.User.Id, "The associated user does not match.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FindByParameter_Should_Throw_ArgumentException_When_Message_Is_Null()
    {
        _notificationRepository.FindByParameter(null);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FindByParameter_Should_Throw_ArgumentException_When_Message_Is_Empty()
    {
        _notificationRepository.FindByParameter("");
    }
    
    [TestMethod]
    public void GetList_Should_Return_All_Notifications()
    {
        var notification1 = new Notification
        {
            Message = "Notification 1",
            User = _user
        };
        var notification2 = new Notification
        {
            Message = "Notification 2",
            User = _user
        };

        _notificationRepository.Add(notification1);
        _notificationRepository.Add(notification2);

        var result = _notificationRepository.GetList();

        Assert.AreEqual(2, result.Count, "The number of returned notifications is incorrect.");
        Assert.IsTrue(result.Any(n => n.Message == "Notification 1"), "The first notification was not found.");
        Assert.IsTrue(result.Any(n => n.Message == "Notification 2"), "The second notification was not found.");
    }
    
    [TestMethod]
    public void GetList_Should_Return_Empty_When_No_Notifications_Are_Added()
    {
        var result = _notificationRepository.GetList();
        
        Assert.IsNotNull(result, "The result should not be null even if no notifications exist.");
        Assert.AreEqual(0, result.Count, "The list of notifications should be empty.");
    }
    
    [TestMethod]
    public void FindByParameter_Should_Return_Null_When_Message_Does_Not_Exist()
    {
        var result = _notificationRepository.FindByParameter("Nonexistent Notification");
        
        Assert.IsNull(result, "The result should be null for a nonexistent message.");
    }
    
    [TestMethod]
    public void FindById_Should_Return_Null_When_id_Does_Not_Exist()
    {
        var result = _notificationRepository.FindById(99);
        
        Assert.IsNull(result, "The result should be null for a nonexistent message.");
    }
    
    [TestMethod]
    public void FindById_Should_Return_Correct()
    {
        var notification = new Notification
        {
            Id = 1,
            Message = "Notification 1",
            User = _user
        };
        _notificationRepository.Add(notification);
        var result = _notificationRepository.FindById(1);
        
        Assert.AreEqual(result, notification);
    }
    
    [TestMethod]
    public void Add_Notification_Should_Maintain_User_Relationship()
    {
        var notification = new Notification
        {
            Message = "Notification with User",
            User = _user
        };
        
        var result = _notificationRepository.Add(notification);
        
        Assert.IsNotNull(result.User, "The associated user should not be null.");
        Assert.AreEqual(_user.Id, result.User.Id, "The user ID of the associated user does not match.");
    }
    
    [TestMethod]
    public void Add_Notification_Should_Handle_Special_Characters_In_Message()
    {
        var notification = new Notification
        {
            Message = "Special Characters: @#$%^&*()_+{}|:\"<>?",
            User = _user
        };
        
        var result = _notificationRepository.Add(notification);
        Assert.AreEqual("Special Characters: @#$%^&*()_+{}|:\"<>?", result.Message, "The special characters in the message should be preserved.");
    }
    
}