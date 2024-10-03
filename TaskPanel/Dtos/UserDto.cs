namespace Dtos;

public class UserDto
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public int Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Password { get; set; }
    public string Rol { get; set; }
}