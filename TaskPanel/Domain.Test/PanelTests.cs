using BusinessLogic;
using Repository;

namespace Domain.Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using ExceptionsDomain;

[TestClass]

public class PanelTests 
{


    
    [TestMethod]

    public void CreatePanel()
    {
        string namePanelExpected = "PanelGTI";
        string descriptionPanelExpected = "PanelDescription";
        User creatorUser = new User();
        Team panelTeam = new Team();
        Panel panel = new Panel();
        panel.PanelName = namePanelExpected;
        panel.PanelDescription = descriptionPanelExpected;
        Assert.AreEqual(namePanelExpected, panel.PanelName);
        Assert.AreEqual(descriptionPanelExpected, panel.PanelDescription);
    }
    
    [TestMethod]
    public void CreatePanelWithName()
    {
        Panel panel = new Panel();
        var nameExpected = "PanelName";
        panel.PanelName = nameExpected;
        Assert.AreEqual(nameExpected, panel.PanelName);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameEmptyException()
    {
        string nameExpected = "";
        Panel panel = new Panel();
        panel.PanelName = nameExpected;
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelName = nameExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameNullException()
    {
        string nameExpected = null;
        Panel panel = new Panel();
        panel.PanelName = nameExpected;
        Assert.ThrowsException<PanelException>((() => panel.PanelName = nameExpected));

    }
    
    [TestMethod]
    public void CreatePanelWithDescription()
    {
        Panel panel = new Panel();
        var descriptionExpected = "Panel description not too long";
        panel.PanelDescription = descriptionExpected;
        Assert.AreEqual(descriptionExpected, panel.PanelDescription);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionEmptyException()
    {
        string descriptionExpected = "";
        Panel panel = new Panel();
        panel.PanelDescription = descriptionExpected;
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelDescription = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionNullException()
    {
        string descriptionExpected = null;
        Panel panel = new Panel();
        panel.PanelDescription = descriptionExpected;
        Assert.ThrowsException<PanelException>((() => panel.PanelDescription = descriptionExpected));
    }
    
    
    
}
