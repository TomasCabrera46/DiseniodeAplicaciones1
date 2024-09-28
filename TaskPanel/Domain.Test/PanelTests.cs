using Domain.ExceptionsDomain;

namespace Domain.Tests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

[TestClass]

public class PanelTests
{
    [TestMethod]

    public void CreatePanel()
    {
        string namePanelExpected = "PanelGTI";
        
        Panel panel = new Panel(namePanelExpected);
    }
    
}