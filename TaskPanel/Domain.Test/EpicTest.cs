using Domain.ExceptionsDomain;

namespace Epic.Tests;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

[TestClass]
public class EpicTest
{
    [TestMethod]
    public void CreateEpicTest()
    {
        Epic epic = new Epic();
        Assert.IsNotNull(epic);
    }

    [TestMethod]
    public void CreateEpicAllWithParametersTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        Panel panel = new Panel();
        Epic epic = new Epic(title, priority, description, expirationDate, panel);
        Assert.IsNotNull(epic);
        Assert.AreEqual(title, epic.Title);
        Assert.AreEqual(priority, epic.Priority);
        Assert.AreEqual(description, epic.Description);
        Assert.AreEqual(expirationDate, epic.ExpirationDate);
    }

    [TestMethod]
    public void CreateEpicWithNullTitleTest()
    {
        string title = null;
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The title can not be null", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithNullPriorityTest()
    {
        string title = "Epic 1";
        string priority = null;
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The Priority can not be null", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithNullDescriptionTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = null;
        DateTime expirationDate = new DateTime(2025, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The description can not be null", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateInThePastTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2023, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The expiration date can not be in the past", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateTodayTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = DateTime.Now;
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The expiration can not be today", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateTooFarAheadTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2201, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The expiration date is too far ahead", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateNullTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        Panel panel = new Panel();
        DateTime? expirationDate = null;

        var exception = Assert.ThrowsException<EpicException>(() => 
            new Epic(title, priority, description, expirationDate ?? default, panel));
    
        Assert.AreEqual("The expiration date can not be null", exception.Message);
    }
    


    [TestMethod]
    public void CreateEpicWithEmptyTitleTest()
    {
        string title = "";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The task title can not be empty", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithEmptyPriorityTest()
    {
        string title = "Epic 1";
        string priority = "";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        Panel panel = new Panel();
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The priority can not be empty.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithEmptyDescriptionTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "";
        Panel panel = new Panel();
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The description can not be empty.", exception.Message);
    }

    [TestMethod]
    public void WrongPirorityOptionTest()
    {
        string title = "Epic 1";
        string priority = "wrong";
        string description = "Description";
        Panel panel = new Panel();
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate, panel));
        Assert.AreEqual("The priority must be 'high' or 'medium' or 'low'.", exception.Message);
    }
    
    
}