using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SessionRepository
{
    public User? LoggedUser { get; set; }
 
}