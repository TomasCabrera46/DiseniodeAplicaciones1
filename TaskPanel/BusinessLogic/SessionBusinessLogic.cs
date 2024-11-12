using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;
namespace BusinessLogic;

public class SessionBusinessLogic
{
    private readonly IRepository<User, string> _usersRepository;
    private readonly UsersBusinessLogic UsersBusinessLogic;
    
    private User? _loggedUser;

    public SessionBusinessLogic(IRepository<User, string> usersRepository)
    {
        _usersRepository = usersRepository;
        _loggedUser = _usersRepository.GetList().FirstOrDefault();

    }

    public void AddUser()
    {
        var users = new List<User>
        {
            new User
            {
                Id = 3,
                Name = "UserOne",
                LastName = "LastNameOne",
                EmailAddress = "user1@example.com",
                DateOfBirth = new DateTime(1995, 5, 5),
                Password = "password1",
                Rol = "user"
            },
            new User
            {
                Id = 4,
                Name = "UserTwo",
                LastName = "LastNameTwo",
                EmailAddress = "user2@example.com",
                DateOfBirth = new DateTime(1996, 6, 6),
                Password = "password2",
                Rol = "user"
            }
        };

        foreach (var user in users)
        {
            _usersRepository.Add(user);
        }
    }
    
    
    public void Login(UserDto userDto)
    {
        User user = _usersRepository.FindByParameter(userDto.Email);
        
        
        if (user == null)
        {
            throw new SessionLogicException($"Could not find user.");
        }
        byte[] userPasswordBytes = System.Text.Encoding.UTF8.GetBytes(user.Password.Trim());
        byte[] inputPasswordBytes = System.Text.Encoding.UTF8.GetBytes(userDto.Password.Trim());

        if (userPasswordBytes.SequenceEqual(inputPasswordBytes))
        {
            _loggedUser = user;
        }
        else
        {
            throw new SessionLogicException("Incorrect password.");
        }
    }

    public void Logout()
    {
        _loggedUser = null;
    }

    public bool CheckSession()
    {
        return _loggedUser != null;
    }

    public User GetSessionUser()
    {
        return _loggedUser;
    }    
}