
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;
using Repository;
using BusinessLogic;

namespace BusinessLogic.Test;
using Repository;
using BusinessLogic;

[TestClass]
public class UserBusinessLogicTest
{
    private UserRepositoryMemory _userRepository;
    private UsersBusinessLogic _userLogic;
    private BinRepositoryMemory _binRepository;
    private SqlContext _context;

    
    
    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;
        
        _context = new SqlContext(options);
        _userRepository = new UserRepositoryMemory(_context);
        _binRepository = new BinRepositoryMemory(_context);
        _userLogic = new UsersBusinessLogic(_userRepository, _binRepository);


    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void CheckPermissionsAdminNonAdminUserThrowException()
    {
        User nonAdminUser = new User { Rol = "user" };

        _userLogic.CheckPermissionsAdmin(nonAdminUser);

    }

    [TestMethod]
    public void CheckPermissionsAdminAdminUser()
    {
        User adminUser = new User { Rol = "administrator" };

        _userLogic.CheckPermissionsAdmin(adminUser);
    }
    
    [TestMethod]
    public void AddUserAdminUser()
    {
        User adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        UserDto newUserDto = new UserDto
        {
            Name = "John",
            LastName = "Doe",
            Email = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-ttttt",
            Rol = "user"
        };

        _userLogic.AddUser(adminUser, newUserDto);

        User addedUser = _userLogic.FindUserByEmail("john.doe@domain.com");
        Assert.IsNotNull(addedUser);
        Assert.AreEqual("John", addedUser.Name);
        Assert.AreEqual("Doe", addedUser.LastName);
        Assert.AreEqual("john.doe@domain.com", addedUser.EmailAddress);
        Assert.AreEqual(new DateTime(1990, 1, 1), addedUser.DateOfBirth);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void AddUserNonAdminUserThrowException()
    {
        User nonAdminUser = new User { Rol = "user", EmailAddress = "user@domain.com" };
        UserDto newUserDto = new UserDto
        {
            Name = "John",
            LastName = "Doe",
            Email = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-ttttt",
            Rol = "user"
        };

        _userLogic.AddUser(nonAdminUser, newUserDto);

    } 
    
    [TestMethod]
    public void UpdateAdminUser()
    {
        User adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        User existingUser = new User
        {
            Name = "John",
            LastName = "Doe",
            EmailAddress = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-ttttt",
            Rol = "user"
        };
        _userRepository.Add(existingUser);

        UserDto updatedUserDto = new UserDto
        {
            Name = "John",
            LastName = "Smith",
            Email = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-tttttN",
            Rol = "user"
        };

        _userLogic.Update(adminUser, updatedUserDto);

        User updatedUser = _userLogic.FindUserByEmail("john.doe@domain.com");
        Assert.AreEqual("Smith", updatedUser.LastName);
        Assert.AreEqual("Gg8-tttttN", updatedUser.Password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UpdateNonAdminUserThrowException()
    {
        User nonAdminUser = new User { Rol = "user", EmailAddress = "nonadmin@domain.com" };
        User existingUser = new User
        {
            Name = "John",
            LastName = "Doe",
            EmailAddress = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-tttttN",
            Rol = "user"
        };
        _userRepository.Add(existingUser);

        UserDto updatedUserDto = new UserDto
        {
            Name = "John",
            LastName = "Smith",
            Email = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-tttttN",
            Rol = "user"
        };

        _userLogic.Update(nonAdminUser, updatedUserDto);

    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void DeleteUserNonAdminUserThrowException()
    {
        User nonAdminUser = new User { Rol = "user", EmailAddress = "regular@domain.com" };
        User userToDelete = new User { EmailAddress = "user@domain.com" };
        _userRepository.Add(userToDelete);

        _userLogic.DeleteUser(nonAdminUser, "user@domain.com");

    }

    [TestMethod]
    public void DeleteUserAdminUser()
    {
        User adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        User userToDelete = new User { EmailAddress = "user@domain.com" };
        _userRepository.Add(userToDelete);

        _userLogic.DeleteUser(adminUser, "user@domain.com");

        User result = _userLogic.FindUserByEmail("user@domain.com");
        Assert.IsNull(result);
    }
    
    
    [TestMethod]
    public void ConvertToDtoUser()
    {
        User user = new User
        {
            Name = "John",
            LastName = "Doe",
            EmailAddress = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-tttttN",
            Rol = "user"
        };

        UserDto userDto = _userLogic.ConvertToDto(user);

        Assert.IsNotNull(userDto);
        Assert.AreEqual("John", userDto.Name);
        Assert.AreEqual("Doe", userDto.LastName);
        Assert.AreEqual("john.doe@domain.com", userDto.Email);
    }

    [TestMethod]
    public void ConvertDtoToDomainUserDto()
    {
        UserDto userDto = new UserDto
        {
            Name = "John",
            LastName = "Doe",
            Email = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Gg8-tttttN",
            Rol = "user"
        };

        User user = _userLogic.ConvertDtoToDomain(userDto);

        Assert.IsNotNull(user);
        Assert.AreEqual("John", user.Name);
        Assert.AreEqual("Doe", user.LastName);
        Assert.AreEqual("john.doe@domain.com", user.EmailAddress);
    }
   
    [TestMethod]
    public void ConvertToDtoNullUserReturnsNull()
    {
        UserDto result = _userLogic.ConvertToDto(null);
        
        Assert.IsNull(result);
    }

    
    [TestMethod]
    public void GetListUsersAdminUser()
    {
        User adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        _userRepository.Add(new User { Name = "John", LastName = "Doe", EmailAddress = "john.doe@domain.com" });
        _userRepository.Add(new User { Name = "Jane", LastName = "Smith", EmailAddress = "jane.smith@domain.com" });


        
        List<User> result = _userLogic.GetListUsers(adminUser);

        Assert.AreEqual(4, result.Count);  
    }

    [TestMethod]
    public void GetListUsersDtoAdminUser()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        _userRepository.Add(new User { Name = "John", LastName = "Doe", EmailAddress = "john.doe@domain.com" });
        _userRepository.Add(new User { Name = "Jane", LastName = "Smith", EmailAddress = "jane.smith@domain.com" });

        List<UserDto> result = _userLogic.GetListUsersDto(adminUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(4, result.Count);
        Assert.AreEqual("John", result[2].Name);
        Assert.AreEqual("Jane", result[3].Name);
    }

    [TestMethod]
    public void GetListUsersDtoNoUsers()
    {
        User adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };

        List<UserDto> result = _userLogic.GetListUsersDto(adminUser);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void GetListUsersDtoNonAdminUserThrowsException()
    {
        User nonAdminUser = new User { Rol = "user", EmailAddress = "user@domain.com" };

        _userLogic.GetListUsersDto(nonAdminUser);
    }

    [TestMethod]
    public void GetListUsersDtoConvertListToDtoReturnsNull()
    {
        User adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };

        
        List<UserDto> result = _userLogic.GetListUsersDto(adminUser);

        Assert.IsNotNull(result);  
    }
    
    [TestMethod]
    public void ConvertListToDtoValidUserList()
    {
        var users = new List<User>
        {
            new User { Name = "John", LastName = "Doe", EmailAddress = "john.doe@domain.com" },
            new User { Name = "Jane", LastName = "Smith", EmailAddress = "jane.smith@domain.com" }
        };

        List<UserDto> result = _userLogic.ConvertListToDto(users);
        
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("John", result[0].Name);
        Assert.AreEqual("Jane", result[1].Name);
    }

    [TestMethod]
    public void ConvertListToDtoEmptyUserList()
    {
        List<User> users = new List<User>();

        List<UserDto> result = _userLogic.ConvertListToDto(users);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }
   
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void Update_AdminUpdatesAnotherUserThrowExceptionIfNonAdmin()
    {
        User nonAdminUser = new User { Rol = "user", EmailAddress = "nonadmin@domain.com" };
        UserDto updatedUserDto = new UserDto { Email = "john.doe@domain.com" };

        _userLogic.Update(nonAdminUser, updatedUserDto);
    }
}



   