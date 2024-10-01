using BusinessLogic.ExceptionBusinessLogic;
using Domain;

namespace BusinessLogic.Test;
using Repository;
using BusinessLogic;

[TestClass]
public class UserBusinessLogicTest
{
    private UserRepositoryMemory _userRepository;
    private UsersBusinessLogic _userLogic;
    
    
    [TestInitialize]
    public void Setup()
    {
        _userRepository = new UserRepositoryMemory();
        _userLogic = new UsersBusinessLogic(_userRepository);
    }
    
    [TestMethod]
    public void RegisterUsersAdministratorUserAddUserCorrectly()
    {
        User user = new User()
        {
            EmailAddress = "usuario@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

        User adduser = _userLogic.Add(administrator,user);
        
        Assert.AreEqual(user,adduser);
    }
    
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void RegisterUsersUserNoAdministratorThrowsException()
    {
        User user = new User()
        {
            EmailAddress = "usuario@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));

        User adduser = _userLogic.Add(administrator,user);
    }
    
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UnsubscribeUsersUserNoAdministratorThrowsException()
    {
        User user = new User()
        {
            EmailAddress = "usuario@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));
        
        user.UnsubscribeUsers(user, administrator);
    }
}   