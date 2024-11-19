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
    private IRepository<PanelTask, string> _tasksRepository;
    private IRepository<Bin, string> _binrepository;
    private IRepository<User, string> _userRepository;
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
        _binLogic = new BinBusinessLogic(_tasksRepository, _binRepository, new SessionBusinessLogic(_userRepository, new SessionRepository()));
        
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
            binUser = new Bin{
                
                CantMax = 10,
                CantAct = 10,
                Tasks = new List<PanelTask>()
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
    public void AddTaskToBinValidTaskAddsTaskToBin()
    {
        _admin.binUser.CantAct = 0;
        _admin.binUser.Tasks.Clear();
        
        PanelTask task = new PanelTask { TaskTitle = "Task 4", IsInBin = false };

        _binLogic.AddTaskToBin(task, _admin);

        Assert.IsTrue(task.IsInBin, "La tarea debería estar marcada como asignada al bin.");
        Assert.AreEqual(1, _admin.binUser.CantAct, "La cantidad actual de tareas debería incrementarse.");
        Assert.AreEqual(1, _admin.binUser.Tasks.Count, "El número de tareas en el bin debería ser 1.");
        Assert.AreEqual("Task 4", _admin.binUser.Tasks[0].TaskTitle, "El título de la tarea agregada debería coincidir.");
    }

    [TestMethod]
    public void AddTaskToBinBinFullThrowsException()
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
        PanelTask task = new PanelTask { TaskTitle = "Task 4" };

        Assert.ThrowsException<BinLogicException>(() => _binLogic.AddTaskToBin(task, user));
    }


    [TestMethod]
    public void DeleteTaskValidTaskRemovesTaskFromBin()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 1,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 4", Panel = new Panel { PanelName = "Panel A" } }
                }
            }
        };

        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 4", PanelName = "Panel A" };

        _binLogic.DeleteTask(taskDto, user);

        Assert.AreEqual(0, user.binUser.Tasks.Count);
        Assert.AreEqual(0, user.binUser.CantAct);
    }


    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void DeleteTaskTaskNotFoundThrowsException()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 1,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 4", Panel = new Panel { PanelName = "Panel A" } }
                }
            }
        };
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Nonexistent Task", PanelName = "Panel A" };

        _binLogic.DeleteTask(taskDto, user);
    }


    [TestMethod]
    public void GetUserBinTasksValidUserReturnsTasks()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 2,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 4", Panel = new Panel { PanelName = "Panel A" } },
                    new PanelTask { TaskTitle = "Task 2", Panel = new Panel { PanelName = "Panel B" } }
                }
            }
        };

        List<PanelTaskDto> result = _binLogic.GetUserBinTasks(user);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Task 4", result[0].Title);
        Assert.AreEqual("Task 2", result[1].Title);
    }


    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void GetUserBinTasksNullUserThrowsException()
    {
        _binLogic.GetUserBinTasks(null);
    }



    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void GetUserBinTasksEmptyBinThrowsException()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 0,
                Tasks = new List<PanelTask>()
            }
        };

        _binLogic.GetUserBinTasks(user);
    }


    [TestMethod]
    public void DeleteAllTasksValidUserDeletesAllTasks()
    {
        User user = new User
        {
            binUser = new Bin
            {
                CantMax = 10,
                CantAct = 2,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 4" },
                    new PanelTask { TaskTitle = "Task 2" }
                }
            }
        };

        _binLogic.DeleteAllTasks(user);

        Assert.AreEqual(0, user.binUser.Tasks.Count);
        Assert.AreEqual(0, user.binUser.CantAct);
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

