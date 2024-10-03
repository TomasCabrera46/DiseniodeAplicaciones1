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
    public void logout()
    {
        _sessionLogic.Logout();
    }
    
    [TestMethod]
    public void Login()
    {
        bool result = _sessionLogic.Login("emailadmin@gmail.com", "Gg8-ttttt");
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void getLoggesUser()
    {
        User user = _sessionLogic.GetSessionUser();
        Assert.IsNull(user);
    }
    
    [TestMethod]
    public void checkSession()
    {
          bool logged = _sessionLogic.CheckSession();
          Assert.IsFalse(logged);
    }
}