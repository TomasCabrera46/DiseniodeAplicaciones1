using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using Dtos;

namespace BusinessLogic;

public class UsersBusinessLogic
{
    private readonly IRepository<User, String> _userRepository;
    private readonly IRepository<Bin, String> _binRepository;


    public UsersBusinessLogic(IRepository<User, String> userRepository, IRepository<Bin, String> binRepository)
    {
        _userRepository = userRepository;
        _binRepository = binRepository;
    }

    public UsersBusinessLogic(UserRepositoryMemory userRepository)
    {
        throw new NotImplementedException();
    }


    public List<User> GetListUsers(User user)
    {
        if (user.IsAdmin)
        {
            return _userRepository.GetList().ToList();
        }else{
            return new List<User>(){user};
        }
    }
    
    public List<UserDto> GetListUsersDto(User user)
    {
        List<User> users = GetListUsers(user);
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
    
    public void AddUser(User administrator, UserDto newUser)
    {
        CheckPermissionsAdmin(administrator);

        if (newUser == null)
            throw new UserLogicException("Please fill in the user inputs.");
    
        User user = ConvertDtoToDomain(newUser);
        _userRepository.Add(user);

        // Guardar el Bin y asignarlo al usuario
        var userBin = new Bin { UserId = user.Id };
        _binRepository.Add(userBin); // Guardamos el Bin primero
        user.binUser = userBin;
        _userRepository.Update(user); // Luego actualizamos el usuario con el Bin asignado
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