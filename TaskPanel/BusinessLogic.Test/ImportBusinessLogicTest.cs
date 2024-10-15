/*
using BusinessLogic;
using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository;
using System;
using System.IO;
using System.Linq;
using BusinessLogic.ExceptionBusinessLogic;
using System.Collections.Generic;
using Microsoft.VisualBasic.FileIO;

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
            
            Panel initialPanel = new Panel { PanelName = "Panel1", ListPanelTask = new List<PanelTask>() };
            _panelRepository.Add(initialPanel);
        }

        [TestMethod]
        public void ImportTasks_ValidFile_ShouldImportSuccessfully()
        {
            string projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var csvFilePath = Path.Combine(projectDirectory, "CsvTest", "ValidFile.csv");
            Panel initialPanel = new Panel { PanelName = "Panel1", ListPanelTask = new List<PanelTask>() };
            _panelRepository.Add(initialPanel);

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
            
        }
        
        [TestMethod]
        public void ImportTasks_FileWithOnlyHeader_ShouldThrowException()
        {
            string user = "Nacho";
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var csvFilePathWithHeaderOnly = Path.Combine(projectDirectory, "CsvTest", "FileWithOnlyHeader.csv");

            var exception = Assert.ThrowsException<ImportLogicException>(() => _importLogic.ImportTasks(csvFilePathWithHeaderOnly, user));
            Assert.AreEqual("The CSV file has no data after the header.", exception.Message);

            var logFilePath = Path.Combine(projectDirectory, $"ErrorsImport-{user}.txt");
            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("The file does not contain valid data after the header"),
                $"The log content does not contain the expected message. Log: {logContent}");

        }

        [TestMethod]
        public void ImportTasks_InvalidPanel_ShouldLogErrorWithoutException()
        {
            string user = "Nacho";
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var csvFilePathWithInvalidPanel =  Path.Combine(projectDirectory, "CsvTest", "FileWithInvalidPanel.csv");
            _importLogic.ImportTasks(csvFilePathWithInvalidPanel, user, hasHeader: false);
            var logFilePath = Path.Combine(projectDirectory, $"ErrorsImport-{user}.txt");
            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");
            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Panel 'InvalidPanel' not found"), 
                $"The log content does not contain the expected message. Log: {logContent}");
            
        }

        [TestMethod]
        public void ImportTasks_EmptyFile_ShouldDoNothing()
        {
            string user = "Nacho";
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var csvFilePathEmptyFile =  Path.Combine(projectDirectory, "CsvTest", "EmptyFile.csv");
            _importLogic.ImportTasks(csvFilePathEmptyFile, user);
            var logFilePath = Path.Combine(projectDirectory, $"ErrorsImport-{user}.txt");
            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");
            var importedTasks = _panelTaskRepository.GetList();
            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains(""),
                $"The log content does not contain the expected message. Log: {logContent}");
            Assert.AreEqual(0, importedTasks.Count(), "No imported task expected for empty file.");

        }

        [TestMethod]
        public void ImportTasks_DuplicateTaskTitle_ShouldThrowException()
        {
            string user = "Nacho";
            Panel existingPanel = new Panel { PanelName = "PanelDuplicateTaskTitle", ListPanelTask = new List<PanelTask>() };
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

            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var csvFilePathDuplicateTask =  Path.Combine(projectDirectory, "CsvTest", "FileWithDuplicateTask.csv");
            
            ImportLogicException exception = Assert.ThrowsException<ImportLogicException>(() =>
            {
                _importLogic.ImportTasks(csvFilePathDuplicateTask, user);
            });
            Assert.AreEqual("A task with title 'Task 1' already exists in panel 'PanelDuplicateTaskTitle'", exception.Message);
            
            var logFilePath = Path.Combine(projectDirectory, $"ErrorsImport-{user}.txt");
            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("A task with title 'Task 1' already exists in panel 'PanelDuplicateTaskTitle'"),
                "The log content does not contain the expected duplicate task error. Log content: " + logContent);
            
        }
    }
}
*/
