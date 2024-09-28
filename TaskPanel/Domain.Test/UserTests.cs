using Domain.ExceptionsDomain;

namespace User.Tests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

[TestClass]
public class UserTests
{
    [TestMethod]
    public void Createuser()
    {
        string nameExpected = "GonzaloTomasInaki";
        string lastNameExpected = "PerezCabreraDartayete";
        string emailExpected = "perezcabrera@gmail.com";
        DateTime birthDateExpected = new DateTime(1980, 12, 31);
        string passwordExpected = "Gg8-ttttt";
        string rol = "User";

        User user = new User(nameExpected, lastNameExpected, emailExpected, birthDateExpected, passwordExpected, rol);

        Assert.AreEqual(nameExpected, user.Name);
        Assert.AreEqual(lastNameExpected, user.LastName);
        Assert.AreEqual(emailExpected, user.EmailAddress);
        Assert.AreEqual(birthDateExpected, user.DateOfBirth);
        Assert.AreEqual(passwordExpected, user.Password);
        Assert.AreEqual(rol.ToLower(), user.Rol);
        Assert.AreEqual(rol.ToLower(), user.Rol);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void NameEmptyException()
    {

        string lastNameExpected = "PerezCabreraDartayete";
        User user = new User("", lastNameExpected);
        var emptyName = "";
        Assert.ThrowsException<UserException>((Action)(() => user.Name = emptyName));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void LastNameEmptyException()
    {

        string NameExpected = "GonzaloTomasInaki";
        User user = new User(NameExpected, "");
        var emptyLastName = "";
        var exception = Assert.ThrowsException<UserException>((Action)(() => user.LastName = emptyLastName));
        Assert.AreEqual("The lastname can not be empty", exception.Message);

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]

    public void NameNullException()
    {
        string lastNameExpected = "PerezCabreraDartayete";
        String nameComplete = null;

        User user = new User(nameComplete, lastNameExpected);

        Assert.ThrowsException<UserException>((() => user.Name = nameComplete));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]

    public void LastNameNullException()
    {
        string nameExpected = "GonzaloTomasInaki";
        String lastNameComplete = null;

        User user = new User(nameExpected, lastNameComplete);

        Assert.ThrowsException<UserException>((() => user.LastName = lastNameComplete));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void NameWithNumbersException()
    {
        string lastNameExpected = "PerezCabreraDartayete";
        String nameComplete = "1899";

        User user = new User(nameComplete, lastNameExpected);

        Assert.ThrowsException<UserException>((() => user.Name = nameComplete));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void LastNameWithNumbersException()
    {
        string nameExpected = "GonzaloTomasInaki";
        String lastNameComplete = "1899";

        User user = new User(nameExpected, lastNameComplete);

        Assert.ThrowsException<UserException>((() => user.Name = lastNameComplete));

    }

    [TestMethod]
    public void CreateUserWhitEmailTest()
    {
        User newUser = new User();
        var emailExpected = "gonzaTomi@gmail.com";
        newUser.EmailAddress = emailExpected;
        Assert.AreEqual(emailExpected, newUser.EmailAddress);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailEmptyExceptionTest()
    {
        User newUser = new User();
        var emailExpected = "";
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>(() => newUser.EmailAddress = emailExpected);

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailWithoutFormatException()
    {
        User newUser = new User();
        var emailExpected = "emailWithoutFormat";
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>(() => newUser.EmailAddress = emailExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailNullException()
    {
        User newUser = new User();
        String emailExpected = null;
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>((() => newUser.EmailAddress = emailExpected));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailWithMoreThan80CaractersException()
    {
        User newUser = new User();
        String emailExpected =
            "ochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochenta@gmail.com";
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>((() => newUser.EmailAddress = emailExpected));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void DateOfBirthGreaterThanCurrent()
    {
        User newUser = new User();
        DateTime dateFuture = DateTime.Now.AddYears(1);
        newUser.DateOfBirth = dateFuture;
        Assert.ThrowsException<UserException>((() => newUser.DateOfBirth = dateFuture));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void DateBirthMustBeOlderOfAge()
    {
        User newUser = new User();
        DateTime dateBirth18Age = DateTime.Now.AddYears(-15);
        newUser.DateOfBirth = dateBirth18Age;
        Assert.ThrowsException<UserException>((() => newUser.DateOfBirth = dateBirth18Age));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void BirthDateMustNotBeTooOld()
    {
        User newUser = new User();
        DateTime dateTooOld = new DateTime(1800, 1, 1);
        newUser.DateOfBirth = dateTooOld;
        Assert.ThrowsException<UserException>((() => newUser.DateOfBirth = dateTooOld));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithLessThanEightCaractersExceptionTest()
    {
        User newUser = new User();
        String password = "MaKin@7";
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordNullExceptionTest()
    {
        User newUser = new User();
        String password = null;
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutEspecialCaractersExceptionTest()
    {
        User newUser = new User();
        String password = "Arb0lest";
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutCapitalLetterExceptionTest()
    {
        User newUser = new User();
        String password = "arb0les#";
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutLowerCaseLetterExceptionTest()
    {
        User newUser = new User();
        String password = "ARB0LES#";
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));

    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutNumberExceptionTest()
    {
        User newUser = new User();
        String password = "Arboles#";
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithSpacesWithoutEightCaractersExceptionTest()
    {
        User newUser = new User();
        String password = "A r # 2 ";
        newUser.Password = password;
        Assert.ThrowsException<UserException>((() => newUser.Password = password));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void RegisterUsersUserNoAdministratorThrowsException()
    {
        User userNoAdmin = new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        User newUser = new User("NewName", "NewLastName", "newemail@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        userNoAdmin.AddUsers(userNoAdmin, newUser);
    }

    [TestMethod]
    public void RegisterUsersAdministratorUserAddUserCorrectly()
    {
        User userAdmin = new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator");
        User newUser = new User("Name", "NewLastame", "newemail@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        userAdmin.AddUsers(userAdmin, newUser);

        Assert.IsTrue(User.GetListUsers(userAdmin).Contains(newUser));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void UnsubscribeUsersUserNoAdministratorThrowsException()
    {
        User userNoAdmin = new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        User newUser = new User("NewName", "NewLastName", "newemail@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        userNoAdmin.UnsubscribeUsers(userNoAdmin, newUser);
    }

    [TestMethod]
    public void UnsubscribeUsersAdministratorUserDeleteUserCorrectly()
    {
        User userAdmin = new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator");
        User userDelete = new User("Name", "NewLastame", "newemail@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        userAdmin.AddUsers(userAdmin, userDelete);

        userAdmin.UnsubscribeUsers(userAdmin, userDelete);

        Assert.IsFalse(User.GetListUsers(userAdmin).Contains(userDelete));
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void ModifyUsersUserNoAdministratorThrowsException()
    {
        User userNoAdmin = new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");
        User existinguser = new User("NewName", "NewLastName", "newemail@example.com", new DateTime(1990, 1, 1),
            "Gg8-ttttt", "User");

        userNoAdmin.ModifyUsers(userNoAdmin, existinguser, "newName", "newLastname", "newEmail@example.com",
            new DateTime(1990, 1, 1), "Gg8-tttttA");
    }

    [TestMethod]
    public void ModifyUsersAdministratorUserModifyUserCorrectly()
    {
        User useradmin = new User("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator");
        User existinguser = new User("ExistingName", "ExistingSurname", "existingemail@example.com",
            new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        useradmin.AddUsers(useradmin, existinguser);

        useradmin.ModifyUsers(useradmin, existinguser, "ModifiedName", "ModifiedLastName", "modifiedemail@example.com",
            new DateTime(1990, 1, 1), "Gg8-tttttA");

        User userUpdated = User.GetListUsers(useradmin).Find(u => u.EmailAddress == "modifiedemail@example.com");
        Assert.IsNotNull(userUpdated);
        Assert.AreEqual("ModifiedName", userUpdated.Name);
        Assert.AreEqual("ModifiedLastName", userUpdated.LastName);
        Assert.AreEqual("modifiedemail@example.com", userUpdated.EmailAddress);
        Assert.AreEqual("Gg8-tttttA", userUpdated.Password);
    }

    [TestMethod]
    public void UserShouldAcceptValidRoles()
    {
        User user = new User();
        var validRoles = new[] { "Administrator", "administrator", "ADMINISTRATOR", "User", "user", "USER" };

        foreach (var role in validRoles)
        {
            user.Rol = role;
            Assert.AreEqual(role.ToLower(), user.Rol);
        }
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void UserWithInvalidRoles()
    {
        var user = new User();
        User u1 = new User();
        User u2 = new User();
        User u3 = new User();

        u1.Rol = "Admin";
        u2.Rol = "Guest";
        u3.Rol = "adminuser";
        
        Assert.ThrowsException<UserException>((() => u1.Rol = "Admin"));
        Assert.ThrowsException<UserException>((() => u2.Rol = "Guest"));
        Assert.ThrowsException<UserException>((() => u3.Rol = "adminuser"));

    }
    
    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void UserWithInvalidRolesWithNumbers()
    {
        var user = new User();
        User u1 = new User();
        User u2 = new User();
        User u3 = new User();

        u1.Rol = "User2";
        u2.Rol = "guest2";
        u3.Rol = "administrator1";
        
        Assert.ThrowsException<UserException>((() => u1.Rol = "User2"));
        Assert.ThrowsException<UserException>((() => u2.Rol = "guest2"));
        Assert.ThrowsException<UserException>((() => u3.Rol = "administrator1"));

    }
    
    [TestMethod]
    public void UserShouldThrowExceptionForEmptyOrNullRole()
    {
        var user = new User();
        Assert.ThrowsException<UserException>(() => user.Rol = "");
        Assert.ThrowsException<UserException>(() => user.Rol = null);
    }
}
