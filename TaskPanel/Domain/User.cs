using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;
 
 public class User
 {
     private String? _name;
     private String? _lastName;
     private String? _email;
     private static readonly Regex RegexNombreCompleto = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");
     private Match? _matchName;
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

     public string EmailAddress { get; set; }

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
     private void ValidateName(String name)
     {
         _matchName = RegexNombreCompleto.Match(name);
        
         if (name == "") throw new UserException("The name can not be empty");
         if (!_matchName.Success) throw new UserException("The name can not have numbers");
     }
     private void ValidateLastName(String lastName)
     {
         _matchName = RegexNombreCompleto.Match(lastName);
        
         if (lastName == "") throw new UserException("The lastname can not be empty");
         if (!_matchName.Success) throw new UserException("The lastname can not have numbers");
     }
     
 }