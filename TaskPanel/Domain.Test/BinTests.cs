using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using System.Collections.Generic;

namespace DomainTests
{
    [TestClass]
    public class BinTests
    {
        private Bin _bin;
        private Panel _panel;
        private PanelTask _task;

        [TestInitialize]
        public void Setup()
        {
            _bin = new Bin(); 
            _panel = new Panel();
            _task = new PanelTask();
        }
        
        
        [TestMethod]
        public void AddPanel_WithAvailableSpace_AddsPanelToBin()
        {
            _bin.AddPanel(_panel);

            Assert.AreEqual(1, _bin.CantAct);
            Assert.IsTrue(_bin.Panels.Contains(_panel));
        }
        
        [TestMethod]
        public void AddTask_WithAvailableSpace_AddsTaskToBin()
        {
            _bin.AddTask(_task);

            Assert.AreEqual(1, _bin.CantAct);
            Assert.IsTrue(_bin.Tasks.Contains(_task));
        }
        
        [TestMethod]
        public void RestorePanel_PanelInBin_RestoresPanel()
        {
            _bin.AddPanel(_panel);
            _bin.RestorePanel(_panel);

            Assert.AreEqual(0, _bin.CantAct);
            Assert.IsFalse(_bin.Panels.Contains(_panel));
        }
        
        [TestMethod]
        public void RestoreTask_TaskInBin_RestoresTask()
        {
            _bin.AddTask(_task);
            _bin.RestoreTask(_task);

            Assert.AreEqual(0, _bin.CantAct);
            Assert.IsFalse(_bin.Tasks.Contains(_task));
        }
        
        [TestMethod]
        public void AddPanel_WithoutAvailableSpace_DoesNotAddPanel()
        {
            for (int i = 0; i < 10; i++)
            {
                _bin.AddPanel(new Panel());
            }
            
            //Bin complete
            _bin.AddPanel(new Panel());

            Assert.AreEqual(10, _bin.CantAct); 
        }
        
        [TestMethod]
        public void AddTask_WithoutAvailableSpace_DoesNotAddTask()
        {
            for (int i = 0; i < 10; i++)
            {
                _bin.AddPanel(new Panel());
            }
            
            //Bin complete
            _bin.AddPanel(new Panel());

            Assert.AreEqual(10, _bin.CantAct); 
        }
        
        [TestMethod]
        public void RestorePanel_PanelNotInBin_DoesNothing()
        {
            _bin.RestorePanel(_panel); 

            Assert.AreEqual(0, _bin.CantAct);
            Assert.IsFalse(_bin.Panels.Contains(_panel));
        }
        
        [TestMethod]
        public void RestoreTask_TaskNotInBin_DoesNothing()
        {
            _bin.RestoreTask(_task); 

            Assert.AreEqual(0, _bin.CantAct);
            Assert.IsFalse(_bin.Tasks.Contains(_task));
        }

    }
}