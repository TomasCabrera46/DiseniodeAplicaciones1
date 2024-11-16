using Microsoft.EntityFrameworkCore;
using Domain;

namespace Repository.Test
{
    [TestClass]
    public class PanelTasksRepositoryMemoryTests
    {
        private PanelTasksRepositoryMemory _tasksRepository;
        private SqlContext _context;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);
            _tasksRepository = new PanelTasksRepositoryMemory(_context);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
        }

        [TestMethod]
        public void Add_Task_Should_Add_Task_To_Repository()
        {
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                Team = team
            };
            _context.Panels.Add(panel);
            _context.SaveChanges();

            var task = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Description A",
                Panel = panel
            };

            // Act
            var result = _tasksRepository.Add(task);

            // Assert
            Assert.IsTrue(_tasksRepository.GetList().Contains(task), "Task not found in repository.");
            Assert.AreEqual(task, result, "Returned task does not match the added task.");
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
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                Team = team
            };
            _context.Panels.Add(panel);
            _context.SaveChanges();

            var task = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Description A",
                Panel = panel
            };
            _tasksRepository.Add(task);

            // Act
            _tasksRepository.Remove(task);

            // Assert
            Assert.IsFalse(_tasksRepository.GetList().Contains(task), "Task was not removed from the repository.");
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
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                Team = team
            };
            _context.Panels.Add(panel);
            _context.SaveChanges();

            var task = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Description A",
                Panel = panel
            };
            _tasksRepository.Add(task);

            // Act
            var result = _tasksRepository.FindByParameter("Task A");

            // Assert
            Assert.IsNotNull(result, "Task not found in repository.");
            Assert.AreEqual(task.TaskTitle, result.TaskTitle, "Task titles do not match.");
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
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                Team = team
            };
            _context.Panels.Add(panel);
            _context.SaveChanges();

            var task1 = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Description A",
                Panel = panel
            };

            var task2 = new PanelTask
            {
                TaskTitle = "Task B",
                TaskDescription = "Description B",
                Panel = panel
            };

            _tasksRepository.Add(task1);
            _tasksRepository.Add(task2);

            // Act
            var result = _tasksRepository.GetList();

            // Assert
            Assert.IsTrue(result.Contains(task1), "Task A not found in repository.");
            Assert.IsTrue(result.Contains(task2), "Task B not found in repository.");
        }

        [TestMethod]
        public void Exists_Should_Return_True_If_Task_Exists()
        {
            // Arrange
            var task = new PanelTask { TaskTitle = "Task A" };
            _tasksRepository.Add(task);

            // Act
            var result = _tasksRepository.Exists("Task A");

            // Assert
            Assert.IsTrue(result, "The task exists but the method returned false.");
        }

        [TestMethod]
        public void Exists_Should_Return_False_If_Task_Does_Not_Exist()
        {
            // Act
            var result = _tasksRepository.Exists("Nonexistent Task");

            // Assert
            Assert.IsFalse(result, "The task does not exist but the method returned true.");
        }

        [TestMethod]
        public void Update_Task_Should_Update_Existing_Task()
        {
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                Team = team
            };
            _context.Panels.Add(panel);
            _context.SaveChanges();

            var task = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Description A",
                Panel = panel
            };
            _tasksRepository.Add(task);

            var updatedTask = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Updated Task A",
                TaskPriority = "High",
                TaskStatus = "active",
                Panel = panel,
                TaskExpirationDate = new DateTime(2026, 12, 31),
            };

            // Act
            _tasksRepository.Update(updatedTask);

            // Assert
            var result = _tasksRepository.FindByParameter("Task A");
            Assert.IsNotNull(result, "Updated task not found.");
            Assert.AreEqual("Updated Task A", result.TaskDescription, "Task description was not updated.");
            Assert.AreEqual("High", result.TaskPriority, "Task priority was not updated.");
            Assert.AreEqual("active", result.TaskStatus, "Task status was not updated.");
        }
    }
}


