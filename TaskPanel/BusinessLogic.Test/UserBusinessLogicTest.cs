using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class UserBusinessLogicTest
{
    private BinRepositoryMemory _binRepository;
    private SqlContext _context;
    private UserDto _userDto;
    private UsersBusinessLogic _userLogic;
    private User _userNormal;
    private User _userNormal2;
    private UserRepositoryMemory _userRepository;


    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        _userRepository = new UserRepositoryMemory(_context);
        _binRepository = new BinRepositoryMemory(_context);
        _userLogic = new UsersBusinessLogic(_userRepository, _binRepository);


        _userDto = new UserDto
        {
            Name = "John",
            LastName = "Doe",
            Email = "john.doe@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };

        _userNormal = new User
        {
            Name = "Juan",
            LastName = "Smith",
            EmailAddress = "juan.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        _userNormal2 = new User
        {
            Name = "Julieta",
            LastName = "Smith",
            EmailAddress = "julieta.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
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
        var nonAdminUser = new User { Rol = "user" };
        _userLogic.CheckPermissionsAdmin(nonAdminUser);
    }

    [TestMethod]
    public void CheckPermissionsAdminAdminUser()
    {
        var adminUser = new User { Rol = "administrator" };
        _userLogic.CheckPermissionsAdmin(adminUser);
    }

    [TestMethod]
    public void AddUserAdminUser()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };

        _userLogic.AddUser(adminUser, _userDto);

        var addedUser = _userLogic.FindUserByEmail("john.doe@domain.com");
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
        var nonAdminUser = new User { Rol = "user", EmailAddress = "user@domain.com" };


        _userLogic.AddUser(nonAdminUser, _userDto);
    }

    [TestMethod]
    public void UpdateAdminUser()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        _userRepository.Add(_userNormal);
        _userLogic.AddUser(adminUser, _userDto);
        _userLogic.Update(adminUser, _userDto);
        var updatedUser = _userLogic.FindUserByEmail("john.doe@domain.com");
        Assert.AreEqual("Doe", updatedUser.LastName);
        Assert.AreEqual("Passw-123", updatedUser.Password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UpdateNonAdminUserThrowException()
    {
        var nonAdminUser = new User { Rol = "user", EmailAddress = "nonadmin@domain.com" };
        _userRepository.Add(_userNormal);
        _userLogic.Update(nonAdminUser, _userDto);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void DeleteUserNonAdminUserThrowException()
    {
        var nonAdminUser = new User { Rol = "user", EmailAddress = "regular@domain.com" };
        _userRepository.Add(_userNormal);
        _userLogic.DeleteUser(nonAdminUser, _userNormal.EmailAddress);
    }

    [TestMethod]
    public void DeleteUserAdminUser()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        _userRepository.Add(_userNormal);
        _userLogic.DeleteUser(adminUser, _userNormal.EmailAddress);
        var result = _userLogic.FindUserByEmail(_userNormal.EmailAddress);
        Assert.IsNull(result);
    }


    [TestMethod]
    public void ConvertToDtoUser()
    {
        var userDto = _userLogic.ConvertToDto(_userNormal);
        Assert.IsNotNull(userDto);
        Assert.AreEqual("Juan", userDto.Name);
        Assert.AreEqual("Smith", userDto.LastName);
        Assert.AreEqual("juan.smith@domain.com", userDto.Email);
    }

    [TestMethod]
    public void ConvertDtoToDomainUserDto()
    {
        var user = _userLogic.ConvertDtoToDomain(_userDto);
        Assert.IsNotNull(user);
        Assert.AreEqual("John", user.Name);
        Assert.AreEqual("Doe", user.LastName);
        Assert.AreEqual("john.doe@domain.com", user.EmailAddress);
    }

    [TestMethod]
    public void ConvertToDtoNullUserReturnsNull()
    {
        var result = _userLogic.ConvertToDto(null);
        Assert.IsNull(result);
    }


    [TestMethod]
    public void GetListUsersAdminUser()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        _userRepository.Add(_userNormal);
        _userRepository.Add(_userNormal2);
        var result = _userLogic.GetListUsers(adminUser);
        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void GetListUsersDtoAdminUser()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        _userRepository.Add(_userNormal);
        _userRepository.Add(_userNormal2);
        var result = _userLogic.GetListUsersDto(adminUser);
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Juan", result[0].Name);
        Assert.AreEqual("Julieta", result[1].Name);
    }

    [TestMethod]
    public void GetListUsersDtoNoUsers()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        var result = _userLogic.GetListUsersDto(adminUser);
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GetListUsersDtoNonAdminUserThrowsException()
    {
        var nonAdminUser = new User { Rol = "user", EmailAddress = "user@domain.com" };
        _userLogic.GetListUsersDto(nonAdminUser);
    }

    [TestMethod]
    public void GetListUsersDtoConvertListToDtoReturnsNull()
    {
        var adminUser = new User { Rol = "administrator", EmailAddress = "admin@domain.com" };
        var result = _userLogic.GetListUsersDto(adminUser);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void ConvertListToDtoValidUserList()
    {
        var users = new List<User>
        {
            new() { Name = "John", LastName = "Doe", EmailAddress = "john.doe@domain.com" },
            new() { Name = "Jane", LastName = "Smith", EmailAddress = "jane.smith@domain.com" }
        };

        var result = _userLogic.ConvertListToDto(users);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("John", result[0].Name);
        Assert.AreEqual("Jane", result[1].Name);
    }

    [TestMethod]
    public void ConvertListToDtoEmptyUserList()
    {
        var users = new List<User>();

        var result = _userLogic.ConvertListToDto(users);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void Update_AdminUpdatesAnotherUserThrowExceptionIfNonAdmin()
    {
        var nonAdminUser = new User { Rol = "user", EmailAddress = "nonadmin@domain.com" };
        var updatedUserDto = new UserDto { Email = "john.doe@domain.com" };

        _userLogic.Update(nonAdminUser, updatedUserDto);
    }
}