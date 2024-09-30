using Domain;
using Repository;
namespace BusinessLogic;

public class UsersBusinessLogic
{
    private readonly IRepository<User> _repository;
    
    public UsersBusinessLogic(IRepository<User> repository)
    {
        _repository = repository;
    }
    
    /*public static List<User> GetListUsers(User user)
    {
        if (user.Rol != "administrator")
        {
            throw new UnauthorizedAccessException("Only administrators can register users.");
        }
        return ListUser;
    }
    
    public void CheckPermissionsAdmin(User user)
    {
        if (user.Rol != "administrator")
        {
            throw new UserException("Only administrators can perform this operation.");
        }
    }

    public void AddUsers(User user, User newUser)
    {
        CheckPermissionsAdmin(user);
        ListUser.Add(newUser);
    }
     
    public void UnsubscribeUsers(User user, User userADelete)
    {
        CheckPermissionsAdmin(user);
        ListUser.Remove(userADelete);
    }
     
    public void ModifyUsers(User user, User existinguser, string newName, string newLastname, string newEmail, DateTime newBirthDate, string newPassword)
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