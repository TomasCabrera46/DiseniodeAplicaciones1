using BusinessLogic;
using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository;
using System;
using System.IO;
using System.Linq;
using BusinessLogic.ExceptionBusinessLogic;
using System.Collections.Generic;

namespace BusinessLogic.Test
{
    [TestClass]
    public class ImportBusinessLogicTest
    {
        private ImportBusinessLogic _importLogic;
        private IRepository<Panel, string> _panelRepository;
        private IRepository<PanelTask, string> _panelTaskRepository;

        [TestInitialize]
        public void Setup()
        {
            _panelRepository = new PanelRepositoryMemory();
            _panelTaskRepository = new PanelTasksRepositoryMemory();

            _importLogic = new ImportBusinessLogic(_panelRepository, _panelTaskRepository);
            
            var initialPanel = new Panel { PanelName = "Panel1", ListPanelTask = new List<PanelTask>() };
            _panelRepository.Add(initialPanel);
        }

        [TestMethod]
        public void ImportTasks_ValidFile_ShouldImportSuccessfully()
        {
            var csvFilePath = Path.GetTempFileName();
            File.WriteAllText(csvFilePath, "TaskTitle,TaskDescription,2024-12-31,Panel1\n" +
                                           "Task 1,Description 1,2024-12-31,Panel1\n" +
                                           "Task 2,Description 2,2024-12-31,Panel1");

            _importLogic.ImportTasks(csvFilePath, "testUser");

            var importedTasks = _panelTaskRepository.GetList();
            Assert.AreEqual(2, importedTasks.Count(), "Expected 2 tasks to be imported.");

            var task1 = importedTasks.FirstOrDefault(t => t.TaskTitle == "Task 1");
            Assert.IsNotNull(task1, "Task 1 was not imported.");
            Assert.AreEqual("Description 1", task1.TaskDescription);
            Assert.AreEqual(new DateTime(2024, 12, 31), task1.TaskExpirationDate);

            var task2 = importedTasks.FirstOrDefault(t => t.TaskTitle == "Task 2");
            Assert.IsNotNull(task2, "Task 2 was not imported.");
            Assert.AreEqual("Description 2", task2.TaskDescription);
            Assert.AreEqual(new DateTime(2024, 12, 31), task2.TaskExpirationDate);

            File.Delete(csvFilePath);
        }
        
        [TestMethod]
        public void ImportTasks_FileWithOnlyHeader_ShouldThrowException()
        {
            var csvFilePathWithHeaderOnly = Path.GetTempFileName();
            File.WriteAllText(csvFilePathWithHeaderOnly, "TaskTitle,TaskDescription,ExpirationDate,Panel\n");

            var exception = Assert.ThrowsException<ImportLogicException>(() => _importLogic.ImportTasks(csvFilePathWithHeaderOnly, "testUser"));
            Assert.AreEqual("The CSV file has no data after the header.", exception.Message);

            var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErrorsImport-testUser.txt");
            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("The file does not contain valid data after the header"), 
                $"The log content does not contain the expected message. Log: {logContent}");

            File.Delete(csvFilePathWithHeaderOnly);
            File.Delete(logFilePath);
        }

        [TestMethod]
        public void ImportTasks_InvalidPanel_ShouldLogErrorWithoutException()
        {
            var csvFilePathWithInvalidPanel = Path.GetTempFileName();
            File.WriteAllText(csvFilePathWithInvalidPanel, "Task 1,Description 1,2024-12-31,InvalidPanel\n");
            _importLogic.ImportTasks(csvFilePathWithInvalidPanel, "testUser", hasHeader: false);
            var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErrorsImport-testUser.txt");
            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");
            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Panel 'InvalidPanel' not found"), 
                $"The log content does not contain the expected message. Log: {logContent}");

            File.Delete(csvFilePathWithInvalidPanel);
            File.Delete(logFilePath);
        }

        [TestMethod]
        public void ImportTasks_EmptyFile_ShouldDoNothing()
        {
            var csvFilePath = Path.GetTempFileName();
            _importLogic.ImportTasks(csvFilePath, "testUser");
            var importedTasks = _panelTaskRepository.GetList();
            Assert.AreEqual(0, importedTasks.Count(), "No imported task expected for empty file.");
            File.Delete(csvFilePath);
        }

        [TestMethod]
        public void ImportTasks_DuplicateTaskTitle_ShouldThrowException()
        {
            var existingPanel = new Panel { PanelName = "PanelDuplicateTaskTitle", ListPanelTask = new List<PanelTask>() };
            _panelRepository.Add(existingPanel);

            var existingTask = new PanelTask
            {
                TaskTitle = "Task 1",
                TaskDescription = "Description 1",
                TaskExpirationDate = new DateTime(2024, 12, 31),
                TaskPriority = "medium",
                TaskStatus = "active",
                Panel = existingPanel
            };
    
            _panelTaskRepository.Add(existingTask);
            existingPanel.ListPanelTask.Add(existingTask);

            Assert.IsTrue(existingPanel.ListPanelTask.Any(t => t.TaskTitle == "Task 1"),
                "The original task was not added to the panel.");

            var csvFilePath = Path.GetTempFileName();
            File.WriteAllText(csvFilePath,
                "TaskTitle,TaskDescription,2024-12-31,PanelDuplicateTaskTitle\n" +
                "Task 1,Description 2,2024-12-31,PanelDuplicateTaskTitle");

            Assert.ThrowsException<ImportLogicException>(() =>
            {
                _importLogic.ImportTasks(csvFilePath, "testUser");
            });

            File.Delete(csvFilePath);
        }
    }
}
