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

    public string AddUser(User administrator, UserDto newUser)
    {
       CheckPermissionsAdmin(administrator);
       var result = ConvertDtoToDomain(newUser);

       if (result.ConvertedUser != null)
       {
           User newU = result.ConvertedUser;
           _userrepository.Add(newU);
           return "";
       }
       else
       {
           string errorMessage = result.ErrorMessage;
           Console.WriteLine(errorMessage);
           return errorMessage;
       }
    }
     
    public User UnsubscribeUsers(User administrator, User userADelete)
    {
        CheckPermissionsAdmin(administrator);
        _userrepository.Remove(userADelete);
        return userADelete;
    }
     
 
    public void Update(User administrator, User userModify, string? newName = null, string? newLastname = null, string? newEmail = null, DateTime? newBirthDate = null, string? newPassword = null)
    {
        User userToModify = _userrepository.FindByParameter(userModify.EmailAddress);
        if (userToModify == null)
        {
            throw new UserLogicException("El usuario no existe.");
        }

        bool isAdmin = CheckPermissionsAdmin(administrator);
        
        if (!isAdmin && userToModify.EmailAddress.ToLower() != administrator.EmailAddress.ToLower())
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

    public UserDto FindUserByEmail(User admin, string email)
    {
        User user = _userrepository.FindByParameter(email);
        return ConvertToDto(user);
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
    
    public (User? ConvertedUser, string? ErrorMessage) ConvertDtoToDomain(UserDto user)
    {
        try
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "El objeto UserDto no puede ser nulo.");
            }

            return (new User
            {
                Name = user.Name,
                LastName = user.LastName,
                EmailAddress = user.Email,
                DateOfBirth = user.DateOfBirth,
                Password = user.Password,
                Rol = user.Rol
            }, null);
        }
        catch (Exception ex)
        {
            // Captura cualquier excepción y devuelve el mensaje de error
            return (null, $"Error al convertir UserDto a User: {ex.Message}");
        }
    }


}