using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using BusinessLogic;
using Dtos;

namespace BusinessLogic.Test;

[TestClass]
public class SessionBussinesLogicTest
{
    private UserRepositoryMemory _userRepository;
    private SessionBusinessLogic _sessionLogic;

    [TestInitialize]
    public void Setup()
    {
        _userRepository = new UserRepositoryMemory();
       _sessionLogic = new SessionBusinessLogic(_userRepository);
    }

    [TestMethod]
    public void Logout()
    {
        _sessionLogic.Logout();
    }

    [TestMethod]
    public void LogoutWithLoginFirst()
    {
        Login();
        _sessionLogic.Logout();
        Assert.IsFalse(_sessionLogic.CheckSession());
    }

    [TestMethod]
    public void Login()
    {
        UserDto dto = new UserDto
        {
            Email = "emailadmin@gmail.com",
            Password = "Gg8-ttttt"
        };
        _sessionLogic.Login(dto);
        bool result = _sessionLogic.CheckSession();
        Assert.IsTrue(result);
    }

    [TestMethod]
    
    [ExpectedException(typeof(SessionLogicException))]
    public void LoginWrongEmail()
    {
        _sessionLogic.Login("emailfake@gmail.com", "Gg8-ttttt");
        bool result = _sessionLogic.CheckSession();
        Assert.IsTrue(result);
    }
    [TestMethod]
    [ExpectedException(typeof(SessionLogicException))]
    public void LoginWrongPassword()
    {
        _sessionLogic.Login("emailadmin@gmail.com", "password");
        bool result = _sessionLogic.CheckSession();
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void LoginWrongPassword()
    {
        UserDto dto = new UserDto
        {
            Email = "emailadmin@gmail.com",
            Password = "Gg8-tttttXXX",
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
            Email = "XXXemailadmin@gmail.com",
            Password = "Gg8-tttttXXX",
        };
        _sessionLogic.Login(dto);
        bool result = _sessionLogic.CheckSession();
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetLoggesUser()
    {
        User user = _sessionLogic.GetSessionUser();
        Assert.IsNotNull(user);
    }

    [TestMethod]
    public void GetLoggedUserWithLogin()
    {
        User u = _userRepository.FindByParameter("emailadmin@gmail.com");
        Login();
        User user = _sessionLogic.GetSessionUser();
        Assert.IsNotNull(user);
        Assert.AreEqual(user, u);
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