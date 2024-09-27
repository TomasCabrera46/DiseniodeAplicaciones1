using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;
 
 public class User
 {
     private String? _name;
     private String? _lastName;
     private String? _email;
     private DateTime _dateOfBirth;
     private String? _password;
     private String? _rol;
     private static List<User> ListUser { get; set; } = new List<User>();
     private static readonly Regex RegexName = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");
     private static readonly Regex RegexLastName = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");
     private static readonly Regex RegexEmail = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
     private static readonly Regex RegexPassword = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$.,-])");
     private static readonly Regex RegexRole = new Regex(@"^[a-zA-Z]+$");
     private Match? _matchName;
     private Match? _matchLastName;
     private Match? _matchEmail;
     private Match? _matchPassword;
     private Match? _matchRole;
     private const int maxCaractersOfEmail = 80;
     private const int minCaractersOfPassword = 8;

     public string? Name
     {
         get { return _name; }
         set
         {
             if (value == null)
                 throw new UserException("The name can not be null");
             ValidateName(value);
             _name = value;
         }
         
     }

     public string LastName
     {
         get { return _lastName; }
         set
         {
             if (value == null)
                 throw new UserException("The lastname can not be null");
             ValidateLastName(value);
             _lastName = value;
         }
     }

     public string EmailAddress
     {
         get { return _email; }
         set
         {
             if (value == null)
                 throw new UserException("The email can not be null");
             ValidateEmail(value);
             _email = value;
         }
     }
     
     public DateTime DateOfBirth
     {
         get {return (DateTime)_dateOfBirth; }
         set
         {
             if (value > DateTime.Now)
                 throw new UserException("The date of birth can not be in the future");
             if (CalculateAge(value) < 18)
                 throw new UserException("The user most be older than 18 years old");
             if (value < new DateTime(1899, 5, 14))
                 throw new UserException("The date of birth is too old");

             _dateOfBirth = value;
         }
     }
     public int Age => CalculateAge(_dateOfBirth);

     private int CalculateAge(DateTime dateOfBirth)
     {
         int age = DateTime.Now.Year - dateOfBirth.Year;
         if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
         {
             age--;
         }
         return age;
     }
     
     public string Password
     {
         get { return _password; }
         set
         {
             if (value == null)
                 throw new UserException("The password can not be null");
             ValidatePassword(value);
             _password = value;
         }
     }
     
     public string Rol
     {
         get { return _rol; }
         set
         {
             if (value == null)
                 throw new UserException("The rol can not be null");
             ValidateRol(value);
             _rol = value.ToLower();
         }
     }     
     

     public User()
     {
         
     }
     public User(string name, string lastName)
     {
         Name = name;
         LastName = lastName;
     }
     public User(String name, String lastName, String emailAddress):this(name,lastName)
     {
         EmailAddress = emailAddress;
     }
     
     public User(String name, String lastName, String emailAddress, DateTime dateOfBirth):this(name,lastName,emailAddress)
     {
         DateOfBirth = dateOfBirth;
     }
     
     public User(String name, String lastName, String emailAddress, DateTime dateOfBirth, String password):this(name,lastName,emailAddress,dateOfBirth)
     {
         Password = password;
     }
     
     public User(String name, String lastName, String emailAddress, DateTime dateOfBirth, String password, String rol):this(name,lastName,emailAddress,dateOfBirth, password)
     {
         Rol = rol;
     }
     
     public static List<User> GetListUsers(User user)
     {
         if (user.Rol != "Administrador")
         {
             throw new UnauthorizedAccessException("Only administrators can register users.");
         }
         return ListUser;
     }
 

     // VALIDATES
     private void ValidateName(String name)
     {
         _matchName = RegexName.Match(name);
        
         if (name == "") throw new UserException("The name can not be empty");
         if (!_matchName.Success) throw new UserException("The name can not have numbers");
     }
     private void ValidateLastName(String lastName)
     {
         _matchLastName = RegexLastName.Match(lastName);
        
         if (lastName == "") throw new UserException("The lastname can not be empty");
         if (!_matchLastName.Success) throw new UserException("The lastname can not have numbers");
     }
     private void ValidateEmail(String emailAddress)
     {
         _matchEmail = RegexEmail.Match(emailAddress);
        
         if(emailAddress.Length > maxCaractersOfEmail) throw new UserException("The email can't have more than 80 caracters");
         if (emailAddress == "") throw new UserException("The email can't be empty");
         if (!_matchEmail.Success) throw new UserException("Email format, no valid");
     }
     private void ValidatePassword(String password)
     {
         var passwordWhitoutSpaces = password.Replace(" ", "");
         if (passwordWhitoutSpaces.Length < minCaractersOfPassword)
             throw new UserException("The Password must have a minimum number of 8 caracters");

         _matchPassword = RegexPassword.Match(password);
         if(!_matchPassword.Success)
             throw new UserException("The password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character");
     }

     private void ValidateRol(string rol)
     {
         var lowerValue = rol.ToLower();
    
         if (lowerValue != "administrator" && lowerValue != "user")
         {
             throw new UserException("The role must be 'Administrator' or 'User'");
         }

         if (rol == "") throw new UserException("The rol can not be empty");

         _matchRole = RegexRole.Match(rol);
         if (! _matchRole.Success) 
             throw new UserException("The rol can not have numbers");
     }
     
     private void CheckPermissionsAdmin(User user)
     {
         if (user.Rol != "Administrador")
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
     }
     
     
 }