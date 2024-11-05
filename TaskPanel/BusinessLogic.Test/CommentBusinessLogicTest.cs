/*using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic.Test;

[TestClass]
public class CommentBusinessLogicTest
{
    private PanelTasksRepositoryMemory _tasksRepository;
    private PanelRepositoryMemory _panelRepository;
    private TeamsRepositoryMemory _teamRepository;
    private CommentRepositoryMemory _commentRepository;
    private UserRepositoryMemory _userRepository;
    private PanelBusinessLogic _panelLogic;
    private PanelTasksBusinessLogic _tasksLogic;
    private CommentBusinessLogic _commentLogic;
    private UsersBusinessLogic _userLogic;
    private BinBusinessLogic _binLogic;
    private TeamsBusinessLogic _teamsLogic;

    [TestInitialize]
    public void Setup()
    {
        _tasksRepository = new PanelTasksRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        _commentRepository = new CommentRepositoryMemory();
        _userRepository = new UserRepositoryMemory();
        _userLogic = new UsersBusinessLogic(_userRepository);
        _teamsLogic = new TeamsBusinessLogic(_teamRepository, _userLogic, _panelRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _userLogic, _teamRepository, _teamsLogic);
        _binLogic = new BinBusinessLogic();
        _tasksLogic = new PanelTasksBusinessLogic(_tasksRepository, _panelLogic, _panelRepository,
            _teamRepository , _binLogic);
        _commentLogic =
            new CommentBusinessLogic(_commentRepository, _tasksRepository, _teamRepository, _panelRepository,
                _userLogic, _tasksLogic
            );
    }

    [TestMethod]
    public void GetCommentsFromTasksValidTaskReturnsComments()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Comment comment1 = new Comment("Comment 1", "Body 1", task);
        Comment comment2 = new Comment("Comment 2", "Body 2", task);

        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment1);
        _commentRepository.Add(comment2);

        List<CommentDto> result = _commentLogic.GetCommentsFromTasks("Panel A", "Team A", "Task 3");

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Comment 1", result[0].Title);
        Assert.AreEqual("Comment 2", result[1].Title);
    }
    
    
    [TestMethod]
    public void GetCommentsFromTasksTaskNotFoundReturnsEmptyList()
    {
        
        List<CommentDto> result = _commentLogic.GetCommentsFromTasks("Nonexistent Panel", "Nonexistent Team", "Nonexistent Task");

        Assert.AreEqual(0, result.Count);
    }
    
    
    [TestMethod]
    public void GetCommentsFromTasksTaskWithoutCommentsReturnsEmptyList()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };

        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        List<CommentDto> result = _commentLogic.GetCommentsFromTasks("Panel A", "Team A", "Task 3");

        Assert.AreEqual(0, result.Count);
    }

    
    [TestMethod]
    public void CreateCommentToPanelTaskValidCommentAddsCommentToRepository()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        _commentLogic.CreateCommentToPanelTask(commentDto, user, "Panel A", "Team A", "Task 3");

        Comment comment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNotNull(comment);
        Assert.AreEqual("Comment 1", comment.CommentTitle);
        Assert.AreEqual("This is a comment", comment.CommentBody);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void CreateCommentToPanelTaskDuplicateCommentTitleThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(new Comment("Comment 1", "Existing comment", task));

        _commentLogic.CreateCommentToPanelTask(commentDto, user, "Panel A", "Team A", "Task 3");
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void CreateCommentToPanelTaskUserNotInTeamThrowsException()
    {
        
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com", Rol = "user" };
        User userNotInTeam = new User { EmailAddress = "userNotInTeam@example.com", Rol = "user" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        _commentLogic.CreateCommentToPanelTask(commentDto, userNotInTeam, "Panel A", "Team A", "Task 3");
    }
    
    
    [TestMethod]
    public void CreateCommentToPanelTaskAdminUserAddsCommentToRepository()
    {
        User adminUser = new User { Name = "Test", LastName = "test", Password = "aaaaaSSSSS11111----", DateOfBirth = new DateTime(2000,03,03),EmailAddress = "admin@example.com", Rol = "administrator" };
        Team team = new Team{TeamName = "Team A", TeamDescription = "team a", MaxUsers = 10, ListUser = {adminUser} };
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = team, PanelDescription = "panel a" , CreatorUser = adminUser, ListPanelTask = new List<PanelTask>()};
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        CommentDto commentDto = new CommentDto { Title = "Admin Comment", Body = "This is an admin comment" };
       
        _teamRepository.Add(team);
            
        
        
        PanelDto panelDto = _panelLogic.ConvertToDto(panel);
        _panelLogic.CreatePanelToTeam(panelDto, adminUser);
        _tasksRepository.Add(task);

        
        _commentLogic.CreateCommentToPanelTask(commentDto, adminUser, "Panel A", "Team A", "Task 3");

        Comment comment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNotNull(comment);
        Assert.AreEqual("Admin Comment", comment.CommentTitle);
        Assert.AreEqual("This is an admin comment", comment.CommentBody);
    }

    
    [TestMethod]
    public void DeleteCommentFromPanelTaskValidCommentDeletesComment()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com", Rol = "administrator" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } };
        Comment comment = new Comment("Comment 1", "Body", task);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.DeleteCommentFromPanelTask(user, "Panel A", "Team A", "Task 3", "Comment 1");

        Comment deletedComment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNull(deletedComment);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void DeleteCommentFromPanelTaskUserWithoutPermissionThrowsException()
    {
        
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com", Rol = "user" };
        User userNotInTeam = new User { EmailAddress = "userNotInTeam@example.com", Rol = "user" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } }; 
        Comment comment = new Comment("Comment 1", "Body", task);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.DeleteCommentFromPanelTask(userNotInTeam, "Panel A", "Team A", "Task 3", "Comment 1");
    }
    
    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void DeleteCommentFromPanelTaskCommentNotFoundThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com", Rol = "administrator" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        
        _commentLogic.DeleteCommentFromPanelTask(user, "Panel A", "Team A", "Task 3", "Nonexistent Comment");
    }

    
    [TestMethod]
    public void ResolvedCommentValidCommentResolvesComment()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com", Rol = "administrator" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } };
        Comment comment = new Comment("Comment 1", "Body", task) { CommentResolved = false };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        
        _commentLogic.ResolvedComment(user, "Panel A", "Team A", "Task 3", "Comment 1");

        
        Assert.IsTrue(comment.CommentResolved);
        Assert.AreEqual(user, comment.CommentResolvedBy);
        Assert.IsNotNull(comment.CommentResolvedDate);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void ResolvedCommentUserWithoutPermissionThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        User user = new User { EmailAddress = "user@example.com", Rol = "user"};
        User userNotInTeam = new User { EmailAddress = "userNotInTeam@example.com", Rol = "user" };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, ListUser = new List<User> { user } }; 
        Comment comment = new Comment("Comment 1", "Body", task) { CommentResolved = false };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.ResolvedComment(userNotInTeam, "Panel A", "Team A", "Task 3", "Comment 1");
    }
    
    
    [TestMethod]
    public void ConvertListToDtoValidCommentsReturnsCorrectDtos()
    {
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } } };
        Comment comment1 = new Comment("Comment 1", "Body 1", task);
        Comment comment2 = new Comment("Comment 2", "Body 2", task);

        List<Comment> comments = new List<Comment> { comment1, comment2 };

        List<CommentDto> result = _commentLogic.ConvertListToDto(comments);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Comment 1", result[0].Title);
        Assert.AreEqual("Body 1", result[0].Body);
        Assert.AreEqual("Comment 2", result[1].Title);
        Assert.AreEqual("Body 2", result[1].Body);
    }

    
    [TestMethod]
    public void ConvertListToDtoEmptyListReturnsEmptyDtoList()
    {
        List<Comment> comments = new List<Comment>();

        List<CommentDto> result = _commentLogic.ConvertListToDto(comments);

        
        Assert.AreEqual(0, result.Count); 
    }
    
    
    [TestMethod]
    public void ConvertToDtoValidCommentReturnsCorrectDto()
    {
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = new Panel { PanelName = "Panel A", PanelTeam = new Team { TeamName = "Team A" } } };
        Comment comment = new Comment("Comment 1", "Body 1", task) 
        {
            CommentResolved = true,
            CommentResolvedBy = new User { EmailAddress = "resolver@example.com" },
            CommentResolvedDate = DateTime.Now
        };

        CommentDto result = _commentLogic.ConvertToDto(comment);

        Assert.AreEqual("Comment 1", result.Title);
        Assert.AreEqual("Body 1", result.Body);
        Assert.AreEqual("Panel A", result.PanelName);
        Assert.AreEqual("Team A", result.PanelTeam);
        Assert.AreEqual("resolver@example.com", result.UserResolvedEmail);
        Assert.IsTrue(result.Resolved);
        Assert.IsNotNull(result.ResolvedDate); 
    }
    

    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void ConvertToDtoNullCommentThrowsException()
    {
        _commentLogic.ConvertToDto(null);
    }
    
    
    [TestMethod]
    public void ConvertToDomainValidDtoReturnsCorrectComment()
    {
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = new Panel { PanelName = "Panel A" } };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "Body 1" };

        Comment result = _commentLogic.ConvertToDomain(commentDto, task);

        Assert.AreEqual("Comment 1", result.CommentTitle);
        Assert.AreEqual("Body 1", result.CommentBody);
        Assert.AreEqual(task, result.PanelTask);
    }

    
    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void ConvertToDomainNullDtoThrowsException()
    {
        _commentLogic.ConvertToDomain(null, new PanelTask());
    }

}*/