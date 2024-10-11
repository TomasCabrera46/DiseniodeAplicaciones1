using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class PanelTaskBusinessLogicTest
{
    private PanelTasksBusinessLogic _panelTaskLogic;
    private IRepository<PanelTask, string> _taskRepository;
    private IRepository<Panel, string> _panelRepository;
    private IRepository<Team, string> _teamRepository;
    private BinBusinessLogic _binLogic;
    private BinRepositoryMemory _binRepository;


    [TestInitialize]
    public void Setup()
    {
        _taskRepository = new PanelTasksRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        _binRepository = new BinRepositoryMemory();
        _binLogic = new BinBusinessLogic(_binRepository);
        var _userRepository = new UserRepositoryMemory();

        var panelBusinessLogic =
            new PanelBusinessLogic(_panelRepository, new UsersBusinessLogic(_userRepository), _teamRepository,_binLogic);
        _panelTaskLogic =
            new PanelTasksBusinessLogic(_taskRepository, panelBusinessLogic, _panelRepository, _teamRepository,_binLogic);
    }

    [TestMethod]
    public void ModifyPanelTask_UserInTeam_CanModifyTask()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask task = new PanelTask { TaskTitle = "task1", TaskDescription = "Description 1" };

        panel.ListPanelTask.Add(task);
        team.ListPanel.Add(panel);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);


        _panelTaskLogic.ModifyPanelTask(teamUser, task, panel, "New Title", "New Description");

        Assert.AreEqual("New Title", task.TaskTitle);
        Assert.AreEqual("New Description", task.TaskDescription);
    }

    [TestMethod]
    public void ModifyPanelTask_AdminUser_CanModifyTask()
    {

        User adminUser = new User { Name = "adminUser", EmailAddress = "admin@example.com", Rol = "administrator" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User>() { adminUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask task = new PanelTask { TaskTitle = "Task 1", TaskDescription = "Description 1" };

        panel.ListPanelTask.Add(task);
        team.ListPanel.Add(panel);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        _panelTaskLogic.ModifyPanelTask(adminUser, task, panel, "Admin Title", "Admin Description");

        Assert.AreEqual("Admin Title", task.TaskTitle);
        Assert.AreEqual("Admin Description", task.TaskDescription);
    }

    [TestMethod]
    public void ModifyPanelTaskUserNotInTeamThrowsException()
    {
        User externalUser = new User { Name = "externalUser", EmailAddress = "external@example.com", Rol = "user" };
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask task = new PanelTask { TaskTitle = "Task 1", TaskDescription = "Description 1" };

        panel.ListPanelTask.Add(task);
        team.ListPanel.Add(panel);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        Assert.ThrowsException<PanelTaskLogicException>(() =>
        {
            _panelTaskLogic.ModifyPanelTask(externalUser, task, panel, "Should Fail Title",
                "Should Fail Description");
        });

    }

    [TestMethod]
    public void ModifyPanelTask_TaskNotInPanel_ThrowsException()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask unrelatedTask = new PanelTask
            { TaskTitle = "Unrelated Task", TaskDescription = "Unrelated Description" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        Assert.ThrowsException<PanelTaskLogicException>(() =>
        {
            _panelTaskLogic.ModifyPanelTask(teamUser, unrelatedTask, panel, "Should Fail Title",
                "Should Fail Description");
        });
    }

    [TestMethod]
    public void ModifyPanelTask_DuplicateTaskTitle_ThrowsException()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };

        PanelTask existingTask = new PanelTask { TaskTitle = "Existing Task", TaskDescription = "Description 1" };
        PanelTask newTask = new PanelTask { TaskTitle = "Unique Task", TaskDescription = "Description 2" };

        panel.ListPanelTask.Add(existingTask);
        panel.ListPanelTask.Add(newTask);
        team.ListPanel.Add(panel);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);


        Assert.ThrowsException<PanelTaskLogicException>(() =>
        {
            _panelTaskLogic.ModifyPanelTask(teamUser, newTask, panel, "Existing Task", "Updated Description");
        });

    }

    [TestMethod]
    public void ModifyPanelTask_TaskNotBelongToPanel_ThrowsException()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User> { teamUser } };

        Panel panel1 = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        Panel panel2 = new Panel { PanelName = "panel2", ListPanelTask = new List<PanelTask>() };

        PanelTask task = new PanelTask { TaskTitle = "Task in Panel2", TaskDescription = "Description 1" };
        panel2.ListPanelTask.Add(task);
        team.ListPanel.Add(panel2);

        _teamRepository.Add(team);
        _panelRepository.Add(panel1);
        _panelRepository.Add(panel2);


        Assert.ThrowsException<PanelTaskLogicException>(() =>
            _panelTaskLogic.ModifyPanelTask(teamUser, task, panel1, "Should Fail", "Should Fail Description")
        );
    }

    [TestMethod]
    public void DeletePanelTask_UserWithPermissions_ShouldDeleteTask()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User> { user }, ListPanel = new List<Panel>() };
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);


        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, user, permanent: false);

        Assert.AreEqual(string.Empty, result, "The task should be deleted successfully.");
        Assert.IsFalse(panel.ListPanelTask.Contains(taskToDelete), "The task should no longer exist in the panel.");
    }
    
    
    [TestMethod]
    public void DeletePanelTask_AdminUser_ShouldDeleteTask()
    {
        var adminUser = new User { Name = "User", Rol = "administrator", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User> { adminUser }, ListPanel = new List<Panel>() };
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        
        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, adminUser, permanent: false);

        Assert.AreEqual(string.Empty, result, "Admin user should be able to delete the task.");
        Assert.IsFalse(panel.ListPanelTask.Contains(taskToDelete), "The task should be deleted.");
    }

 /*   [TestMethod]
    public void DeletePanelTask_UserWithoutPermissions_ShouldReturnErrorMessage()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        User userNotInTeam = UserRepositoryMemory.userPreLoad[1];
        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User>{userNotInTeam}, ListPanel = new List<Panel>() }; // User not in team
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, user, permanent: false);

        Assert.AreEqual("The user no have permission to delete this panelTask", result, "Non-team member should not be able to delete the task.");
        Assert.IsTrue(panel.ListPanelTask.Contains(taskToDelete), "The task should not have been deleted.");
    }*/

    
    [TestMethod]
    public void DeletePanelTask_BinFull_ShouldReturnErrorMessage()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User> { user }, ListPanel = new List<Panel>() };
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        
        for (int i = 0; i < 10; i++)
        {
            var panelTask = new Panel { CreatorUser = user, PanelName = $"Panel {i + 1}" };
            _binLogic.AddTaskToBin(taskToDelete, user);

        }

        
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, user, permanent: false);

        Assert.AreEqual("You cannot delete this panelTask, the capacity is full", result, "Should return error message if bin is full.");
        Assert.IsTrue(panel.ListPanelTask.Contains(taskToDelete), "The task should not have been deleted.");
    }
    
    [TestMethod]
    public void DeletePanelTaskFromPanel_PermanentDelete_ShouldDeleteEvenIfBinFull()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };

        for (int i = 0; i < 10; i++)
        {
            user.BinUser.AddTask(new PanelTask { TaskTitle = $"Task {i}" });
        }

        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User> { user }, ListPanel = new List<Panel>() };
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, user, permanent: true);

        Assert.IsFalse(panel.ListPanelTask.Contains(taskToDelete), "The task should not have been deleted.");
        Assert.AreEqual(string.Empty, result, "No debería haber un mensaje de error.");
    }
    
    [TestMethod]
    public void DeletePanelTask_PermanentDelete_ShouldNotAddToBin()
    {
        // Arrange
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User> { user }, ListPanel = new List<Panel>() };
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        // Act
        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, user, permanent: true);

        // Assert
        Assert.AreEqual(string.Empty, result, "The task should be permanently deleted.");
        Assert.IsFalse(panel.ListPanelTask.Contains(taskToDelete), "The task should no longer exist in the panel.");
        Assert.AreEqual(0, user.BinUser.Tasks.Count, "The task should not be added to the bin when deleted permanently.");
    }

    [TestMethod]
    public void DeletePanelTask_AdminUser_PermanentDelete_ShouldDeleteTask()
    {
        // Arrange
        var adminUser = new User { Name = "User", Rol = "administrator", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test Team", MaxUsers = 10, ListUser = new List<User> { adminUser }, ListPanel = new List<Panel>() };
        var panel = new Panel { PanelName = "PanelTest",PanelTeam = team, ListPanelTask = new List<PanelTask>() };
        var taskToDelete = new PanelTask { TaskTitle = "Task", Panel = panel };
        panel.ListPanelTask.Add(taskToDelete);
        team.ListPanel.Add(panel);
        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        
        string result = _panelTaskLogic.DeletePanelTask(taskToDelete, adminUser, permanent: true);

        // Assert
        Assert.AreEqual(string.Empty, result, "Admin user should be able to delete the task permanently.");
        Assert.IsFalse(panel.ListPanelTask.Contains(taskToDelete), "The task should no longer exist in the panel.");
        Assert.AreEqual(0, adminUser.BinUser.Tasks.Count, "The task should not be added to the bin when deleted permanently by an admin.");
    }


}

