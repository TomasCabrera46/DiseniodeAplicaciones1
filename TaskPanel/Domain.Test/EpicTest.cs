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
        Epic epic = new Epic(title, priority, description, expirationDate);
        Assert.IsNotNull(epic);
        Assert.AreEqual(title, epic.EpicTitle);
        Assert.AreEqual(priority, epic.EpicPriority);
        Assert.AreEqual(description, epic.EpicDescription);
        Assert.AreEqual(expirationDate, epic.EpicExpirationDate);
    }

    [TestMethod]
    public void CreateEpicWithNullTitleTest()
    {
        string title = null;
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Title can not be null.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithNullPriorityTest()
    {
        string title = "Epic 1";
        string priority = null;
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Priority can not be null.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithNullDescriptionTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = null;
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Desctiption can not be null.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateInThePastTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2023, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Expiration Date can not be in the past.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateTodayTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = DateTime.Now;
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Expriration Date can not be today.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateTooFarAheadTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2201, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Expriration Date can not be to far ahead.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithExpirationDateNullTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = null;
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Expriration Date can not be null.", exception.Message);
    }


    [TestMethod]
    public void CreateEpicWithEmptyTitleTest()
    {
        string title = "";
        string priority = "High";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Title can not be empty,", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithEmptyPriorityTest()
    {
        string title = "Epic 1";
        string priority = "";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Priority can not be empty.", exception.Message);
    }

    [TestMethod]
    public void CreateEpicWithEmptyDescriptionTest()
    {
        string title = "Epic 1";
        string priority = "High";
        string description = "";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Description can not be empty.", exception.Message);
    }

    [TestMethod]
    public void WrongPirorityOptionTest()
    {
        string title = "Epic 1";
        string priority = "wrong";
        string description = "Description";
        DateTime expirationDate = new DateTime(2025, 12, 31);
        var exception =
            Assert.ThrowsException<EpicException>(() => new Epic(title, priority, description, expirationDate));
        Assert.AreEqual("Priority option is not valid.", exception.Message);
    }
    
    
}