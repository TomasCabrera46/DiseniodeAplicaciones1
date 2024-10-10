using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;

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
        UserDto user = new UserDto()
        {
            Email = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

        /*String adduser = _userLogic.AddUser(administrator,user);
        
        Assert.AreEqual(user,adduser);*/
    }
    
    [TestMethod]
    public void RegisterUsersUserNoAdministratorThrowsException()
    {
        UserDto user = new UserDto()
        {
            Email = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));

        Assert.ThrowsException<UserLogicException>(() => { _userLogic.AddUser(administrator, user);});    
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
        
        //_userLogic.UnsubscribeUsers(administrator, user);
    }
    
    /*[TestMethod]
    public void UnsubscribeUsersAdministratorUserDeleteUserCorrectly()
    {
        UserDto userDelete = new UserDto()
        {
            Email = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User administrator = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

        _userLogic.AddUser(administrator, userDelete);

        User userDel = _userLogic.ConvertDtoToDomain(userDelete);

        _userLogic.UnsubscribeUsers(administrator, userDelete);

        Assert.IsFalse(_userLogic.GetListUsers(administrator).Contains(userDelete));
    }*/
    
    /*[TestMethod]
    [ExpectedException(typeof(UserLogicException))]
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
        
        _userLogic.AddUser(admin, userSame);
        
        User userNoAdmin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.Update(userSame, userSame, "newName", "newLastname", "newEmail@example.com",
            new DateTime(2003, 1, 1), "Gg8-tttttA");
    }*/
    
    /*[TestMethod]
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
        
        _userLogic.AddUser(admin, userSame);
        
        User? user = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));

        var userNoAdmin = _userRepository.GetAll().FirstOrDefault(u => u.EmailAddress.ToLower().Equals("userSame@gmail.com".ToLower()));

            _userLogic.Update(userNoAdmin, userSame, "newName", "newLastname", "newEmail@example.com",
                new DateTime(2003, 1, 1), "Gg8-tttttA");
    }*/
    
    /*[TestMethod]
    public void ModifyUsersUserAdministrator()
    {
        UserDto user = new UserDto()
        {
            Email = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User admin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("Administrator", StringComparison.OrdinalIgnoreCase));

        
        _userLogic.AddUser(admin, user);
        
        User userNoAdmin = _userRepository.GetAll().FirstOrDefault(u => u.Rol.Equals("User", StringComparison.OrdinalIgnoreCase));
        
        _userLogic.Update(admin, user, "newName", "newLastname", "newEmail@example.com",
            new DateTime(2003, 1, 1), "Gg8-tttttA");
    }*/
    

        /*
        [TestMethod]
        public void UpdateUserCorrectlyUpdatesName()
        {
            User admin = UserRepositoryMemory.userPreLoad[0];
            User user = UserRepositoryMemory.userPreLoad[1];
            string newName = "Nuevo Nombre";

            _userLogic.Update(admin, user, newName: newName);

            Assert.AreEqual(newName, user.Name);
        }

        [TestMethod]
        public void UpdateUserCorrectlyUpdatesMultipleFields()
        {
            // Arrange
            User admin = UserRepositoryMemory.userPreLoad[0];
            User user = UserRepositoryMemory.userPreLoad[1];
            string newName = "Nuevo Nombre";
            string newLastname = "Nuevo Apellido";
            DateTime newBirthDate = new DateTime(1990, 1, 1);

            
            _userLogic.Update(admin, user, newName: newName, newLastname: newLastname, newBirthDate: newBirthDate);

            Assert.AreEqual(newName, user.Name);
            Assert.AreEqual(newLastname, user.LastName);
            Assert.AreEqual(newBirthDate, user.DateOfBirth);
        }
        */

        /*
        [TestMethod]
        public void UpdateUserNonAdminUserThrowsException()
        {
            // Arrange
            User nonAdmin = UserRepositoryMemory.userPreLoad[1];;
            User user = new User()
            {
                EmailAddress = "user@gmail.com",
                Name = "User",
                LastName = "LastName",
                Password = "Gg8-ttttt",
                DateOfBirth = new DateTime(1990, 1, 1),
                Rol = "user"
            };            
            
            string newName = "Nuevo Nombre";

            Assert.ThrowsException<UserLogicException>(() => { _userLogic.Update(nonAdmin, user, newName: newName);});    

            

        }*/
    }


   