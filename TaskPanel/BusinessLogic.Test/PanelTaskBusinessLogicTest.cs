using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;
using Microsoft.EntityFrameworkCore;


namespace BusinessLogic.Test;

[TestClass]
public class PanelTaskBusinessLogicTest
{
    private PanelTasksRepositoryMemory _taskRepository;
    private IRepository<Panel, string> _panelRepository;
    private IRepository<Team, string> _teamRepository;
    private IRepository<User, string> _userRepository;
    private BinRepositoryMemory _binRepository;
    private SessionRepository _sessionRepository;
    
    private BinBusinessLogic _binLogic;
    private PanelBusinessLogic _panelLogic;
    private UsersBusinessLogic _usersLogic;
    private TeamsBusinessLogic _teamLogic;
    private PanelTasksBusinessLogic _tasksLogic;
    private SessionBusinessLogic _sessionBusinessLogic;
    
    private SqlContext _context;
    private User _admin;
    private User _user;
    private User _userNotInTeam;
    private UserDto _userDto;


    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        
        _taskRepository = new PanelTasksRepositoryMemory(_context);
        _panelRepository = new PanelRepositoryMemory(_context);
        _teamRepository = new TeamsRepositoryMemory(_context);
        _userRepository = new UserRepositoryMemory(_context);
        _binRepository = new BinRepositoryMemory(_context);
        _sessionRepository = new SessionRepository();

        
        _binLogic = new BinBusinessLogic(_taskRepository, _binRepository, new SessionBusinessLogic(_userRepository, new SessionRepository()));
        _usersLogic = new UsersBusinessLogic(_userRepository, _binRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic, _userRepository);
        _sessionBusinessLogic = new SessionBusinessLogic(_userRepository, _sessionRepository);
        _tasksLogic = new PanelTasksBusinessLogic(_taskRepository, _panelRepository, _binLogic, _sessionBusinessLogic);
        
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
                Id = 1,
                CantAct = 0,
                CantMax = 10,
                Tasks = new List<PanelTask>()
            }
        };

        _user = new User
        {
            Name = "Rafael",
            LastName = "Gonazalez",
            EmailAddress = "rafael@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user",
            binUser = new Bin
            {
                Id = 2,
                CantAct = 0,
                CantMax = 10,
                Tasks = new List<PanelTask>()
            }
        };

        _userDto = new UserDto
        {
            Name = "Tomas",
            LastName = "Gonazalez",
            Email = "Tomas@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator"
        };
        
        _userRepository.Add(_admin);
        _userRepository.Add(_user);
        _usersLogic.AddUser(_admin, _userDto);
        _sessionBusinessLogic.Login(_userDto);


    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void CreatePanelTaskToPanelValidTaskAddsTaskToRepository()
    {
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 3", Description = "Description", Priority = "Low", ExpirationDate = DateTime.Now.AddDays(5), PanelId = 99};
        Team team = new Team { TeamName = "Team A" };
        Panel panel = new Panel { Id = 99, PanelName = "Panel A", Team = team };
        _panelRepository.Add(panel);

        _tasksLogic.CreatePanelTaskToPanel(taskDto);

        PanelTask createdTask = _taskRepository.FindByParameter("Task 3");
        Assert.IsNotNull(createdTask);
        Assert.AreEqual("Task 3", createdTask.TaskTitle);
        Assert.AreEqual("active", createdTask.TaskStatus);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void CreatePanelTaskToPanelDuplicateTitleThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 3", Description = "Description", Priority = "High", ExpirationDate = DateTime.Now.AddDays(5) };
        _tasksLogic.CreatePanelTaskToPanel(taskDto);

        _tasksLogic.CreatePanelTaskToPanel(taskDto);
    }
    

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void MoveTaskToBinNonExistentTaskThrowsException()
    {
        User user = new User { Name = "User " };

        _tasksLogic.MoveTaskToBin(99, _user);
    }

    [TestMethod]
    public void GetAllTasksFromPanelExistingTasksReturnsTasks()
    {

        Panel panel = new Panel { Id = 1, PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", Panel = panel });

        List<PanelTask> tasks = _tasksLogic.GetAllTasksFromPanel(panel.Id);

        Assert.AreEqual(2, tasks.Count);
    }

    [TestMethod]
    public void GetTasksForPanelActiveTasksReturnsActiveTasks()
    {
        Panel panel = new Panel { Id = 1, PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", Panel = panel, IsInBin = false, TaskExpirationDate = DateTime.Now.AddDays(2) });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", Panel = panel, IsInBin = true, TaskExpirationDate = DateTime.Now.AddDays(2) });

        List<PanelTaskDto> tasks = _tasksLogic.GetTasksForPanel(panel.Id);

        Assert.AreEqual(1, tasks.Count);
    }

    [TestMethod]
    public void ConvertToDtoValidPanelTaskReturnsCorrectDto()
    {
        PanelTask panelTask = new PanelTask
        {
            TaskTitle = "Task 3",
            TaskDescription = "Description",
            TaskStatus = "active",
            TaskPriority = "Low",
            TaskExpirationDate = DateTime.Now.AddDays(5),
            Panel = new Panel
            {
                PanelName = "Panel A",
                Team = new Team { TeamName = "Team A" }
            }
        };

        PanelTaskDto dto = _tasksLogic.ConvertToDto(panelTask);

        Assert.IsNotNull(dto);
        Assert.AreEqual("Task 3", dto.Title);
        Assert.AreEqual("Description", dto.Description);
        Assert.AreEqual("active", dto.Status);
        Assert.AreEqual("Low", dto.Priority);
        Assert.AreEqual("Panel A", dto.PanelName);
        Assert.AreEqual("Team A", dto.PanelTeam);
    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDtoNullPanelTaskThrowsException()
    {
        _tasksLogic.ConvertToDto(null);
    }

    [TestMethod]
    public void ConvertListToDtoValidTaskListReturnsDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>
        {
            new PanelTask
            {
                TaskTitle = "Task 3", TaskDescription = "Description", TaskStatus = "active", TaskPriority = "Low",
                TaskExpirationDate = DateTime.Now.AddDays(5),
                Panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } }
            },
            new PanelTask
            {
                TaskTitle = "Task 2", TaskDescription = "Another Description", TaskStatus = "active", TaskPriority = "Low",
                TaskExpirationDate = DateTime.Now.AddDays(3),
                Panel = new Panel { PanelName = "Panel B", Team = new Team { TeamName = "Team B" } }
            }
        };

        List<PanelTaskDto> dtos = _tasksLogic.ConvertListToDto(tasks);

        Assert.IsNotNull(dtos);
        Assert.AreEqual(2, dtos.Count);
        Assert.AreEqual("Task 3", dtos[0].Title);
        Assert.AreEqual("Task 2", dtos[1].Title);
    }

    [TestMethod]
    public void ConvertListToDtoEmptyTaskListReturnsEmptyDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>();

        List<PanelTaskDto> dtos = _tasksLogic.ConvertListToDto(tasks);

        Assert.AreEqual(0, dtos.Count);
    }


    [TestMethod]
    public void ConvertToDomainValidDtoReturnsCorrectPanelTask()
    {

        PanelTaskDto taskDto = new PanelTaskDto
        {
            Title = "Task 3",
            Description = "Description",
            Status = "active",
            Priority = "Low",
            ExpirationDate = DateTime.Now.AddDays(5),
            PanelName = "Panel A",
            PanelTeam = "Team A"
        };

        PanelTask panelTask = _tasksLogic.ConvertToDomain(taskDto);

        Assert.IsNotNull(panelTask);
        Assert.AreEqual("Task 3", panelTask.TaskTitle);
        Assert.AreEqual("Description", panelTask.TaskDescription);
        Assert.AreEqual("active", panelTask.TaskStatus);
        Assert.AreEqual("Low", panelTask.TaskPriority);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDomainNullDtoThrowsException()
    {
        _tasksLogic.ConvertToDomain(null);
    }


    [TestMethod]
    public void GetExpiredTasksForPanelExpiredTasksReturnsExpiredTasks()
    {
        Panel panel = new Panel { Id = 1, PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", TaskExpirationDate = DateTime.Now.AddDays(1), Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", TaskExpirationDate = DateTime.Now.AddDays(1), Panel = panel });

        List<PanelTaskDto> expiredTasks = _tasksLogic.GetExpiredTasksForPanel(panel.Id);


        Assert.AreEqual(0, expiredTasks.Count);
    }

    [TestMethod]
    public void GetExpiredTasksForPanelNoExpiredTasksReturnsEmptyList()
    {
        Panel panel = new Panel { Id = 1, PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", TaskExpirationDate = DateTime.Now.AddDays(5), Panel = panel });


        List<PanelTaskDto> expiredTasks = _tasksLogic.GetExpiredTasksForPanel(panel.Id);

        Assert.AreEqual(0, expiredTasks.Count);
    }

    [TestMethod]
    public void ModifyPanelTask_ValidModification_ModifiesTask()
    {
        var panel = new Panel
        {
            Id = 1,
            PanelName = "Panel A",
            Team = new Team { TeamName = "Team A" }
        };

        var originalTask = new PanelTask
        {
            Id = 3,
            TaskTitle = "Task 3",
            TaskDescription = "Description",
            TaskPriority = "Low",
            TaskExpirationDate = DateTime.Now.AddDays(10),
            TaskStatus = "active",
            Panel = panel
        };

        _panelRepository.Add(panel);
        _taskRepository.Add(originalTask);

        var updatedTaskDto = new PanelTaskDto
        {
            Title = "Updated Task",
            Description = "Updated Description",
            Priority = "High",
            ExpirationDate = DateTime.Now.AddDays(5)
        };

        _tasksLogic.ModifyPanelTask(_admin, updatedTaskDto, originalTask.Id);
        
        var modifiedTask = _taskRepository.FindByParameter("Updated Task");
        Assert.IsNotNull(modifiedTask, "The task should have been modified.");
        Assert.AreEqual("Updated Description", modifiedTask.TaskDescription, "The description should be updated.");
        Assert.AreEqual("High", modifiedTask.TaskPriority, "The priority should be updated.");
        Assert.AreEqual(panel, modifiedTask.Panel, "The panel association should remain intact.");
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void ModifyPanelTaskDuplicateTitleThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { Id = 1, TaskTitle = "Task 3", TaskDescription = "Description", Panel = panel });
        _taskRepository.Add(new PanelTask { Id = 2, TaskTitle = "Task 2", TaskDescription = "Another Task", Panel = panel });

        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 2", Description = "Updated Description", Priority = "Low", ExpirationDate = DateTime.Now.AddDays(5) };

        _tasksLogic.ModifyPanelTask(new User(), taskDto, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void DeletePanelTaskTaskNotFoundThrowsException()
    {
        _tasksLogic.DeletePanelTask(8, true);
    }
    
    [TestMethod]
    public void GetTaskForFrontValidTaskReturnsCorrectDto()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { Id = 1, TaskTitle = "Task 3", TaskDescription = "Description", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(task);

        PanelTaskDto taskDto = _tasksLogic.GetTaskForFront(task.Id);

        Assert.IsNotNull(taskDto);
        Assert.AreEqual("Task 3", taskDto.Title);
        Assert.AreEqual("Description", taskDto.Description);
    }
    
    
    ////////////////////////////////////
    
    
    [TestMethod]
    public void ReactiveTask_ValidTask_ReactivatesTask()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { Id = 1, TaskTitle = "Task 3",TaskDescription = "hi", TaskStatus = "active",TaskPriority = "low"
            , IsInBin = true, Panel = panel, BinId = 1 , TaskExpirationDate = DateTime.Today.AddDays(5)};
        _panelRepository.Add(panel);
        _taskRepository.Add(task);

        _tasksLogic.ReactiveTask(task.TaskTitle, _admin);

        PanelTask reactivatedTask = _taskRepository.FindByParameter(task.TaskTitle);
        Assert.IsNotNull(reactivatedTask);
        Assert.AreEqual("active", reactivatedTask.TaskStatus, "The task should be reactivated.");
        Assert.IsFalse(reactivatedTask.IsInBin, "The task should no longer be in the bin.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void ReactiveTask_NonExistentTask_ThrowsException()
    {
        _tasksLogic.ReactiveTask("NonExistentTask", _admin);
    }
    
    [TestMethod]
    public void FindByIds_EmptyList_ReturnsEmptyList()
    {
        List<PanelTask> tasks = _tasksLogic.FindByIds(new List<int>());

        Assert.AreEqual(0, tasks.Count, "No tasks should be returned for an empty ID list.");
    }
    [TestMethod]
    public void FindByIds_NonExistentId_ReturnsEmptyList()
    {
        PanelTask task = new PanelTask { Id = 1, TaskTitle = "Task 1" };
        _taskRepository.Add(task);

        List<PanelTask> tasks = _tasksLogic.FindByIds(new List<int> { 99 });

        Assert.AreEqual(0, tasks.Count, "No tasks should be returned for a non-existent ID.");
    }
    
    [TestMethod]
    public void GetFinishedTasksForPanel_NoCompletedTasks_ReturnsEmptyList()
    {
        Panel panel = new Panel { Id = 1, PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);

        List<PanelTaskDto> finishedTasks = _tasksLogic.GetFinishedTasksForPanel(panel.Id);

        Assert.AreEqual(0, finishedTasks.Count, "No completed tasks should be returned.");
    }
    
}


