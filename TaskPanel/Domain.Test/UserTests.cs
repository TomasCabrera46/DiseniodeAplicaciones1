using Domain.ExceptionsDomain;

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
    public void NameEmptyException()
    {
        
        string lastNameExpected = "PerezCabreraDartayete";
        User user = new User("", lastNameExpected);
        var emptyName = "";
        Assert.ThrowsException<UserException>((Action)(() => user.Name = emptyName));
    }
  
}