using BusinessLogic.ExceptionBusinessLogic;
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
    public void CreatePanelTaskToPanel_ValidTask_AddsTaskToRepository()
    {
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 1", Description = "Description", Priority = "Low", ExpirationDate = DateTime.Now.AddDays(5) };
        Team team = new Team { TeamName = "Team A" };
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = team };
        _panelRepository.Add(panel);

        _panelTaskLogic.CreatePanelTaskToPanel(taskDto, "Panel A", "Team A");

        PanelTask createdTask = _taskRepository.FindByParameter("Task 1");
        Assert.IsNotNull(createdTask);
        Assert.AreEqual("Task 1", createdTask.TaskTitle);
        Assert.AreEqual("active", createdTask.TaskStatus);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void CreatePanelTaskToPanel_DuplicateTitle_ThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 1", Description = "Description", Priority = "High", ExpirationDate = DateTime.Now.AddDays(5) };
        _panelTaskLogic.CreatePanelTaskToPanel(taskDto, "Panel A", "Team A");

        _panelTaskLogic.CreatePanelTaskToPanel(taskDto, "Panel A", "Team A");
    }

    [TestMethod]
    public void MoveTaskToBin_ValidTask_MovesTaskToBin()
    {
        User user = new User { Name = "User" };
        PanelTask task = new PanelTask { TaskTitle = "Task 1", TaskStatus = "active", Panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } } };
        _taskRepository.Add(task);

        _panelTaskLogic.MoveTaskToBin("Task 1", user);

        PanelTask binTask = _taskRepository.FindByParameter("Task 1");
        Assert.IsNull(binTask); 
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void MoveTaskToBin_NonExistentTask_ThrowsException()
    {
        User user = new User { Name = "User " };

       _panelTaskLogic.MoveTaskToBin("Nonexistent Task", user);
    }

    [TestMethod]
    public void GetAllTasksFromPanel_ExistingTasks_ReturnsTasks()
    {
        
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 1", Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", Panel = panel });

        List<PanelTask> tasks = _panelTaskLogic.GetAllTasksFromPanel("Panel A", "Team A");
        
        Assert.AreEqual(2, tasks.Count);
    }

    [TestMethod]
    public void GetTasksForPanel_ActiveTasks_ReturnsActiveTasks()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 1", Panel = panel, IsInBin = false, TaskExpirationDate = DateTime.Now.AddDays(2) });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", Panel = panel, IsInBin = true, TaskExpirationDate = DateTime.Now.AddDays(2) });

        List<PanelTaskDto> tasks = _panelTaskLogic.GetTasksForPanel("Panel A", "Team A");

        Assert.AreEqual(1, tasks.Count); 
    }
    
    [TestMethod]
    public void ConvertToDto_ValidPanelTask_ReturnsCorrectDto()
    {
        PanelTask panelTask = new PanelTask
        {
            TaskTitle = "Task 1",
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
        Assert.AreEqual("Task 1", dto.Title);
        Assert.AreEqual("Description", dto.Description);
        Assert.AreEqual("active", dto.Status);
        Assert.AreEqual("Low", dto.Priority);
        Assert.AreEqual("Panel A", dto.PanelName);
        Assert.AreEqual("Team A", dto.PanelTeam);
    }

    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDto_NullPanelTask_ThrowsException()
    {
        _panelTaskLogic.ConvertToDto(null);
    }

    [TestMethod]
    public void ConvertListToDto_ValidTaskList_ReturnsDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>
        {
            new PanelTask
            {
                TaskTitle = "Task 1", TaskDescription = "Description", TaskStatus = "active", TaskPriority = "Low", 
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
        Assert.AreEqual("Task 1", dtos[0].Title);
        Assert.AreEqual("Task 2", dtos[1].Title);
    }

    [TestMethod]
    public void ConvertListToDto_EmptyTaskList_ReturnsEmptyDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>();

        List<PanelTaskDto> dtos = _panelTaskLogic.ConvertListToDto(tasks);

        Assert.AreEqual(0, dtos.Count);
    }

    
    [TestMethod]
    public void ConvertToDomain_ValidDto_ReturnsCorrectPanelTask()
    {
        
        PanelTaskDto taskDto = new PanelTaskDto
        {
            Title = "Task 1",
            Description = "Description",
            Status = "active",
            Priority = "Low",
            ExpirationDate = DateTime.Now.AddDays(5),
            PanelName = "Panel A",
            PanelTeam = "Team A"
        };

        PanelTask panelTask = _panelTaskLogic.ConvertToDomain(taskDto);

        Assert.IsNotNull(panelTask);
        Assert.AreEqual("Task 1", panelTask.TaskTitle);
        Assert.AreEqual("Description", panelTask.TaskDescription);
        Assert.AreEqual("active", panelTask.TaskStatus);
        Assert.AreEqual("Low", panelTask.TaskPriority);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDomain_NullDto_ThrowsException()
    {
        _panelTaskLogic.ConvertToDomain(null);
    }

    
    [TestMethod]
    public void GetExpiredTasksForPanel_ExpiredTasks_ReturnsExpiredTasks()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 1", TaskExpirationDate = DateTime.Now.AddDays(1), Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", TaskExpirationDate = DateTime.Now.AddDays(1), Panel = panel });

        List<PanelTaskDto> expiredTasks = _panelTaskLogic.GetExpiredTasksForPanel("Panel A", "Team A");

        
        Assert.AreEqual(0, expiredTasks.Count);
    }

    [TestMethod]
    public void GetExpiredTasksForPanel_NoExpiredTasks_ReturnsEmptyList()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 1", TaskExpirationDate = DateTime.Now.AddDays(5), Panel = panel });

        
        List<PanelTaskDto> expiredTasks = _panelTaskLogic.GetExpiredTasksForPanel("Panel A", "Team A");

        Assert.AreEqual(0, expiredTasks.Count);
    }

    [TestMethod]
    public void ModifyPanelTask_ValidModification_ModifiesTask()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask originalTask = new PanelTask { TaskTitle = "Task 1", TaskDescription = "Description", TaskPriority = "Low", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(originalTask);

        PanelTaskDto updatedTaskDto = new PanelTaskDto { Title = "Updated Task", Description = "Updated Description", Priority = "High", ExpirationDate = DateTime.Now.AddDays(5) };

        _panelTaskLogic.ModifyPanelTask(new User(), updatedTaskDto, "Panel A", "Team A", "Task 1");

        PanelTask modifiedTask = _taskRepository.FindByParameter("Updated Task");
        Assert.IsNotNull(modifiedTask);
        Assert.AreEqual("Updated Description", modifiedTask.TaskDescription);
        Assert.AreEqual("High", modifiedTask.TaskPriority);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void ModifyPanelTask_DuplicateTitle_ThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        _panelRepository.Add(panel);
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 1", TaskDescription = "Description", Panel = panel });
        _taskRepository.Add(new PanelTask { TaskTitle = "Task 2", TaskDescription = "Another Task", Panel = panel });

        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 2", Description = "Updated Description", Priority = "Low", ExpirationDate = DateTime.Now.AddDays(5) };

        _panelTaskLogic.ModifyPanelTask(new User(), taskDto, "Panel A", "Team A", "Task 1");
    }

    
    [TestMethod]
    public void DeletePanelTask_ValidTask_RemovesTaskFromRepository()
    {
        User user = new User { Name = "User" };
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { TaskTitle = "Task 1", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(task);

        _panelTaskLogic.DeletePanelTask(user, "Panel A", "Team A", "Task 1", true);

        PanelTask deletedTask = _taskRepository.FindByParameter("Task 1");
        Assert.IsNull(deletedTask);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelTaskLogicException))]
    public void DeletePanelTask_TaskNotFound_ThrowsException()
    {
        _panelTaskLogic.DeletePanelTask(new User(), "Panel A", "Team A", "Nonexistent Task", true);
    }

    [TestMethod]
    public void DeletePanelTask_BinFullWithConfirmation_RemovesTasks()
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
    public void DeletePanelTask_BinFullWithoutConfirmation_ThrowsException()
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
    public void GetTaskForFront_ValidTask_ReturnsCorrectDto()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { TaskTitle = "Task 1", TaskDescription = "Description", Panel = panel };
        _panelRepository.Add(panel);
        _taskRepository.Add(task);

        PanelTaskDto taskDto = _panelTaskLogic.GetTaskForFront("Panel A", "Team A", "Task 1");

        Assert.IsNotNull(taskDto);
        Assert.AreEqual("Task 1", taskDto.Title);
        Assert.AreEqual("Description", taskDto.Description);
    }


}