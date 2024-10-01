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
     
    /*public void ModifyUsers(User user, User existinguser, string newName, string newLastname, string newEmail, DateTime newBirthDate, string newPassword)
    {
        CheckPermissionsAdmin(user);
        var userAModify = ListUser.Find(u => u.EmailAddress == existinguser.EmailAddress);
        if (userAModify != null)
        {
            ValidateName(newName);
            ValidateLastName(newLastname);
            ValidateEmail(newEmail);
            ValidatePassword(newPassword);

            userAModify.Name = newName;
            userAModify.LastName = newLastname;
            userAModify.EmailAddress = newEmail;
            userAModify.DateOfBirth = newBirthDate;
            userAModify.Password = newPassword;
        }
    }*/
}