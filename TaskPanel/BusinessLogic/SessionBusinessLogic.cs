using Domain;
using Repository;
namespace BusinessLogic;

public class SessionBusinessLogic
{
    private readonly IRepository<User, string> _usersRepository;
    
    private User? _user;

    public SessionBusinessLogic(IRepository<User, string> usersRepository)
    {
        _usersRepository = usersRepository;
        _user = _usersRepository.GetList().FirstOrDefault();

    }

    public bool Login(string email, string password)
    {
        var user = _usersRepository.FindByParameter(email);
        if (user == null)
        {
            return false;
        }  
        if (user.Password == password)
        {
            _user = user;
            return true;
        }
        return false;
    }

    public void Logout()
    {
        _user = null;
    }

    public bool CheckSession()
    {
        return _user != null;
    }

    public User GetSessionUser()
    {
        return _user;
    }    
}