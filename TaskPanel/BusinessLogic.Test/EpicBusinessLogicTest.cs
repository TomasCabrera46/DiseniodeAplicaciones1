using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Repository;
using Dtos;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Tests
{
    [TestClass]
    public class EpicBusinessLogicTests
    {
        private EpicRepositoryMemory _epicRepository;
        private PanelRepositoryMemory _panelRepository;
        private SessionRepository _sessionRepository;
        private UserRepositoryMemory _usersRepository;
        private TeamsRepositoryMemory _teamRepository;
        private PanelTasksRepositoryMemory _panelTaskRepository;
        private BinRepositoryMemory _binRepository;

        private SessionBusinessLogic _sessionBusinessLogic;
        private PanelBusinessLogic _panelBusinessLogic;
        private PanelTasksBusinessLogic _panelTasksBusinessLogic;
        private UsersBusinessLogic _userLogic;
        private TeamsBusinessLogic _teamLogic;
        private BinBusinessLogic _binBusinessLogic;

        private EpicBusinessLogic _epicBusinessLogic;
        private SqlContext _context;
        private User _admin;
        private User _user;
        private UserDto _adminDto;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);

            _epicRepository = new EpicRepositoryMemory(_context);
            _panelRepository = new PanelRepositoryMemory(_context);
            _usersRepository = new UserRepositoryMemory(_context);
            _teamRepository = new TeamsRepositoryMemory(_context);
            _panelTaskRepository = new PanelTasksRepositoryMemory(_context);
            _sessionRepository = new SessionRepository();
            _binRepository = new BinRepositoryMemory(_context);

            _userLogic = new UsersBusinessLogic(_usersRepository, _binRepository);
            _sessionBusinessLogic = new SessionBusinessLogic(_usersRepository, _sessionRepository);
            _teamLogic = new TeamsBusinessLogic(_teamRepository, _userLogic, _panelRepository);
            _binBusinessLogic = new BinBusinessLogic(_panelTaskRepository, _binRepository, _sessionBusinessLogic);
            _panelTasksBusinessLogic = new PanelTasksBusinessLogic(_panelTaskRepository, _panelRepository,
                _binBusinessLogic, _sessionBusinessLogic);
            _panelBusinessLogic = new PanelBusinessLogic(_panelRepository, _userLogic, _teamRepository, _teamLogic,
                _usersRepository);
            _epicBusinessLogic = new EpicBusinessLogic(_sessionBusinessLogic, _epicRepository, _panelBusinessLogic,
                _panelRepository, _panelTasksBusinessLogic);

            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _admin = new User
            {
                Name = "Juan",
                LastName = "Smith",
                EmailAddress = "juan.smith@domain.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "Passw-123",
                Rol = "administrator"
            };

            _user = new User
            {
                Name = "Rafael",
                LastName = "Gonazalez",
                EmailAddress = "rafael@domain.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "Passw-123",
                Rol = "user"
            };

            _adminDto = new UserDto()
            {
                Name = "Javier",
                LastName = "Gonazalez",
                Email = "javier@domain.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Password = "Passw-123",
                Rol = "administrator"
            };


            _usersRepository.Add(_admin);
            _usersRepository.Add(_user);
            _userLogic.AddUser(_admin, _adminDto);
            _sessionBusinessLogic.Login(_adminDto);
        }

        [TestMethod]
        [ExpectedException(typeof(EpicLogicException))]
        public void CreateEpic_ShouldThrowException_WhenNewEpicIsNull()
        {
            EpicDto newEpic = null;
            _epicBusinessLogic.CreateEpic(newEpic);
        }

        [TestMethod]
        public void CreateEpic_ShouldAddEpic_WhenAllConditionsAreMet()
        {
            var loggedUser = _sessionBusinessLogic.GetSessionUser();
            var panel = new Panel
                { Id = 1, PanelName = "Test Panel", Team = new Team { Users = new List<User> { loggedUser } } };
            var newEpic = new EpicDto
            {
                Title = "New Epic",
                Description = "Not Null",
                ExpirationDate = DateTime.Today.AddDays(5),
                PanelId = 1,
                Priority = "High",
            };

            _panelRepository.Add(panel);
            _epicBusinessLogic.CreateEpic(newEpic);
            Assert.AreEqual(1, _epicRepository.GetList().Count);
            Assert.IsTrue(_epicRepository.Exists(newEpic.Title));
        }

        [TestMethod]
        public void GetAllEpicsForPanel_ShouldReturnEpicDtos()
        {
            int panelId = 1;

            var panel = new Panel
            {
                Id = panelId,
                PanelName = "Test Panel",
                Team = new Team { Id = 1, TeamName = "Test Team", Users = new List<User>() }
            };

            _panelRepository.Add(panel);

            _epicRepository.Add(new Epic
            {
                Id = 1,
                Title = "Epic1",
                Description = "Not Null",
                ExpirationDate = DateTime.Today.AddDays(5),
                Priority = "High",
                PanelId = panelId,
                Panel = panel,
                PanelTasks = new List<PanelTask>()
            });

            _epicRepository.Add(new Epic
            {
                Id = 2,
                Title = "Epic2",
                Description = "Not Null",
                ExpirationDate = DateTime.Today.AddDays(5),
                Priority = "High",
                PanelId = panelId,
                Panel = panel,
                PanelTasks = new List<PanelTask>()
            });

            var result = _epicBusinessLogic.GetAllEpicsForPanel(panelId);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Epic1", result[0].Title);
            Assert.AreEqual("Epic2", result[1].Title);
        }

        [TestMethod]
        [ExpectedException(typeof(EpicLogicException))]
        public void DeleteEpicFromPanel_NonExistentEpic_ThrowsException()
        {
            _epicBusinessLogic.DeleteEpicFromPanel(99); // Epic ID inexistente
        }

        [TestMethod]
        public void DeleteEpicFromPanel_AdminUser_DeletesEpicSuccessfully()
        {
            var epic = new Epic
            {
                Id = 1,
                Title = "Test Epic",
                Description = "Test Description",
                ExpirationDate = DateTime.Today.AddDays(5),
                Panel = new Panel
                {
                    Id = 1,
                    PanelName = "Test Panel",
                    Team = new Team { Users = new List<User> { _admin } }
                }
            };

            _epicRepository.Add(epic);

            _epicBusinessLogic.DeleteEpicFromPanel(1);
            Assert.IsFalse(_epicRepository.Exists("Test Epic"), "Epic must be deleted.");
        }

        [TestMethod]
        [ExpectedException(typeof(EpicLogicException))]
        public void ModifyEpic_NullId_ThrowsException()
        {
            var epicDto = new EpicDto { Id = null, PanelId = 1, Title = "Updated Epic" };
            _epicBusinessLogic.ModifyEpic(epicDto);
        }

        [TestMethod]
        public void ModifyEpic_ValidChanges_UpdatesEpicSuccessfully()
        {
            var panel = new Panel
                { Id = 1, PanelName = "Test Panel", Team = new Team { Users = new List<User> { _admin } } };
            var epic = new Epic
            {
                Id = 1,
                Title = "Old Title",
                Description = "Old Description",
                Priority = "Low",
                ExpirationDate = DateTime.Today.AddDays(10),
                Panel = panel
            };

            _panelRepository.Add(panel);
            _epicRepository.Add(epic);

            var epicDto = new EpicDto
            {
                Id = 1,
                Title = "Updated Title",
                Description = "Updated Description",
                Priority = "High",
                ExpirationDate = DateTime.Today.AddDays(20),
                PanelId = 1
            };

            _epicBusinessLogic.ModifyEpic(epicDto);

            var updatedEpic = _epicRepository.FindById(1);
            Assert.AreEqual("Updated Title", updatedEpic.Title);
            Assert.AreEqual("Updated Description", updatedEpic.Description);
            Assert.AreEqual("High", updatedEpic.Priority);
        }

        [TestMethod]
        public void GetEpicEfforts_ValidEpic_ReturnsCorrectEfforts()
        {
            var epic = new Epic
            {
                Id = 1,
                PanelTasks = new List<PanelTask>
                {
                    new PanelTask { EstimateTime = 5, RealTime = 3 },
                    new PanelTask { EstimateTime = 10, RealTime = 8 }
                },
                Panel = new Panel { Id = 1, PanelName = "Test Panel", Team = new Team { TeamName = "Team A" } }
            };

            _epicRepository.Add(epic);

            var (estimated, actual) = _epicBusinessLogic.GetEpicEfforts(1);
            Assert.AreEqual(15, estimated);
            Assert.AreEqual(11, actual);
        }

        [TestMethod]
        public void GetTasksForEpic_ValidEpic_ReturnsTasks()
        {
            // Crear y configurar los objetos necesarios
            var team = new Team { TeamName = "Team A" };
            var panel = new Panel { Id = 1, PanelName = "Test Panel", Team = team, Tasks = new List<PanelTask>() };

            // Configurar la épica y sus tareas
            var epic = new Epic
            {
                Id = 1,
                Panel = panel,
                PanelTasks = new List<PanelTask>
                {
                    new PanelTask { Id = 1, TaskTitle = "Task 1", Panel = panel, EpicId = 1 },
                    new PanelTask { Id = 2, TaskTitle = "Task 2", Panel = panel, EpicId = 1}
                }
            };
            _panelRepository.Add(panel);
            _epicRepository.Add(epic);

            var tasks = _epicBusinessLogic.GetTasksForEpic(1, true);
            
            Assert.AreEqual(2, tasks.Count);
            Assert.AreEqual("Task 1", tasks[0].Title);
            Assert.AreEqual("Task 2", tasks[1].Title);
        }


        [TestMethod]
        [ExpectedException(typeof(UnauthorizedAccessException))]
        public void ModifyEpic_UserWithoutPermissions_ThrowsException()
        {
            var panel = new Panel
                { Id = 1, PanelName = "Test Panel", Team = new Team { Users = new List<User> { _admin } } };
            var epic = new Epic
            {
                Id = 1,
                Title = "Old Title",
                Description = "Old Description",
                Priority = "Low",
                ExpirationDate = DateTime.Today.AddDays(10),
                Panel = panel
            };

            _panelRepository.Add(panel);
            _epicRepository.Add(epic);

            var epicDto = new EpicDto
            {
                Id = 1,
                Title = "Updated Title",
                Description = "Updated Description",
                Priority = "High",
                ExpirationDate = DateTime.Today.AddDays(20),
                PanelId = 1
            };

            _sessionBusinessLogic.Login(new UserDto { Email = _user.EmailAddress, Password = _user.Password });
            _epicBusinessLogic.ModifyEpic(epicDto);
        }

        [TestMethod]
        [ExpectedException(typeof(EpicLogicException))]
        public void CreateEpic_PanelDoesNotExist_ThrowsException()
        {
            var newEpic = new EpicDto
            {
                Title = "New Epic",
                Description = "Test Description",
                ExpirationDate = DateTime.Today.AddDays(5),
                PanelId = 99, 
                Priority = "High"
            };

            _epicBusinessLogic.CreateEpic(newEpic);
        }

        
        [TestMethod]
        public void ConvertListToDto_ValidEpicList_ReturnsDtos()
        {
            var panel = new Panel { Id = 1, PanelName = "Test Panel", Team = new Team { TeamName = "Team A" } };
            var epic1 = new Epic { Id = 1, Title = "Epic1", Panel = panel,
                PanelTasks = new List<PanelTask>
                {
                    new PanelTask{Id = 1, TaskTitle = "Task 1", Panel = panel, EpicId = 1},
                } };
            var epic2 = new Epic
            {
                Id = 2, Title = "Epic2", Panel = panel,
                PanelTasks = new List<PanelTask>() {new PanelTask{ Id = 2, TaskTitle = "Task 2", Panel = panel, EpicId = 2}},
            };

            _panelRepository.Add(panel);
            _epicRepository.Add(epic1);
            _epicRepository.Add(epic2);

            var epicDtos = _epicBusinessLogic.ConvertListToDto(new List<Epic> { epic1, epic2 });

            Assert.AreEqual(2, epicDtos.Count);
            Assert.AreEqual("Epic1", epicDtos[0].Title);
            Assert.AreEqual("Epic2", epicDtos[1].Title);
        }

        [TestMethod]
        [ExpectedException(typeof(EpicLogicException))]
        public void GetEpic_NonExistentEpic_ThrowsException()
        {
             _epicBusinessLogic.GetEpic(99);
            
        }
        
        [TestMethod]
        public void GetEpicEfforts_NoTasks_ReturnsZeroEfforts()
        {
            var panel = new Panel
            {
                Id = 1,
                PanelName = "Empty Panel",
                Team = new Team { TeamName = "Team A" }
            };
            var epic = new Epic
            {
                Id = 1,
                Title = "Empty Epic",
                Panel = panel,
                PanelTasks = new List<PanelTask>() 
            };

            _panelRepository.Add(panel);
            _epicRepository.Add(epic);

            var (estimated, actual) = _epicBusinessLogic.GetEpicEfforts(1);

            Assert.AreEqual(0, estimated, "El esfuerzo estimado debería ser 0.");
            Assert.AreEqual(0, actual, "El esfuerzo real debería ser 0.");
        }

    }
}