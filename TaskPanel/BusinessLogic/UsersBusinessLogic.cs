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
             //throw new UserLogicException("Only administrators.");
             return false;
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
     
 
    public string Update(User administrator, UserDto updatedUser)
    {
        string errorMessage = string.Empty;
        bool isAdmin = CheckPermissionsAdmin(administrator);
        User userToModify = _userrepository.FindByParameter(updatedUser.Email);
        if (isAdmin || (!isAdmin && userToModify.EmailAddress.ToLower() == administrator.EmailAddress.ToLower()))
        {
            if (userToModify != null)
            {
                    try
                    {
                        userToModify.Name = updatedUser.Name;
                        userToModify.LastName = updatedUser.LastName;
                        userToModify.DateOfBirth = updatedUser.DateOfBirth;
                        userToModify.Password = updatedUser.Password;
                        //_userrepository.Update(userToModify);
                    }
                    catch (Exception ex)
                    {
                        errorMessage = $"Error updating user {updatedUser.Email}: {ex.Message}";
                    }
            }
            else
            {
                errorMessage = "User does not exist.";
            }
        }
        else
        {
            errorMessage = "Please Login is an administrator or modify you own user.";
        }
        
        return errorMessage;
    }
    
    /*public string UpdateUser(List<User> users, UserDto userDto)
    {
        string errorMessage = string.Empty;

        // Buscar al usuario en la lista por su email (asumiendo que es único)
        var userToUpdate = users.FirstOrDefault(u => u.Email == userDto.Email);

        if (userToUpdate != null)
        {
            try
            {
                // Actualizar las propiedades de User con los valores de UserDto
                userToUpdate.Name = userDto.Name;
                userToUpdate.LastName = userDto.LastName;
                userToUpdate.DateOfBirth = userDto.DateOfBirth;
                userToUpdate.Password = userDto.Password;

                Console.WriteLine($"User {userDto.Email} updated successfully.");
            }
            catch (Exception ex)
            {
                // Almacenar el mensaje de error en errorMessage
                errorMessage = $"Error updating user {userDto.Email}: {ex.Message}";
            }
        }
        else
        {
            errorMessage = $"User with email {userDto.Email} not found.";
        }

        return errorMessage; // Retornar el mensaje de error (si existe), o una cadena vacía si no hubo errores
    }*/


    public User FindUserByEmail( string email)
    {
        User user = _userrepository.FindByParameter(email);
        return user;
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