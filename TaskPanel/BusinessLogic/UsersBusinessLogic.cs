using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using Dtos;
namespace BusinessLogic;

public class UsersBusinessLogic
{
    private readonly IRepository<User,String> _userrepository;
    
    public UsersBusinessLogic(IRepository<User,String> userRepository)
    {
        _userrepository = userRepository;
    }
    
    public IList<User> GetListUsers(User user)
    {
        if (user.Rol != "administrator")
        {
            throw new UnauthorizedAccessException("Only administrators can register users.");
        }

        //List<User> users;
        
        return _userrepository.GetList();
    }
    
    public bool CheckPermissionsAdmin(User user)
    {
        string rol = user.Rol;
        if (rol != "administrator")
        { 
             throw new UserLogicException("Only administrators.");
        }

        return true;

    }

    public User AddUser(User administrator, User newUser)
    {
       CheckPermissionsAdmin(administrator);
            _userrepository.Add(newUser);
            return newUser;
    }
     
    public User UnsubscribeUsers(User administrator, User userADelete)
    {
        CheckPermissionsAdmin(administrator);
        _userrepository.Remove(userADelete);
        return userADelete;
    }
     
 
    public void Update(User modifyingUser, User userModify, string? newName = null, string? newLastname = null, string? newEmail = null, DateTime? newBirthDate = null, string? newPassword = null)
    {
        User userToModify = _userrepository.FindByParameter(userModify.EmailAddress);
        if (userToModify == null)
        {
            throw new UserLogicException("El usuario no existe.");
        }

        bool isAdmin = CheckPermissionsAdmin(modifyingUser);
        
        if (!isAdmin && userToModify.EmailAddress.ToLower() != modifyingUser.EmailAddress.ToLower())
        {
            throw new UserLogicException("Un usuario no administrador solo puede modificar sus propios datos.");
        }

        try
        {
            if (newName != null)
            {
                userToModify.Name = newName;
            }

            if (newLastname != null)
            {
                userToModify.LastName = newLastname;
            }

            if (newBirthDate.HasValue)
            {
                userToModify.DateOfBirth = newBirthDate.Value;
            }

            if (newPassword != null)
            {
                userToModify.Password = newPassword;
            }

            if (isAdmin && newEmail != null)
            {
                userToModify.EmailAddress = newEmail;
            }

            _userrepository.Update(userToModify);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error al modificar el usuario: " + ex.Message, ex);
        }
    }

    public List<UserDto> ConvertListToDto(List<User>  users)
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

}