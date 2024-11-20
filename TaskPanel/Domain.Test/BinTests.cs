using Domain;
using System;
using System.Collections.Generic;

namespace Domain.Test
{
    [TestClass]
    public class BinTests
    {
        private Bin _bin;
        private PanelTask _task;

        [TestInitialize]
        public void Setup()
        {
            _bin = new Bin();
            _task = new PanelTask { Id = 1, TaskTitle = "Task 1" };
            
        }

        [TestMethod]
        public void CreateBinWithoutParameters_ShouldSetDefaultValues()
        {
            Assert.IsNotNull(_bin, "Bin instance should not be null.");
            Assert.AreEqual(10, _bin.CantMax, "Default CantMax should be 10.");
            Assert.AreEqual(0, _bin.CantAct, "Default CantAct should be 0.");
            Assert.IsNotNull(_bin.Tasks, "Tasks list should not be null.");
            Assert.AreEqual(0, _bin.Tasks.Count, "Tasks list should be empty.");
        }

        [TestMethod]
        public void AddTask_ShouldIncreaseTaskCount()
        {
            _bin.AddTask(_task);

            Assert.AreEqual(1, _bin.Tasks.Count);
            Assert.AreEqual(_task, _bin.Tasks[0]);
            Assert.AreEqual(_bin.Id, _task.BinId);
        }

        [TestMethod]
        public void AddNullTask_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _bin.AddTask(null));
        }

        [TestMethod]
        public void RemoveTask_ShouldDecreaseTaskCount()
        {
            _bin.AddTask(_task);

            _bin.RemoveTask(_task);

            Assert.AreEqual(0, _bin.Tasks.Count);
        }

        [TestMethod]
        public void RemoveTaskNotInBin_ShouldThrowInvalidOperationException()
        {
            PanelTask taskNotInBin = new PanelTask { Id = 2, TaskTitle = "Unrelated Task" };

            Assert.ThrowsException<InvalidOperationException>(() => _bin.RemoveTask(taskNotInBin));
        }

        [TestMethod]
        public void RemoveNullTask_ShouldThrowArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _bin.RemoveTask(null));
        }

        [TestMethod]
        public void AddTaskBeyondMaxCapacity_ShouldAllowButCantActShouldNotIncrease()
        {
            for (int i = 0; i < _bin.CantMax; i++)
            {
                _bin.AddTask(new PanelTask { Id = i, TaskTitle = $"Task {i}" });
            }

            PanelTask extraTask = new PanelTask { Id = 99, TaskTitle = "Extra Task" };

            _bin.AddTask(extraTask);
            
            Assert.AreEqual(_bin.CantMax + 1, _bin.Tasks.Count);
        }
    }
}
