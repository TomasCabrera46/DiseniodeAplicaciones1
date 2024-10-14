using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using Dtos;

namespace BusinessLogic;

public class UsersBusinessLogic
{
    private readonly IRepository<User, String> _userRepository;

    public UsersBusinessLogic(IRepository<User, String> userRepository)
    {
        _userRepository = userRepository;
    }

    public List<User> GetListUsers(User user)
    {
        try
        {
            CheckPermissionsAdmin(user);
            return _userRepository.GetList().ToList();
        }
        catch (Exception e)
        {
            return new List<User>(){user};
        }
    }
    
    public List<UserDto> GetListUsersDto(User user)
    {
        List<User> users = _userRepository.GetList().ToList();
        return ConvertListToDto(users);
    }

    public void CheckPermissionsAdmin(User user)
    {
        string rol = user.Rol;
        if (rol != "administrator")
        {
            throw new UserLogicException("Only administrators can perform this action.");
        }
    }
    
    public void AddUser(User administrator, UserDto newUser) // revisar test
    {
        CheckPermissionsAdmin(administrator);
        User user = ConvertDtoToDomain(newUser);
        _userRepository.Add(user);
    }

    public void DeleteUser(User administrator, string email)
    {
        CheckPermissionsAdmin(administrator);
        User userToDelete = FindUserByEmail(email);
        if (userToDelete == null)
            throw new UserLogicException("User not found.");
        _userRepository.Remove(userToDelete);
    }


    public void Update(User administrator, UserDto updatedUser)
    {
        User userToModify = _userRepository.FindByParameter(updatedUser.Email);
        if (userToModify != null)
        {
            if (userToModify.EmailAddress.ToLower() != administrator.EmailAddress.ToLower())
            {
                CheckPermissionsAdmin(administrator);
            }

            userToModify.Name = updatedUser.Name;
            userToModify.LastName = updatedUser.LastName;
            userToModify.DateOfBirth = updatedUser.DateOfBirth;
            userToModify.Password = updatedUser.Password;
            //_userRepository.Update(userToModify);
        }
        else
        {
            throw new UserLogicException("User does not exist.");
        }
    }
    public User FindUserByEmail(string email)
    {
        User user = _userRepository.FindByParameter(email);
        return user;
    }

    public List<UserDto> ConvertListToDto(List<User> users)
    {
        List<UserDto> usersDtos = new List<UserDto>();
        foreach (var user in users)
        {
            UserDto temp = ConvertToDto(user);
            usersDtos.Add(temp);
        }

        return usersDtos;
    }

    public UserDto ConvertToDto(User user)
    {
        if (user == null)
        {
            return null;
        }

        return new UserDto
        {
            Name = user.Name,
            LastName = user.LastName,
            Email = user.EmailAddress,
            DateOfBirth = user.DateOfBirth,
            Password = user.Password,
            Rol = user.Rol
        };
    }

    public User? ConvertDtoToDomain(UserDto user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "Object UserDto can not be null.");
        }

        return new User
        {
            Name = user.Name,
            LastName = user.LastName,
            EmailAddress = user.Email,
            DateOfBirth = user.DateOfBirth,
            Password = user.Password,
            Rol = user.Rol
        };
    }
}