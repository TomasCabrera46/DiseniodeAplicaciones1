/*using Domain;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class BinBusinessLogicTest
{
    
    private BinRepositoryMemory _binRepository;
    private BinBusinessLogic _binLogic;
    
    [TestInitialize]
    public void Setup()
    {
        _binRepository = new BinRepositoryMemory();
        _binLogic = new BinBusinessLogic(_binRepository);
    }
    
    [TestMethod]
    public void AddPanelToBin_WhenCapacityIsLessThan10_ShouldAddPanelSuccessfully()
    {
        User user = new User {Name = "Test", BinUser = new Bin() };  
        Panel panel = new Panel {PanelName = "Test Panel 1" };

        string result = _binLogic.AddPanelToBin(panel, user);

        Assert.AreEqual(1, user.BinUser.CantAct);  
        Assert.AreEqual("Panel added to the recycle bin.", result);  
        Assert.IsTrue(user.BinUser.Panels.Contains(panel));  
    }

    [TestMethod]
    public void AddPanelToBin_WhenCapacityIsExactly10_ShouldFailToAddPanel()
    {
        User user = new User {Name = "Test", BinUser = new Bin() };  
        Panel panel = new Panel {PanelName = "Test Panel 1" };
        
        for (int i = 0; i < 10; i++)
        {
            var panelsUser = new Panel { CreatorUser = user, PanelName = $"Panel {i + 1}" };
            _binLogic.AddPanelToBin(panelsUser, user);
        }
        string result = _binLogic.AddPanelToBin(panel, user);

        Assert.AreEqual(10, user.BinUser.CantAct);  
        Assert.AreEqual("Maximum capacity reached. The panel will be permanently deleted.", result);  
        Assert.IsFalse(user.BinUser.Panels.Contains(panel));  
    }
    
    [TestMethod]
    public void AddPanelToBin_ShouldIncreaseCantAct_WhenPanelIsAdded()
    {
        User user = new User {Name = "Test", BinUser = new Bin() };  
        Panel panel = new Panel {PanelName = "Test Panel 1" };

        string result = _binLogic.AddPanelToBin(panel, user);

        Assert.AreEqual(1, user.BinUser.CantAct);  
        Assert.AreEqual("Panel added to the recycle bin.", result);  
        Assert.IsTrue(user.BinUser.Panels.Contains(panel));  
    }

    
    

}*/