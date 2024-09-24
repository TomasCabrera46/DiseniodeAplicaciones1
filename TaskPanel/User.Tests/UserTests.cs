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

        User user = new User(nameExpected);
        
        Assert.AreEqual(nameExpected, user.Name);
    }

  
}