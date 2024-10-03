using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using BusinessLogic;

namespace BusinessLogic.Test;
/*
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
    public void GetLoggesUser()
    {
        User user = _sessionLogic.GetSessionUser();
        Assert.IsNull(user);
    }
    
    [TestMethod]
    public void CheckSession()
    {
          bool logged = _sessionLogic.CheckSession();
          Assert.IsFalse(logged);
    }
}*/