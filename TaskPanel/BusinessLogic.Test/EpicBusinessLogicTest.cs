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
            _panelTasksBusinessLogic = new PanelTasksBusinessLogic(_panelTaskRepository, _panelRepository, _binBusinessLogic, _sessionBusinessLogic);
            _panelBusinessLogic = new PanelBusinessLogic(_panelRepository, _userLogic, _teamRepository, _teamLogic, _usersRepository);
            _epicBusinessLogic = new EpicBusinessLogic(_sessionBusinessLogic, _epicRepository, _panelBusinessLogic, _panelRepository, _panelTasksBusinessLogic);
            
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
            var panel = new Panel { Id = 1, PanelName = "Test Panel", Team = new Team { Users = new List<User> { loggedUser } } };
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
            Assert.IsTrue(_epicRepository.Exists(newEpic.Title));        }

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
    }
}