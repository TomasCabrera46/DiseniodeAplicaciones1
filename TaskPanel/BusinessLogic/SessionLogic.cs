using Domain;
using Repository;
namespace BusinessLogic;

public class SessionLogic
{
    private readonly IRepository<User> _usersRepository;
    
    private User _authenticatedUser;

    
}