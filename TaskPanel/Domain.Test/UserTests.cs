namespace User.Tests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
[TestClass]
public class UserTests
{
    [TestMethod]
    public void Createuser()
    {
        string nameExpected = "GonzaloTomasInaki";
        string lastNameExpected = "PerezCabreraDartayete";

        User user = new User(nameExpected, lastNameExpected);
        
        Assert.AreEqual(nameExpected, user.Name);
        Assert.AreEqual(lastNameExpected, user.LastName);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateUser_WithNameEmpty_ThrowException()
    {
        // Arrange
        string lastNameExpected = "PerezCabreraDartayete";
        string emailExpected = "gonzalo@example.com";

        // Act
        User user = new User("", lastNameExpected);
    }

  
}