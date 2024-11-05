/*using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class PanelTaskBusinessLogicTest
{
    private IRepository<PanelTask, string> _taskRepository;
    private IRepository<Panel, string> _panelRepository;
    private IRepository<Team, string> _teamRepository;
    private IRepository<User, string> _userRepository;
    private BinBusinessLogic _binLogic;
    private PanelBusinessLogic _panelLogic;
    private UsersBusinessLogic _usersLogic;
    private TeamsBusinessLogic _teamLogic;
    private PanelTasksBusinessLogic _panelTaskLogic;


    [TestInitialize]
    public void Setup()
    {
        _taskRepository = new PanelTasksRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        _userRepository = new UserRepositoryMemory();
        _binLogic = new BinBusinessLogic();
        _usersLogic = new UsersBusinessLogic(_userRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic);
        _panelTaskLogic = new PanelTasksBusinessLogic(_taskRepository, _panelLogic, _panelRepository, _teamRepository, _binLogic);


    }

    [TestMethod]
    public void CreatePanelTaskToPanelValidTaskAddsTaskToRepository()
    {
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 3", Description = "Description", Priority = "Low", ExpirationDate = DateTime.Now.AddDays(5) };
        Team team = new Team { TeamName = "Team A" };
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = team };
        _panelRepository.Add(panel);

        _panelTaskLogic.CreatePanelTaskToPanel(taskDto, "Panel A", "Team A");

        PanelTask createdTask = _taskRepository.FindByParameter("Task 3");
        Assert.IsNotNull(createdTask);
        Assert.AreEqual("Task 3", createdTask.TaskTitle);
        Assert.AreEqual("active", createdTask.TaskStatus);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void CreatePanelTaskToPanelDuplicateTitleThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 3", Description = "Description", Priority = "High", ExpirationDate = DateTime.Now.AddDays(5) };
        _panelTaskLogic.CreatePanelTaskToPanel(taskDto, "Panel A", "Team A");

        _panelTaskLogic.CreatePanelTaskToPanel(taskDto, "Panel A", "Team A");
    }

    [TestMethod]
    public void MoveTaskToBinValidTaskMovesTaskToBin()
    {
        User user = new User { Name = "User" };
        PanelTask task = new PanelTask { TaskTitle = "Task 3", TaskStatus = "active", Panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } } };
        _taskRepository.Add(task);

        _panelTaskLogic.MoveTaskToBin("Task 3", user);

        PanelTask binTask = _taskRepository.FindByParameter("Task 3");
        Assert.IsNull(binTask); 
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void MoveTaskToBinNonExistentTaskThrowsException()
    {
        User user = new User { Name = "User " };

       _panelTaskLogic.MoveTaskToBin("Nonexistent Task", user);
    }

    [TestMethod]
    public void GetAllTasksFromPanelExistingTasksReturnsTasks()
    {
        
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", Panel = panel });

        List<PanelTask> tasks = _panelTaskLogic.GetAllTasksFromPanel("Panel A", "Team A");
        
        Assert.AreEqual(2, tasks.Count);
    }

    [TestMethod]
    public void GetTasksForPanelActiveTasksReturnsActiveTasks()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", Panel = panel, IsInBin = false, TaskExpirationDate = DateTime.Now.AddDays(2) });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", Panel = panel, IsInBin = true, TaskExpirationDate = DateTime.Now.AddDays(2) });

        List<PanelTaskDto> tasks = _panelTaskLogic.GetTasksForPanel("Panel A", "Team A");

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
                PanelTeam = new Team { TeamName = "Team A" }
            }
        };

        PanelTaskDto dto = _panelTaskLogic.ConvertToDto(panelTask);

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
        _panelTaskLogic.ConvertToDto(null);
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
                Panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } }
            },
            new PanelTask
            {
                TaskTitle = "Task 2", TaskDescription = "Another Description", TaskStatus = "active", TaskPriority = "Low",
                TaskExpirationDate = DateTime.Now.AddDays(3),
                Panel = new Panel { PanelName = "Panel B", PanelTeam = new Team { TeamName = "Team B" } }
            }
        };

        List<PanelTaskDto> dtos = _panelTaskLogic.ConvertListToDto(tasks);

        Assert.IsNotNull(dtos);
        Assert.AreEqual(2, dtos.Count);
        Assert.AreEqual("Task 3", dtos[0].Title);
        Assert.AreEqual("Task 2", dtos[1].Title);
    }

    [TestMethod]
    public void ConvertListToDtoEmptyTaskListReturnsEmptyDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>();

        List<PanelTaskDto> dtos = _panelTaskLogic.ConvertListToDto(tasks);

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

        PanelTask panelTask = _panelTaskLogic.ConvertToDomain(taskDto);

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
        _panelTaskLogic.ConvertToDomain(null);
    }

    
    [TestMethod]
    public void GetExpiredTasksForPanelExpiredTasksReturnsExpiredTasks()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", TaskExpirationDate = DateTime.Now.AddDays(1), Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", TaskExpirationDate = DateTime.Now.AddDays(1), Panel = panel });

        List<PanelTaskDto> expiredTasks = _panelTaskLogic.GetExpiredTasksForPanel("Panel A", "Team A");

        
        Assert.AreEqual(0, expiredTasks.Count);
    }

    [TestMethod]
    public void GetExpiredTasksForPanelNoExpiredTasksReturnsEmptyList()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", TaskExpirationDate = DateTime.Now.AddDays(5), Panel = panel });

        
        List<PanelTaskDto> expiredTasks = _panelTaskLogic.GetExpiredTasksForPanel("Panel A", "Team A");

        Assert.AreEqual(0, expiredTasks.Count);
    }

    [TestMethod]
    public void ModifyPanelTaskValidModificationModifiesTask()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask originalTask = new PanelTask { TaskTitle = "Task 3", TaskDescription = "Description", TaskPriority = "Low", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(originalTask);

        PanelTaskDto updatedTaskDto = new PanelTaskDto { Title = "Updated Task", Description = "Updated Description", Priority = "High", ExpirationDate = DateTime.Now.AddDays(5) };

        _panelTaskLogic.ModifyPanelTask(new User(), updatedTaskDto, "Panel A", "Team A", "Task 3");

        PanelTask modifiedTask = _taskRepository.FindByParameter("Updated Task");
        Assert.IsNotNull(modifiedTask);
        Assert.AreEqual("Updated Description", modifiedTask.TaskDescription);
        Assert.AreEqual("High", modifiedTask.TaskPriority);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void ModifyPanelTaskDuplicateTitleThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 3", TaskDescription = "Description", Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", TaskDescription = "Another Task", Panel = panel });

        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 2", Description = "Updated Description", Priority = "Low", ExpirationDate = DateTime.Now.AddDays(5) };

        _panelTaskLogic.ModifyPanelTask(new User(), taskDto, "Panel A", "Team A", "Task 3");
    }

    
    [TestMethod]
    public void DeletePanelTaskValidTaskRemovesTaskFromRepository()
    {
        User user = new User { Name = "User" };
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { TaskTitle = "Task 3", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(task);

        _panelTaskLogic.DeletePanelTask(user, "Panel A", "Team A", "Task 3", true);

        PanelTask deletedTask = _taskRepository.FindByParameter("Task 3");
        Assert.IsNull(deletedTask);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void DeletePanelTaskTaskNotFoundThrowsException()
    {
        _panelTaskLogic.DeletePanelTask(new User(), "Panel A", "Team A", "Nonexistent Task", true);
    }

    [TestMethod]
    public void DeletePanelTaskBinFullWithConfirmationRemovesTasks()
    {
        User user = new User 
        { 
            Name = "User", 
            BinUser = new Bin { CantAct = 10, CantMax = 10 }  
        };

        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);

        for (int i = 1; i <= 10; i++)
        {
            PanelTask task = new PanelTask { TaskTitle = $"Task {i}", Panel = panel };
            _taskRepository.Add(task);
        }

        for (int i = 1; i <= 10; i++)
        {
            _panelTaskLogic.DeletePanelTask(user, "Panel A", "Team A", $"Task {i}", true);  // Confirmación = true
        }

        for (int i = 1; i <= 10; i++)
        {
            PanelTask deletedTask = _taskRepository.FindByParameter($"Task {i}");
            Assert.IsNull(deletedTask);  
        }
    }



    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void DeletePanelTaskBinFullWithoutConfirmationThrowsException()
    {
        User user = new User 
        { 
            Name = "User", 
            BinUser = new Bin { CantAct = 10, CantMax = 10 }  
        };

        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);

        for (int i = 1; i <= 10; i++)
        {
            PanelTask task = new PanelTask { TaskTitle = $"Task {i}", Panel = panel };
            _taskRepository.Add(task);
        }

        for (int i = 1; i <= 10; i++)
        {
            _panelTaskLogic.DeletePanelTask(user, "Panel A", "Team A", $"Task {i}", false);  // Confirmación = false
        }
    }


    [TestMethod]
    public void GetTaskForFrontValidTaskReturnsCorrectDto()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { TaskTitle = "Task 3", TaskDescription = "Description", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(task);

        PanelTaskDto taskDto = _panelTaskLogic.GetTaskForFront("Panel A", "Team A", "Task 3");

        Assert.IsNotNull(taskDto);
        Assert.AreEqual("Task 3", taskDto.Title);
        Assert.AreEqual("Description", taskDto.Description);
    }


}*/