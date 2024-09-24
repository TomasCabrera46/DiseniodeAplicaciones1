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

        User user = new User(nameExpected, lastNameExpected);
        
        Assert.AreEqual(nameExpected, user.Name);
        Assert.AreEqual(lastNameExpected, user.LastName);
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
  
}