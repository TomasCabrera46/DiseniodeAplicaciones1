using Domain;
using Repository;
namespace BusinessLogic;

public class SessionBusinessLogic
{
    private readonly IRepository<User> _usersRepository;
    
    private User _authenticatedUser;

    
}