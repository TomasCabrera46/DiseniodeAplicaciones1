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
            EmailAddress = "user@gmail.com",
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
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));

       _userLogic.Add(administrator,user);
    }
    
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UnsubscribeUsersUserNoAdministratorThrowsException()
    {
        User user = new User()
        {
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.UnsubscribeUsers(administrator, user);
    }
    
    [TestMethod]
    public void UnsubscribeUsersAdministratorUserDeleteUserCorrectly()
    {
        User userDelete = new User()
        {
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

        _userLogic.Add(administrator, userDelete);

        _userLogic.UnsubscribeUsers(administrator, userDelete);

        Assert.IsFalse(_userLogic.GetListUsers(administrator).Contains(userDelete));
    }
    
    [TestMethod]
    public void ModifyUsersUserNoAdministratorSameUser()
    {
        User userSame = new User()
        {
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User admin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.Add(admin, userSame);
        
        User userNoAdmin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.ModifyUsers(userSame, userSame, "newName", "newLastname", "newEmail@example.com",
            new DateTime(2003, 1, 1), "Gg8-tttttA");
    }
    
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void ModifyUsersUserNoAdministratorNoSameUserThrowException()
    {
        User userSame = new User()
        {
            EmailAddress = "userSame@gmail.com",
            Name = "UserSame",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User? admin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.Add(admin, userSame);
        
        User? user = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));

        
        User userNoAdmin = _userRepository.GetAll().FirstOrDefault(u => u.EmailAddress.Equals("emailuser@gmail.com".ToLower()));
        
        _userLogic.ModifyUsers(userNoAdmin, userSame, "newName", "newLastname", "newEmail@example.com",
            new DateTime(2003, 1, 1), "Gg8-tttttA");
    }
    
    [TestMethod]
    public void ModifyUsersUserAdministrator()
    {
        User user = new User()
        {
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User admin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

        
        _userLogic.Add(admin, user);
        
        User userNoAdmin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.ModifyUsers(admin, user, "newName", "newLastname", "newEmail@example.com",
            new DateTime(2003, 1, 1), "Gg8-tttttA");
    }


}   