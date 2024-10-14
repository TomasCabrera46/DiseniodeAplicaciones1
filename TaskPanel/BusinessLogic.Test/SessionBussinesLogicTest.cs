using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using BusinessLogic;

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
        _sessionLogic.Login("emailadmin@gmail.com", "Gg8-ttttt");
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
    [ExpectedException(typeof(SessionLogicException))]

    public void LoginWrongEmailAndPassword()
    {
        _sessionLogic.Login("Fakeemailadmin@gmail.com", "fakeGg8-ttttt");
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