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


    [TestInitialize]
    public void Setup()
    {
        _taskRepository = new PanelTasksRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        var _userRepository = new UserRepositoryMemory();

        var panelBusinessLogic = new PanelBusinessLogic(_panelRepository, new UsersBusinessLogic(_userRepository), _teamRepository);
        _panelTaskLogic = new PanelTasksBusinessLogic(_taskRepository, panelBusinessLogic, _panelRepository, _teamRepository);
    }
    
    [TestMethod]
    public void ModifyPanelTask_UserInTeam_CanModifyTask()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10,ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask task = new PanelTask { TaskTitle = "task1", TaskDescription = "Description 1" };
        
        panel.ListPanelTask.Add(task);
        team.ListPanel.Add(panel);
        
        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        
        _panelTaskLogic.ModifyPanelTask(teamUser, task, panel,"New Title", "New Description");

        Assert.AreEqual("New Title", task.TaskTitle);
        Assert.AreEqual("New Description", task.TaskDescription);
    }

    [TestMethod]
    public void ModifyPanelTask_AdminUser_CanModifyTask()
    {
        
        User adminUser = new User { Name = "adminUser", EmailAddress = "admin@example.com", Rol = "administrator"};
        Team team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User>(){ adminUser } };  
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask task = new PanelTask {  TaskTitle = "Task 1", TaskDescription = "Description 1" };
        
        panel.ListPanelTask.Add(task);
        team.ListPanel.Add(panel);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        _panelTaskLogic.ModifyPanelTask(adminUser, task, panel,"Admin Title", "Admin Description");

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
        
        Assert.ThrowsException<PanelTaskLogicException>(() => {  _panelTaskLogic.ModifyPanelTask(externalUser, task, panel,"Should Fail Title", "Should Fail Description"); });

    }
    [TestMethod]
    public void ModifyPanelTask_TaskNotInPanel_ThrowsException()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1",MaxUsers = 10, ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        PanelTask unrelatedTask = new PanelTask {  TaskTitle = "Unrelated Task", TaskDescription = "Unrelated Description" };
        
        _teamRepository.Add(team);
        _panelRepository.Add(panel);

        Assert.ThrowsException<PanelTaskLogicException>(() => { _panelTaskLogic.ModifyPanelTask(teamUser, unrelatedTask, panel,"Should Fail Title", "Should Fail Description"); });
    }
    [TestMethod]
    public void ModifyPanelTask_DuplicateTaskTitle_ThrowsException()
    {
        User teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        Team team = new Team { TeamName = "team1", MaxUsers = 10,ListUser = new List<User> { teamUser } };
        Panel panel = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };

        PanelTask existingTask = new PanelTask { TaskTitle = "Existing Task", TaskDescription = "Description 1" };
        PanelTask newTask = new PanelTask {  TaskTitle = "Unique Task", TaskDescription = "Description 2" };

        panel.ListPanelTask.Add(existingTask);
        panel.ListPanelTask.Add(newTask);
        team.ListPanel.Add(panel);
        
        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        
        
        Assert.ThrowsException<PanelTaskLogicException>(() => { _panelTaskLogic.ModifyPanelTask(teamUser, newTask, panel,"Existing Task", "Updated Description"); });
        
    }
    
    [TestMethod]
    public void ModifyPanelTask_TaskNotBelongToPanel_ThrowsException()
    {
        var teamUser = new User { Name = "teamUser", EmailAddress = "teamuser@example.com", Rol = "user" };
        var team = new Team { TeamName = "team1", MaxUsers = 10, ListUser = new List<User> { teamUser } };

        var panel1 = new Panel { PanelName = "panel1", ListPanelTask = new List<PanelTask>() };
        var panel2 = new Panel { PanelName = "panel2", ListPanelTask = new List<PanelTask>() };

        var task = new PanelTask { TaskTitle = "Task in Panel2", TaskDescription = "Description 1" };
        panel2.ListPanelTask.Add(task);
        team.ListPanel.Add(panel2);
    
        _teamRepository.Add(team);
        _panelRepository.Add(panel1);
        _panelRepository.Add(panel2);

        
        Assert.ThrowsException<PanelTaskLogicException>(() =>
            _panelTaskLogic.ModifyPanelTask(teamUser, task, panel1, "Should Fail", "Should Fail Description")
        );
    }



}