using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class CommentBusinessLogicTest
{
    private PanelTasksRepositoryMemory _tasksRepository;
    private PanelRepositoryMemory _panelRepository;
    private TeamsRepositoryMemory _teamRepository;
    private CommentRepositoryMemory _commentRepository;
    private PanelBusinessLogic _panelLogic;
    private TeamsBusinessLogic _teamLogic;
    private PanelTasksBusinessLogic _tasksLogic;
    private CommentBusinessLogic _commentLogic;


    [TestInitialize]
    public void Setup()
    {
        _tasksRepository = new PanelTasksRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        _commentRepository = new CommentRepositoryMemory();
        var userRepository = new UserRepositoryMemory();
        var userBuisnessLogic = new UsersBusinessLogic(userRepository);
        
        _teamLogic = new TeamsBusinessLogic(_teamRepository, userBuisnessLogic);
        _panelLogic = new PanelBusinessLogic(_panelRepository,userBuisnessLogic,_teamRepository);
        _tasksLogic = new PanelTasksBusinessLogic(_tasksRepository,_panelLogic,_panelRepository,_teamRepository);
        _commentLogic =
            new CommentBusinessLogic(_commentRepository, _tasksRepository, _teamRepository, _panelRepository);
    }
    
    
    [TestMethod]
    public void CreateCommentToPanelTaskUserBelongingCreateCommentCorrectly()
    {
        User user = new User { Name = "Tomas", Rol = "user" };
        Team team = new Team {MaxUsers = 10,ListUser = new List<User> { user } };
        Panel panel = PanelRepositoryMemory.panelPreLoad[0];
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", ListComments = new List<Comment>() };
        Comment newComment = new Comment { CommentTitle = "Comment 1", CommentBody = "Text from comment" };


        _commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team);

        
        Assert.IsTrue(taskPanel.ListComments.Contains(newComment));
        Assert.IsTrue(panel.ListPanelTask.Contains(taskPanel));

        Assert.IsTrue(_commentRepository.GetList().Contains(newComment));
        Assert.IsTrue(_panelRepository.GetList().Contains(panel));
    }
    
    [TestMethod]
    public void CreateCommentToPanelTaskUserIsAdminCreatesCommentCorrectly()
    {
        
        User user = new User { Name = "Admin", Rol = "Administrator" };
        User userPreload = UserRepositoryMemory.userPreLoad[1];
        Team team = new Team { MaxUsers = 10, ListUser = new List<User>{userPreload} };  
        Panel panel = PanelRepositoryMemory.panelPreLoad[0];
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", ListComments = new List<Comment>() };
        Comment newComment = new Comment { CommentTitle = "Comment Admin", CommentBody = "Comment from admin" };

        _panelRepository.Add(panel);  

        _commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team);

        Assert.IsTrue(taskPanel.ListComments.Contains(newComment));
        Assert.IsTrue(panel.ListPanelTask.Contains(taskPanel));

        Assert.IsTrue(_commentRepository.GetList().Contains(newComment));
        Assert.IsTrue(_panelRepository.GetList().Contains(panel));
    }


    [TestMethod]
    public void CreateCommentToPanelTaskUserNotBelongingThrowsException()
    {
        User user = new User { Name = "Tomas", Rol = "User" };
        Team team = new Team {MaxUsers = 10,ListUser = new List<User> { new User { Name = "Gonzalo" } } };  
        Panel panel = new Panel { PanelName = "Panel 1", ListPanelTask = new List<PanelTask>() };
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", ListComments = new List<Comment>() };
        Comment newComment = new Comment { CommentTitle = "Comment 1", CommentBody = "Text Comment" };


        
        Assert.ThrowsException<CommentLogicException>(() => _commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team));
            
    }
    
    [TestMethod]
    public void CreateCommentToPanelTaskCommentAlreadyExistsThrowsException()
    {
        User user = new User { Name = "Inaki", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Panel panel = new Panel { PanelName = "Panel 1", ListPanelTask = new List<PanelTask>() };
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", 
            ListComments = new List<Comment> { new Comment { CommentTitle = "Comment 1", CommentBody = "Text" }}};
        
        Comment newComment = new Comment { CommentTitle = "comment 1", CommentBody = "New comment" }; 

    
        Assert.ThrowsException<CommentLogicException>(() => _commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team));
            

        
    }


}