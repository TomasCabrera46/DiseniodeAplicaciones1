using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class UsersBusinessLogic
{
    private readonly IRepository<Bin, string> _binRepository;
    private readonly IRepository<User, string> _userRepository;


    public UsersBusinessLogic(IRepository<User, string> userRepository, IRepository<Bin, string> binRepository)
    {
        _userRepository = userRepository;
        _binRepository = binRepository;
    }
    

    public List<User> GetListUsers(User user)
    {
        if (user.IsAdmin)
            return _userRepository.GetList().ToList();
        return new List<User> { user };
    }

    public List<UserDto> GetListUsersDto(User user)
    {
        var users = GetListUsers(user);
        return ConvertListToDto(users);
    }

    public void CheckPermissionsAdmin(User user)
    {
        var rol = user.Rol;
        if (rol != "administrator") throw new UserLogicException("Only administrators can perform this action.");
    }

    public void AddUser(User administrator, UserDto newUser)
    {
        CheckPermissionsAdmin(administrator);

        if (newUser == null)
            throw new UserLogicException("Please fill in the user inputs.");

        var user = ConvertDtoToDomain(newUser);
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
        var userToDelete = FindUserByEmail(email);
        if (userToDelete == null)
            throw new UserLogicException("User not found.");
        _userRepository.Remove(userToDelete);
    }


    public void Update(User administrator, UserDto updatedUser)
    {
        var userToModify = _userRepository.FindByParameter(updatedUser.Email);
        if (userToModify != null)
        {
            if (userToModify.EmailAddress.ToLower() != administrator.EmailAddress.ToLower())
                CheckPermissionsAdmin(administrator);

            userToModify.Name = updatedUser.Name;
            userToModify.LastName = updatedUser.LastName;
            userToModify.DateOfBirth = updatedUser.DateOfBirth;
            userToModify.Password = updatedUser.Password;
            _userRepository.Update(userToModify);
        }
        else
        {
            throw new UserLogicException("User does not exist.");
        }
    }

    public User FindUserByEmail(string email)
    {
        var user = _userRepository.FindByParameter(email);
        return user;
    }

    public List<UserDto> ConvertListToDto(List<User> users)
    {
        var usersDtos = new List<UserDto>();
        foreach (var user in users)
        {
            var temp = ConvertToDto(user);
            usersDtos.Add(temp);
        }

        return usersDtos;
    }

    public UserDto ConvertToDto(User user)
    {
        if (user == null) return null;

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
        if (user == null) throw new ArgumentNullException(nameof(user), "Object UserDto can not be null.");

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