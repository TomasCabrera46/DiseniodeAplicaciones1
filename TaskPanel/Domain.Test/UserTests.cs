using Domain.ExceptionsDomain;

namespace User.Tests;

[TestClass]
public class UserTests
{
    [TestMethod]
    public void CreateUserTest()
    {
        var newUsuario = new Domain.User();

        Assert.IsNotNull(newUsuario);
    }

    [TestMethod]
    public void CreateUserWithAllParametersTest()
    {
        var nameExpected = "GonzaloTomasInaki";
        var lastNameExpected = "PerezCabreraDartayete";
        var emailExpected = "perezcabrera@gmail.com";
        var birthDateExpected = new DateTime(1980, 12, 31);
        var passwordExpected = "Gg8-ttttt";
        var rol = "User";

        var user = new Domain.User(nameExpected, lastNameExpected, emailExpected, birthDateExpected, passwordExpected,
            rol);

        Assert.AreEqual(nameExpected, user.Name);
        Assert.AreEqual(lastNameExpected, user.LastName);
        Assert.AreEqual(emailExpected, user.EmailAddress);
        Assert.AreEqual(birthDateExpected, user.DateOfBirth);
        Assert.AreEqual(passwordExpected, user.Password);
        Assert.AreEqual(rol.ToLower(), user.Rol);
    }

