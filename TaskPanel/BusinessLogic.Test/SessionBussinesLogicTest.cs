using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using Microsoft.EntityFrameworkCore;
using Dtos;

namespace BusinessLogic.Test;

[TestClass]
public class SessionBusinessLogicTest
{
    private UserRepositoryMemory _userRepository;
    private SessionBusinessLogic _sessionLogic;
    private SessionRepository _sessionRepository;
    private SqlContext _context;
    private User _admin;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        _userRepository = new UserRepositoryMemory(_context);
        _sessionRepository = new SessionRepository();
        _sessionLogic = new SessionBusinessLogic(_userRepository, _sessionRepository);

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

        _userRepository.Add(_admin);
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void Login()
    {
        var dto = new UserDto
        {
            Email = "juan.smith@domain.com",
            Password = "Passw-123"
        };

        _sessionLogic.Login(dto);
        Assert.IsTrue(_sessionLogic.CheckSession(), "The session should be active after a successful login.");
    }

    [TestMethod]
    public void Logout()
    {
        Login();
        _sessionLogic.Logout();
        Assert.IsFalse(_sessionLogic.CheckSession(), "The session should be closed after logout.");
    }

    [TestMethod]
    public void LogoutWithLoginFirst()
    {
        Login();
        _sessionLogic.Logout();
        Assert.IsFalse(_sessionLogic.CheckSession());
    }

    [TestMethod]
    [ExpectedException(typeof(SessionLogicException))]
    public void LoginWrongEmail()
    {
        var dto = new UserDto
        {
            Email = "wrong.email@domain.com",
            Password = "Passw-123"
        };

        _sessionLogic.Login(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(SessionLogicException))]
    public void LoginWrongPassword()
    {
        UserDto dto = new UserDto
        {
            Email = "juan.smith@domain.com",
            Password = "WrongPass-123"
        };

        _sessionLogic.Login(dto);
        bool result = _sessionLogic.CheckSession();
        Assert.IsFalse(result);
    }

    [TestMethod]
    [ExpectedException(typeof(SessionLogicException))]
    public void LoginWrongEmailAndPassword()
    {
        UserDto dto = new UserDto
        {
            Email = "nonexistent.email@domain.com",
            Password = "WrongPass-123"
        };

        _sessionLogic.Login(dto);
        bool result = _sessionLogic.CheckSession();
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetLoggedUser()
    {
        Login();
        var user = _sessionLogic.GetSessionUser();
        Assert.IsNotNull(user, "There should be a logged-in user.");
        Assert.AreEqual("juan.smith@domain.com", user.EmailAddress, "The email of the logged-in user does not match.");
    }

    [TestMethod]
    public void GetLoggedUserWithLogin()
    {
        Login();
        var user = _sessionLogic.GetSessionUser();
        Assert.IsNotNull(user, "There should be a logged-in user.");
        Assert.AreEqual(_admin.EmailAddress, user.EmailAddress, "The logged-in user does not match the expected user.");
    }

    [TestMethod]
    public void CheckSessionWithLogin()
    {
        Logout();
        bool logged = _sessionLogic.CheckSession();
        Assert.IsFalse(logged);
    }

    [TestMethod]
    public void CheckSession()
    {
        Login();
        bool logged = _sessionLogic.CheckSession();
        Assert.IsTrue(logged);
    }
}
