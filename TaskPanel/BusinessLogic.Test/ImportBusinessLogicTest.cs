/*
using System.Text;
using Domain;
using Repository;
using BusinessLogic.ExceptionBusinessLogic;
using Dtos;
using Microsoft.EntityFrameworkCore;


namespace BusinessLogic.Test;

    [TestClass]
    public class ImportBusinessLogicTest
    {
        private ImportBusinessLogic _importLogic;
        private IRepository<Panel, string> _panelRepository;
        private IRepository<PanelTask, string> _panelTaskRepository;
        private IRepository<User, string> _userRepository;
        private IRepository<Team, string> _teamRepository;
        private IRepository<Bin, string> _binRepository;
        private IRepository<Epic, int> _epicRepository;
        
        private PanelBusinessLogic _panelLogic;
        private UsersBusinessLogic _usersLogic;
        private TeamsBusinessLogic _teamLogic;
        private SqlContext _context;
        
        private User _admin;
        private TeamDto _team;
        private PanelDto _panel;


        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);
            
            _panelRepository = new PanelRepositoryMemory(_context);
            _panelTaskRepository = new PanelTasksRepositoryMemory(_context);
            _userRepository = new UserRepositoryMemory(_context);
            _teamRepository = new TeamsRepositoryMemory(_context);
            _binRepository = new BinRepositoryMemory(_context);
            _epicRepository = new EpicRepositoryMemory(_context);
            
            _usersLogic = new UsersBusinessLogic(_userRepository, _binRepository);
            _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
            _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic, _userRepository);
            _importLogic = new ImportBusinessLogic(_panelRepository, _panelTaskRepository,_epicRepository);
            
            
            _admin = new User
            {
                Name = "Juan",
                LastName = "Smith",
                EmailAddress = "juan.smith@domain.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "Passw-123",
                Rol = "administrator"
            };
            _userRepository.Add(_admin);
            
            _team = new TeamDto
            {
                Name = "Team A",
                CreationDate = DateTime.Now,
                Description = "Description",
                MaxUsers = 5,
            };
            List<string> members = new List<string> { "juan.smith@domain.com"};
            _teamLogic.CreateTeamToRepo(_admin, _team, members);
            
            _panel = new PanelDto
            {
                Name = "Panel X",
                Team = new TeamDto { Name = "Team A" },
                Creator = _admin,
                Description = "description",
                TeamName = "Team A"
            };
            
            _panelLogic.CreatePanelToTeam(_panel, _admin);
        }
        
        [TestCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [TestMethod]
        public async Task ImportTasks_StreamCsvImportSuccess()
        {
            var csvContent = "Task 1,Description 1,2024-12-31,Panel X,Team A,8";
            var csvStream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

            await _importLogic.ImportTasks(csvStream, ".csv", _admin);

            var panel = _panelRepository.FindByParameter("Panel X");
            Assert.IsNotNull(panel, "The panel should have been created.");
            Assert.AreEqual(1, panel.Tasks.Count, "One task should have been added to the panel.");
            Assert.AreEqual("Task 1", panel.Tasks.First().TaskTitle, "The task title does not match.");
        }

        [TestMethod]
        [ExpectedException(typeof(ImportLogicException))]
        public async Task ImportTasks_EmptyFileThrowsException()
        {
            var csvContent = string.Empty;
            var csvStream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

            await _importLogic.ImportTasks(csvStream, ".csv", _admin);
        }

        [TestMethod]
        public async Task ImportTasksLogErrorWhenLineHasIncorrectNumberOfColumns()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,Panel X,Team A, 8"
            };

            var logFileName = $"ErrorsImport-{_admin.Name}.txt";
            var logFilePath = Path.Combine(
                Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName ?? string.Empty,
                logFileName);

            if (File.Exists(logFilePath))
            {
                File.Delete(logFilePath);
            }

            var csvContent = string.Join(Environment.NewLine, lines);
            var csvStream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

            try
            {
                await _importLogic.ImportTasks(csvStream, ".csv", _admin);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("errors were logged"),
                    $"The exception message was: {ex.Message}");
            }

            var panel = _panelRepository.FindByParameter("Panel X");
            Assert.IsNull(panel, "The panel should not have been created due to the invalid line.");

            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Wrong number of columns"),
                $"The content of the log was: {logContent}");
        }

        [TestMethod]
        public void ImportTasksLogErrorWhenDateFormatIsInvalid()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,invalid-date,Panel1,Team1"
            };

            var logFileName = $"ErrorsImport-{_admin.Name}.txt";
            var logFilePath =
                Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName,
                    logFileName);

            if (File.Exists(logFilePath))
            {
                File.Delete(logFilePath);
            }

            try
            {
                //_importLogic.ImportTasks(lines, _admin);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("errors were logged"),
                    $"The exception message was: {ex.Message}");
            }

            var panel = _panelRepository.FindByParameter("Panel1");
            Assert.AreEqual(1, panel.Tasks.Count, "No tasks should have been added to the dashboard.");

            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Invalid date format"),
                $"The content of the log was: {logContent}");
        }



        [TestMethod]
        public void ImportTasksLogErrorWhenPanelNotFound()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,NonExistentPanel,Team1"
            };

            var logFileName = $"ErrorsImport-{_admin.Name}.txt";
            var logFilePath =
                Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName,
                    logFileName);

            if (File.Exists(logFilePath))
            {
                File.Delete(logFilePath);
            }

            try
            {
                //_importLogic.ImportTasks(lines, _admin);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("errors were logged"),
                    $"The exception message was: {ex.Message}");
            }

            var panel = _panelRepository.FindByParameter("NonExistentPanel");
            Assert.IsNull(panel, "The non-existent panel should not have been found.");

            Assert.IsTrue(File.Exists(logFilePath), "The log file was not created.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Panel 'NonExistentPanel' not found"),
                $"The content of the log was: {logContent}");
        }


        [TestMethod]
        public void ImportTasksLogErrorWhenTaskAlreadyExistsInPanel()
        {
            string[] lines = new string[]
            {
                "Task 1,Description 1,2024-12-31,Panel1,Team1"
            };

            try
            {
                //_importLogic.ImportTasks(lines, _admin);
            }
            catch (ImportLogicException ex)
            {
                Assert.IsTrue(ex.Message.Contains("A task with title 'Task 1' already exists in panel 'Panel1'"));
            }

            var panel = _panelRepository.FindByParameter("Panel1");
            Assert.AreEqual(1, panel.Tasks.Count);
        }

    }
    */


