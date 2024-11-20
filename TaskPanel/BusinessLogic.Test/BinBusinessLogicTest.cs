using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;
using Microsoft.EntityFrameworkCore;


namespace BusinessLogic.Test;

[TestClass]
public class BinBusinessLogicTest
{
    private BinRepositoryMemory _binRepository;
    private BinBusinessLogic _binLogic;
    private PanelTasksRepositoryMemory _tasksRepository;
    private IRepository<Bin, string> _binrepository;
    private IRepository<User, string> _userRepository;
    private PanelRepositoryMemory _panelRepository;
    private SqlContext _context;
    private User _admin;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);

        _binRepository = new BinRepositoryMemory(_context);
        _tasksRepository = new PanelTasksRepositoryMemory(_context);
        _userRepository = new UserRepositoryMemory(_context);
        _binLogic = new BinBusinessLogic(_tasksRepository, _binRepository,
            new SessionBusinessLogic(_userRepository, new SessionRepository()));
        _panelRepository = new PanelRepositoryMemory(_context);

        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();

        _admin = new User
        {
            Name = "Juan",
            LastName = "Smith",
            EmailAddress = "juan.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator",
            binUser = new Bin
            {
                Id = -1,
                CantMax = 10,
                CantAct = 2,
                Tasks = new List<PanelTask>
                {
                    new PanelTask
                    {
                        TaskTitle = "Task 1",
                        TaskDescription = "Description 1",
                        TaskStatus = "active",
                        TaskPriority = "High",
                        TaskExpirationDate = DateTime.Now.AddDays(5),
                        IsInBin = true,
                        BinId = -1,
                        Panel = new Panel { PanelName = "Panel 1" }
                    },
                    new PanelTask
                    {
                        TaskTitle = "Task 2",
                        TaskDescription = "Description 2",
                        TaskStatus = "active",
                        TaskPriority = "Low",
                        TaskExpirationDate = DateTime.Now.AddDays(2),
                        IsInBin = true,
                        BinId = -1,
                        Panel = new Panel { PanelName = "Panel 2" }
                    }
                }
            }
        };
        _context.Users.Add(_admin);
        _context.SaveChanges();
    }

    [TestMethod]
    public void IsBinFullBinNotFullReturnsFalse()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 5,
                Tasks = new List<PanelTask>()
            }
        };

        bool result = _binLogic.IsBinFull(user);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsBinFullBinFullReturnsTrue()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 10,
                Tasks = new List<PanelTask>()
            }
        };

        bool result = _binLogic.IsBinFull(user);

        Assert.IsTrue(result);
    }

    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void GetUserBinTasksNullUserThrowsException()
    {
        _binLogic.GetUserBinTasks(null);
    }

    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void DeleteAllTasksNullUserThrowsException()
    {
        _binLogic.DeleteAllTasks(null);
    }

    [TestMethod]
    public void ConvertListToDtoValidListReturnsDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>
        {
            new PanelTask { TaskTitle = "Task 4", Panel = new Panel { PanelName = "Panel A" } },
            new PanelTask { TaskTitle = "Task 2", Panel = new Panel { PanelName = "Panel B" } }
        };

        List<PanelTaskDto> dtos = _binLogic.ConvertListToDto(tasks);

        Assert.AreEqual(2, dtos.Count);
        Assert.AreEqual("Task 4", dtos[0].Title);
        Assert.AreEqual("Panel A", dtos[0].PanelName);
        Assert.AreEqual("Task 2", dtos[1].Title);
        Assert.AreEqual("Panel B", dtos[1].PanelName);
    }


    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void ConvertListToDtoNullListThrowsException()
    {
        _binLogic.ConvertListToDto(null);
    }


    [TestMethod]
    public void ConvertToDtoValidTaskReturnsDto()
    {
        PanelTask task = new PanelTask
        {
            TaskTitle = "Task 4",
            TaskDescription = "Task description",
            TaskStatus = "active",
            TaskPriority = "high",
            TaskExpirationDate = DateTime.Now.AddDays(5),
            Panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } }
        };

        PanelTaskDto dto = _binLogic.ConvertToDto(task);

        Assert.IsNotNull(dto);
        Assert.AreEqual("Task 4", dto.Title);
        Assert.AreEqual("Task description", dto.Description);
        Assert.AreEqual("active", dto.Status);
        Assert.AreEqual("high", dto.Priority);
        Assert.AreEqual("Panel A", dto.PanelName);
        Assert.AreEqual("Team A", dto.PanelTeam);
    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDtoNullTaskThrowsException()
    {
        _binLogic.ConvertToDto(null);
    }

}