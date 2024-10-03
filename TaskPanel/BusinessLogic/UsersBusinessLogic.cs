using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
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
        return _userrepository.GetList();
    }
    
    public bool CheckPermissionsAdmin(User user)
    {
        string rol = user.Rol;
        if (rol != "administrator")
        { 
             throw new UserLogicException("Only administrators can register users.");
        }

        return true;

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
     
 
   public void Update(User modifyingUser, User userModify, string newName, string newLastname, string newEmail, DateTime newBirthDate, string newPassword)
{
    var userToModify = _userrepository.FindByParameter(userModify.EmailAddress);
    if (userToModify == null)
    {
        throw new ArgumentException("El usuario no existe.");
    }

    bool isAdmin = CheckPermissionsAdmin(modifyingUser);

    if (!isAdmin && userToModify.EmailAddress != modifyingUser.EmailAddress)
    {
        throw new UserLogicException("Un usuario no administrador solo puede modificar sus propios datos.");
    }

    try
    {
        userToModify.Name = newName;
        userToModify.LastName = newLastname;
        userToModify.DateOfBirth = newBirthDate;
        userToModify.Password = newPassword;

        if (isAdmin)
        {
            userToModify.EmailAddress = newEmail;
        }
    }
    catch (Exception ex)
    {
        throw new InvalidOperationException("Error al modificar el usuario: " + ex.Message, ex);
    }
}


}