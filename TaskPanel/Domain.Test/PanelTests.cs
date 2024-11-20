using Domain.ExceptionsDomain;

namespace Domain.Test;

[TestClass]
public class PanelTests
{
    [TestMethod]
    public void CreatePanel()
    {
        var namePanelExpected = "PanelGTI";
        var descriptionPanelExpected = "PanelDescription";
        var creatorUser = new User();
        var panelTeam = new Team();
        var panel = new Panel();
        panel.PanelName = namePanelExpected;
        panel.PanelDescription = descriptionPanelExpected;
        Assert.AreEqual(namePanelExpected, panel.PanelName);
        Assert.AreEqual(descriptionPanelExpected, panel.PanelDescription);
    }

    [TestMethod]
    public void CreatePanelWithName()
    {
        var panel = new Panel();
        var nameExpected = "PanelName";
        panel.PanelName = nameExpected;
        Assert.AreEqual(nameExpected, panel.PanelName);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameEmptyException()
    {
        var nameExpected = "";
        var panel = new Panel();
        panel.PanelName = nameExpected;
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelName = nameExpected));
    }

    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameNullException()
    {
        string nameExpected = null;
        var panel = new Panel();
        panel.PanelName = nameExpected;
        Assert.ThrowsException<PanelException>(() => panel.PanelName = nameExpected);
    }

    [TestMethod]
    public void CreatePanelWithDescription()
    {
        var panel = new Panel();
        var descriptionExpected = "Panel description not too long";
        panel.PanelDescription = descriptionExpected;
        Assert.AreEqual(descriptionExpected, panel.PanelDescription);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionEmptyException()
    {
        var descriptionExpected = "";
        var panel = new Panel();
        panel.PanelDescription = descriptionExpected;
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelDescription = descriptionExpected));
    }

    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionNullException()
    {
        string descriptionExpected = null;
        var panel = new Panel();
        panel.PanelDescription = descriptionExpected;
        Assert.ThrowsException<PanelException>(() => panel.PanelDescription = descriptionExpected);
    }
}