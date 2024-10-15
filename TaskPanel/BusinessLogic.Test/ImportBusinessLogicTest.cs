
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
        private IRepository<User, string> _userRepository;
        private IRepository<Team,string> _teamRepository;
        private PanelBusinessLogic _panelLogic;
        private UsersBusinessLogic _usersLogic;
        private TeamsBusinessLogic _teamsLogic;
        private User _loggedUser;


        [TestInitialize]
        public void Setup()
        {
            _panelRepository = new PanelRepositoryMemory();
            _panelTaskRepository = new PanelTasksRepositoryMemory();
            _userRepository = new UserRepositoryMemory();
            _teamRepository = new TeamsRepositoryMemory();
            _usersLogic = new UsersBusinessLogic(_userRepository);
            _teamsLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
            _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository,_teamsLogic);
            _importLogic = new ImportBusinessLogic(_panelRepository, _panelTaskRepository,_panelLogic);
            
            
            var team = new Team { TeamName = "Team1" };
            _teamRepository.Add(team);

            var initialPanel = new Panel
            {
                PanelName = "Panel1",
                PanelTeam = team, 
                ListPanelTask = new List<PanelTask>()
            };
            _panelRepository.Add(initialPanel);

            _loggedUser = new User { Name = "TestUser" };
        }

        [TestMethod]
        public void ImportTasks_ShouldImportSuccessfully_WhenDataIsValid()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,Panel1,Team1"
            };

            _importLogic.ImportTasks(lines, _loggedUser);

            var panel = _panelRepository.FindByParameter("Panel1");
            Assert.IsNotNull(panel);  
            Assert.IsNotNull(panel.ListPanelTask); 
            Assert.AreEqual(1, panel.ListPanelTask.Count);
            Assert.AreEqual("Task 1", panel.ListPanelTask.First().TaskTitle);
        }
        
        [TestMethod]
        [ExpectedException(typeof(ImportLogicException), "The CSV file is empty, no tasks were imported.")]
        public void ImportTasks_ShouldThrowException_WhenFileIsEmpty()
        {
            
            string[] lines = Array.Empty<string>();

            _importLogic.ImportTasks(lines, _loggedUser);
        }

        [TestMethod]
        public void ImportTasks_ShouldLogError_WhenLineHasIncorrectNumberOfColumns()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,Panel1" 
            };

            var logFileName = $"ErrorsImport-{_loggedUser.Name}.txt";
            var logFilePath = Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName, logFileName);

            if (File.Exists(logFilePath))
            {
                File.Delete(logFilePath);
            }

            try
            {
                _importLogic.ImportTasks(lines, _loggedUser);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("errors were logged"), 
                    $"El mensaje de la excepción fue: {ex.Message}");
            }

            var panel = _panelRepository.FindByParameter("Panel1");
            Assert.AreEqual(0, panel.ListPanelTask.Count);  

            Assert.IsTrue(File.Exists(logFilePath), "El archivo de log no fue creado.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Wrong number of columns"), 
                $"El contenido del log fue: {logContent}");
        }

        [TestMethod]
        public void ImportTasks_ShouldLogError_WhenDateFormatIsInvalid()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,invalid-date,Panel1,Team1"
            };

            var logFileName = $"ErrorsImport-{_loggedUser.Name}.txt";
            var logFilePath = Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName, logFileName);

            if (File.Exists(logFilePath))
            {
                File.Delete(logFilePath);
            }

            try
            {
                _importLogic.ImportTasks(lines, _loggedUser);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("errors were logged"), 
                    $"El mensaje de la excepción fue: {ex.Message}");
            }

            var panel = _panelRepository.FindByParameter("Panel1");
            Assert.AreEqual(0, panel.ListPanelTask.Count, "No se debieron agregar tareas al panel.");

            Assert.IsTrue(File.Exists(logFilePath), "El archivo de log no fue creado.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Invalid date format"), 
                $"El contenido del log fue: {logContent}");
        }



        [TestMethod]
        public void ImportTasks_ShouldLogError_WhenPanelNotFound()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,NonExistentPanel,Team1"
            };

            var logFileName = $"ErrorsImport-{_loggedUser.Name}.txt";
            var logFilePath = Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName, logFileName);

            if (File.Exists(logFilePath))
            {
                File.Delete(logFilePath);
            }

            try
            {
                _importLogic.ImportTasks(lines, _loggedUser);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("errors were logged"), 
                    $"El mensaje de la excepción fue: {ex.Message}");
            }

            var panel = _panelRepository.FindByParameter("NonExistentPanel");
            Assert.IsNull(panel, "No se debió encontrar el panel inexistente.");

            Assert.IsTrue(File.Exists(logFilePath), "El archivo de log no fue creado.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Panel 'NonExistentPanel' not found"), 
                $"El contenido del log fue: {logContent}");
        }
        
        
        
        [TestMethod]
        public void ImportTasks_ShouldLogError_WhenTaskAlreadyExistsInPanel()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,Panel1,Team1"
            };

            _importLogic.ImportTasks(lines, _loggedUser);

            try
            {
                _importLogic.ImportTasks(lines, _loggedUser);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("A task with title 'Task 1' already exists in panel 'Panel1'"));
            }

            var panel = _panelRepository.FindByParameter("Panel1");
            Assert.AreEqual(1, panel.ListPanelTask.Count);  
        }
    }

}

