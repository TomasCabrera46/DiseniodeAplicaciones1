using Domain;
using Repository;
namespace BusinessLogic;

public class SessionBusinessLogic
{
    private readonly IRepository<User> _usersRepository;
    
    private User _user;

    public SessionBusinessLogic(IRepository<User> usersRepository)
    {
        _usersRepository = usersRepository;
    }

    public void login()
    {
        
    }

    public void logout()
    {
    }

    public bool checkSession()
    {
        return _user != null;
    }

    public void GetSessionUser()
    {
    }    
}