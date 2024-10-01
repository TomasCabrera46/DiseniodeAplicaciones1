using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
namespace BusinessLogic;

public class UsersBusinessLogic
{
    private readonly IRepository<User> _userrepository;
    
    public UsersBusinessLogic(IRepository<User> userRepository)
    {
        _userrepository = userRepository;
    }
    
    public IList<User> GetListUsers(User user)
    {
        if (user.Rol != "administrator")
        {
            throw new UnauthorizedAccessException("Only administrators can register users.");
        }
        return _userrepository.GetList();
    }
    
    public void CheckPermissionsAdmin(User user)
    {
        if (user.Rol != "administrator")
        {
            throw new UserLogicException("Only administrators can perform this operation.");
        }
    }

    public User Add(User administrator, User newUser)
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
     
 
    /*public void ModifyUsers (User admin, User existingUser, string newName, string newLastname, string newEmail, DateTime newBirthDate, string newPassword)
    {
        // Verificar permisos
        CheckPermissionsAdmin(admin);

        // Encontrar el usuario a modificar
        var userToModify = _userrepository.FindByParameter(existingUser);
        if (userToModify == null)
        {
            throw new ArgumentException("El usuario no existe.");
        }

        try
        {
            // Establecer los nuevos valores (los setters harán las validaciones automáticamente)
            userToModify.Name = newName;
            userToModify.LastName = newLastname;
            userToModify.EmailAddress = newEmail;
            userToModify.DateOfBirth = newBirthDate;
            userToModify.Password = newPassword;
        }
        catch (Exception ex)
        {
            // Capturar la excepción y lanzar una nueva o manejarla según lo que necesites
            throw new InvalidOperationException("Error al modificar el usuario: " + ex.Message,ex);
        }*/
    }

}