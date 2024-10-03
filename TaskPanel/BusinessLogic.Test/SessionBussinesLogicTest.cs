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
        _sessionLogic.logout();
    }
    
    [TestMethod]
    public void login()
    {
        _sessionLogic.login('admin@gmail.com', 'password');
    }

    [TestMethod]
    public void getLoggesUser()
    {
        _sessionLogic.GetSessionUser();
    }
    
    [TestMethod]
    public void checkSession()
    {
          bool logged = _sessionLogic.checkSession();
          Assert.IsFalse(logged);
    }
}