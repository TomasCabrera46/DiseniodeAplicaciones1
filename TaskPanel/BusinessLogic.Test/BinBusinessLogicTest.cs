using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class BinBusinessLogicTest
{
    
    private BinRepositoryMemory _binRepository;
    private BinBusinessLogic _binLogic;
    
    [TestInitialize]
    public void Setup()
    {
        _binRepository = new BinRepositoryMemory();
        _binLogic = new BinBusinessLogic();
    }
   
    [TestMethod]
    public void IsBinFull_BinNotFull_ReturnsFalse()
    {
        User user = new User
        {
            BinUser = new Bin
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
    public void IsBinFull_BinFull_ReturnsTrue()
    {
        User user = new User
        {
            BinUser = new Bin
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
    public void AddTaskToBin_ValidTask_AddsTaskToBin()
    {
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 0,
                Tasks = new List<PanelTask>()
            }
        };
        PanelTask task = new PanelTask { TaskTitle = "Task 1", IsInBin = false };

        _binLogic.AddTaskToBin(task, user);

        Assert.IsTrue(task.IsInBin);
        Assert.AreEqual(1, user.BinUser.CantAct);
        Assert.AreEqual(1, user.BinUser.Tasks.Count);
        Assert.AreEqual("Task 1", user.BinUser.Tasks[0].TaskTitle);
    }
    
    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void AddTaskToBin_BinFull_ThrowsException()
    {
        
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 10, 
                Tasks = new List<PanelTask>()
            }
        };
        PanelTask task = new PanelTask { TaskTitle = "Task 1" };

        _binLogic.AddTaskToBin(task, user);
    }
    
    
    [TestMethod]
    public void DeleteTask_ValidTask_RemovesTaskFromBin()
    {
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 1,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 1", Panel = new Panel { PanelName = "Panel A" } }
                }
            }
        };
        
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Task 1", PanelName = "Panel A" };

        _binLogic.DeleteTask(taskDto, user);

        Assert.AreEqual(0, user.BinUser.Tasks.Count);
        Assert.AreEqual(0, user.BinUser.CantAct);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void DeleteTask_TaskNotFound_ThrowsException()
    {
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 1,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 1", Panel = new Panel { PanelName = "Panel A" } }
                }
            }
        };
        PanelTaskDto taskDto = new PanelTaskDto { Title = "Nonexistent Task", PanelName = "Panel A" };

        _binLogic.DeleteTask(taskDto, user);
    }
    
    
    [TestMethod]
    public void GetUserBinTasks_ValidUser_ReturnsTasks()
    {
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 2,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 1", Panel = new Panel { PanelName = "Panel A" } },
                    new PanelTask { TaskTitle = "Task 2", Panel = new Panel { PanelName = "Panel B" } }
                }
            }
        };

        List<PanelTaskDto> result = _binLogic.GetUserBinTasks(user);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Task 1", result[0].Title);
        Assert.AreEqual("Task 2", result[1].Title);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void GetUserBinTasks_NullUser_ThrowsException()
    {
        _binLogic.GetUserBinTasks(null);
    }
    
    
    
    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void GetUserBinTasks_EmptyBin_ThrowsException()
    {
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 0,
                Tasks = new List<PanelTask>()
            }
        };

        _binLogic.GetUserBinTasks(user);
    }
    
    
    [TestMethod]
    public void DeleteAllTasks_ValidUser_DeletesAllTasks()
    {
        User user = new User
        {
            BinUser = new Bin
            {
                CantMax = 10,
                CantAct = 2,
                Tasks = new List<PanelTask>
                {
                    new PanelTask { TaskTitle = "Task 1" },
                    new PanelTask { TaskTitle = "Task 2" }
                }
            }
        };
        
        _binLogic.DeleteAllTasks(user);

        Assert.AreEqual(0, user.BinUser.Tasks.Count);
        Assert.AreEqual(0, user.BinUser.CantAct);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void DeleteAllTasks_NullUser_ThrowsException()
    {
        _binLogic.DeleteAllTasks(null);
    }
    
    
    [TestMethod]
    public void ConvertListToDto_ValidList_ReturnsDtoList()
    {
        List<PanelTask> tasks = new List<PanelTask>
        {
            new PanelTask { TaskTitle = "Task 1", Panel = new Panel { PanelName = "Panel A" } },
            new PanelTask { TaskTitle = "Task 2", Panel = new Panel { PanelName = "Panel B" } }
        };

        List<PanelTaskDto> dtos = _binLogic.ConvertListToDto(tasks);

        Assert.AreEqual(2, dtos.Count);
        Assert.AreEqual("Task 1", dtos[0].Title);
        Assert.AreEqual("Panel A", dtos[0].PanelName);
        Assert.AreEqual("Task 2", dtos[1].Title);
        Assert.AreEqual("Panel B", dtos[1].PanelName);
    }
    
    
    
    [TestMethod]
    [ExpectedException(typeof(BinLogicException))]
    public void ConvertListToDto_NullList_ThrowsException()
    {
        _binLogic.ConvertListToDto(null);
    }
    
    
    
    [TestMethod]
    public void ConvertToDto_ValidTask_ReturnsDto()
    {
        PanelTask task = new PanelTask
        {
            TaskTitle = "Task 1",
            TaskDescription = "Task description",
            TaskStatus = "active",
            TaskPriority = "high",
            TaskExpirationDate = DateTime.Now.AddDays(5),
            Panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } }
        };

        PanelTaskDto dto = _binLogic.ConvertToDto(task);

        Assert.IsNotNull(dto);
        Assert.AreEqual("Task 1", dto.Title);
        Assert.AreEqual("Task description", dto.Description);
        Assert.AreEqual("active", dto.Status);
        Assert.AreEqual("high", dto.Priority);
        Assert.AreEqual("Panel A", dto.PanelName);
        Assert.AreEqual("Team A", dto.PanelTeam);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertToDto_NullTask_ThrowsException()
    {
        _binLogic.ConvertToDto(null);
    }


}