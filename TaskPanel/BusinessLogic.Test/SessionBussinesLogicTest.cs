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
       // _sessionLogic = new SessionBusinessLogic(_userRepository);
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
        bool result = _sessionLogic.Login("emailadmin@gmail.com", "Gg8-ttttt");
        Assert.IsTrue(result);
    }
    [TestMethod]
    
    public void LoginWrongEmail()
    {
        bool result = _sessionLogic.Login("emailfake@gmail.com", "Gg8-ttttt");
        Assert.IsTrue(result);
    }
    [TestMethod]
    
    public void LoginWrongPassword()
    {
        bool result = _sessionLogic.Login("emailadmin@gmail.com", "password");
        Assert.IsFalse(result);
    }
    [TestMethod]
    
    public void LoginWrongEmailAndPassword()
    {
        bool result = _sessionLogic.Login("Fakeemailadmin@gmail.com", "fakeGg8-ttttt");
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetLoggesUser()
    {
        User user = _sessionLogic.GetSessionUser();
        Assert.IsNull(user);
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