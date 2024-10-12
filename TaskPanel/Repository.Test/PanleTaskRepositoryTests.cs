using Domain;

namespace Repository.Test
{
    [TestClass]
    public class PanelTasksRepositoryMemoryTests
    {
        private PanelTasksRepositoryMemory _tasksRepository;

        [TestInitialize]
        public void Setup()
        {
            _tasksRepository = new PanelTasksRepositoryMemory();
        }

        [TestMethod]
        public void Add_Task_Should_Add_Task_To_Repository()
        { 
            var task = new PanelTask { TaskTitle = "Task A" };
            var result = _tasksRepository.Add(task);
            Assert.IsTrue(_tasksRepository.GetList().Contains(task));
            Assert.AreEqual(task, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_Task_Should_Throw_ArgumentNullException_When_Task_Is_Null()
        {
            _tasksRepository.Add(null);
        }

        [TestMethod]
        public void Remove_Task_Should_Remove_Task_From_Repository()
        {
            var task = new PanelTask { TaskTitle = "Task A" };
            _tasksRepository.Add(task);
            _tasksRepository.Remove(task);
            Assert.IsFalse(_tasksRepository.GetList().Contains(task));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Remove_Task_Should_Throw_ArgumentNullException_When_Task_Is_Null()
        {
            _tasksRepository.Remove(null);
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Correct_Task_By_Title()
        {
        
            var task = new PanelTask { TaskTitle = "Task A" };
            _tasksRepository.Add(task);
            var result = _tasksRepository.FindByParameter("Task A");
            Assert.AreEqual(task, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_Title_Is_Empty()
        {
            _tasksRepository.FindByParameter("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_Title_Is_Null()
        {
            _tasksRepository.FindByParameter(null);
        }

        [TestMethod]
        public void GetList_Should_Return_All_Tasks()
        {
            var task1 = new PanelTask { TaskTitle = "Task A" };
            var task2 = new PanelTask { TaskTitle = "Task B" };
            _tasksRepository.Add(task1);
            _tasksRepository.Add(task2);
            var result = _tasksRepository.GetList();
            Assert.IsTrue(result.Contains(task1));
            Assert.IsTrue(result.Contains(task2));
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException()
        {
            _tasksRepository.Exists("Task A");
        }

        [TestMethod]
        public void Update_Task_Should_Update_Existing_Task()
        { 
            var task = new PanelTask { TaskTitle = "Task A" };
            _tasksRepository.Add(task);
            var updatedTask = new PanelTask { TaskTitle = "Task A", TaskDescription = "Updated Task A" };
            _tasksRepository.Update(updatedTask);
            var result = _tasksRepository.FindByParameter("Task A");
            Assert.AreEqual("Updated Task A", result.TaskDescription);
        }
    }
}