    [TestMethod]
    public void CreateUserWithName()
    {
        var user = new Domain.User();
        var nameExpected = "GonzaloTomasInaki";
        user.Name = nameExpected;
        Assert.AreEqual(nameExpected, user.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void NameEmptyException()
    {
        var user = new Domain.User();
        user.Name = "";
        var emptyName = "";
        Assert.ThrowsException<UserException>((Action)(() => user.Name = emptyName));
    }

    [TestMethod]
    public void CreateUserWithLastName()
    {
        var LastNameExpected = "PerezCabreraDartayete";
        var user = new Domain.User();
        user.LastName = LastNameExpected;
        Assert.AreEqual(LastNameExpected, user.LastName);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void LastNameEmptyException()
    {
        var user = new Domain.User();
        user.LastName = "";
        var emptyLastName = "";
        var exception = Assert.ThrowsException<UserException>((Action)(() => user.LastName = emptyLastName));
        Assert.AreEqual("The lastname can not be empty", exception.Message);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void NameNullException()
    {
        string nameComplete = null;

        var user = new Domain.User();
        user.Name = nameComplete;
        Assert.ThrowsException<UserException>(() => user.Name = nameComplete);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void LastNameNullException()
    {
        string lastNameComplete = null;

        var user = new Domain.User();
        user.LastName = lastNameComplete;

        Assert.ThrowsException<UserException>(() => user.LastName = lastNameComplete);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void NameWithNumbersException()
    {
        var nameComplete = "1899";

        var user = new Domain.User();
        user.Name = nameComplete;
        Assert.ThrowsException<UserException>(() => user.Name = nameComplete);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void LastNameWithNumbersException()
    {
        var lastNameComplete = "1899";

        var user = new Domain.User();
        user.LastName = lastNameComplete;

        Assert.ThrowsException<UserException>(() => user.LastName = lastNameComplete);
    }

    [TestMethod]
    public void CreateUserWithEmailTest()
    {
        var newUser = new Domain.User();
        var emailExpected = "gonzaTomi@gmail.com";
        newUser.EmailAddress = emailExpected;
        Assert.AreEqual(emailExpected, newUser.EmailAddress);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailEmptyExceptionTest()
    {
        var newUser = new Domain.User();
        var emailExpected = "";
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>(() => newUser.EmailAddress = emailExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailWithoutFormatException()
    {
        var newUser = new Domain.User();
        var emailExpected = "emailWithoutFormat";
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>(() => newUser.EmailAddress = emailExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailNullException()
    {
        var newUser = new Domain.User();
        string emailExpected = null;
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>(() => newUser.EmailAddress = emailExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void EmailWithMoreThan80CaractersException()
    {
        var newUser = new Domain.User();
        var emailExpected =
            "ochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochentaochenta@gmail.com";
        newUser.EmailAddress = emailExpected;
        Assert.ThrowsException<UserException>(() => newUser.EmailAddress = emailExpected);
    }

    [TestMethod]
    public void CrateUserWithDateOfBirth()
    {
        var newUser = new Domain.User();
        var date = new DateTime(1998, 01, 01);
        newUser.DateOfBirth = date;
        Assert.AreEqual(date, newUser.DateOfBirth);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void DateOfBirthGreaterThanCurrent()
    {
        var newUser = new Domain.User();
        var dateFuture = DateTime.Now.AddYears(1);
        newUser.DateOfBirth = dateFuture;
        Assert.ThrowsException<UserException>(() => newUser.DateOfBirth = dateFuture);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void DateBirthMustBeOlderOfAge()
    {
        var newUser = new Domain.User();
        var dateBirth18Age = DateTime.Now.AddYears(-15);
        newUser.DateOfBirth = dateBirth18Age;
        Assert.ThrowsException<UserException>(() => newUser.DateOfBirth = dateBirth18Age);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void BirthDateMustNotBeTooOld()
    {
        var newUser = new Domain.User();
        var dateTooOld = new DateTime(1800, 1, 1);
        newUser.DateOfBirth = dateTooOld;
        Assert.ThrowsException<UserException>(() => newUser.DateOfBirth = dateTooOld);
    }

    [TestMethod]
    public void CreateUserWithPasswordTest()
    {
        var newUser = new Domain.User();
        var passwordExpected = "Gg8-ttttt";
        newUser.Password = passwordExpected;
        Assert.AreEqual(passwordExpected, newUser.Password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithLessThanEightCaractersExceptionTest()
    {
        var newUser = new Domain.User();
        var password = "MaKin@7";
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordNullExceptionTest()
    {
        var newUser = new Domain.User();
        string password = null;
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutEspecialCaractersExceptionTest()
    {
        var newUser = new Domain.User();
        var password = "Arb0lest";
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutCapitalLetterExceptionTest()
    {
        var newUser = new Domain.User();
        var password = "arb0les#";
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutLowerCaseLetterExceptionTest()
    {
        var newUser = new Domain.User();
        var password = "ARB0LES#";
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithoutNumberExceptionTest()
    {
        var newUser = new Domain.User();
        var password = "Arboles#";
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void PasswordWithSpacesWithoutEightCaractersExceptionTest()
    {
        var newUser = new Domain.User();
        var password = "A r # 2 ";
        newUser.Password = password;
        Assert.ThrowsException<UserException>(() => newUser.Password = password);
    }


    [TestMethod]
    public void UserShouldAcceptValidRoles()
    {
        var user = new Domain.User();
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
        var user = new Domain.User();
        var u1 = new Domain.User();
        var u2 = new Domain.User();
        var u3 = new Domain.User();

        u1.Rol = "Admin";
        u2.Rol = "Guest";
        u3.Rol = "adminuser";

        Assert.ThrowsException<UserException>(() => u1.Rol = "Admin");
        Assert.ThrowsException<UserException>(() => u2.Rol = "Guest");
        Assert.ThrowsException<UserException>(() => u3.Rol = "adminuser");
    }

    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void UserWithInvalidRolesWithNumbers()
    {
        var user = new Domain.User();
        var u1 = new Domain.User();
        var u2 = new Domain.User();
        var u3 = new Domain.User();

        u1.Rol = "User2";
        u2.Rol = "guest2";
        u3.Rol = "administrator1";

        Assert.ThrowsException<UserException>(() => u1.Rol = "User2");
        Assert.ThrowsException<UserException>(() => u2.Rol = "guest2");
        Assert.ThrowsException<UserException>(() => u3.Rol = "administrator1");
    }

    [TestMethod]
    public void UserShouldThrowExceptionForEmptyOrNullRole()
    {
        var user = new Domain.User();
        Assert.ThrowsException<UserException>(() => user.Rol = "");
        Assert.ThrowsException<UserException>(() => user.Rol = null);
    }
}