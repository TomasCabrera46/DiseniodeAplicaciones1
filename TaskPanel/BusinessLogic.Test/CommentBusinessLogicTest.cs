/*
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;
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
    private BinRepositoryMemory _binRepository;
    
    private PanelBusinessLogic _panelLogic;
    private PanelTasksBusinessLogic _tasksLogic;
    private CommentBusinessLogic _commentLogic;
    private UsersBusinessLogic _userLogic;
    private BinBusinessLogic _binLogic;
    private TeamsBusinessLogic _teamsLogic;

    private SqlContext _context;
    private User _admin;
    private User _user;
    private User _userNotInTeam;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        
        _tasksRepository = new PanelTasksRepositoryMemory(_context);
        _panelRepository = new PanelRepositoryMemory(_context);
        _teamRepository = new TeamsRepositoryMemory(_context);
        _commentRepository = new CommentRepositoryMemory(_context);
        _userRepository = new UserRepositoryMemory(_context);
        _binRepository = new BinRepositoryMemory(_context);
        
        _userLogic = new UsersBusinessLogic(_userRepository, _binRepository);
        _teamsLogic = new TeamsBusinessLogic(_teamRepository, _userLogic, _panelRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _userLogic, _teamRepository, _teamsLogic, _userRepository);
        _binLogic = new BinBusinessLogic(_tasksRepository, _binRepository, new SessionBusinessLogic(_userRepository, new SessionRepository()));
        _tasksLogic = new PanelTasksBusinessLogic(_tasksRepository, _panelLogic, _panelRepository,
            _teamRepository , _binLogic, _userRepository);
        _commentLogic = new CommentBusinessLogic(_commentRepository,_userRepository, _teamRepository, _userLogic, _tasksLogic);
        
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        
        _admin = new User
        {
            Name = "Juan",
            LastName = "Smith",
            EmailAddress = "juan.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator"
        };
        
        _user = new User
        {
            Name = "Rafael",
            LastName = "Gonazalez",
            EmailAddress = "rafael@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        
        _userNotInTeam = new User
        {
            Name = "Diego",
            LastName = "Gonazalez",
            EmailAddress = "diego@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        
        _userRepository.Add(_admin);
        _userRepository.Add(_user);
        _userRepository.Add(_userNotInTeam);
        
    }

    [TestMethod]
    public void GetCommentsFromTasksValidTaskReturnsComments()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Comment comment1 = new Comment("Comment 1", "Body 1", task, _admin);
        Comment comment2 = new Comment("Comment 2", "Body 2", task, _admin);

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
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };

        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        List<CommentDto> result = _commentLogic.GetCommentsFromTasks("Panel A", "Team A", "Task 3");

        Assert.AreEqual(0, result.Count);
    }


    [TestMethod]
    public void CreateCommentToPanelTaskValidCommentAddsCommentToRepository()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        _commentLogic.CreateCommentToPanelTask(commentDto, _user, "Panel A", "Team A", "Task 3");

        Comment comment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNotNull(comment);
        Assert.AreEqual("Comment 1", comment.CommentTitle);
        Assert.AreEqual("This is a comment", comment.CommentBody);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void CreateCommentToPanelTaskDuplicateCommentTitleThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(new Comment("Comment 1", "Existing comment", task, _admin));

        _commentLogic.CreateCommentToPanelTask(commentDto, _user, "Panel A", "Team A", "Task 3");
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void CreateCommentToPanelTaskUserNotInTeamThrowsException()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        _teamRepository.Add(team);
        Panel panel = new Panel { PanelName = "Panel A", Team = team };
        _panelRepository.Add(panel);
        PanelTask task = new PanelTask { TaskTitle = "Task 3", Panel = panel };
        _tasksRepository.Add(task);
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };
        
        _commentLogic.CreateCommentToPanelTask(commentDto, _userNotInTeam, "Panel A", "Team A", "Task 3");
    }


    [TestMethod]
    public void CreateCommentToPanelTaskAdminUserAddsCommentToRepository()
    {
        Team team = new Team{TeamName = "Team A", TeamDescription = "team a", MaxUsers = 10 };
        _teamRepository.Add(team);
        Panel panel = new Panel { PanelName = "Panel A", Team = team, PanelDescription = "panel a" , CreatorUser = _admin, Tasks = new List<PanelTask>()};
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        CommentDto commentDto = new CommentDto { Title = "Admin Comment", Body = "This is an admin comment" };
        
        PanelDto panelDto = _panelLogic.ConvertToDto(panel);
        _panelLogic.CreatePanelToTeam(panelDto, _admin);
        _tasksRepository.Add(task);
        
        _commentLogic.CreateCommentToPanelTask(commentDto, _admin, "Panel A", "Team A", "Task 3");

        Comment comment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNotNull(comment);
        Assert.AreEqual("Admin Comment", comment.CommentTitle);
        Assert.AreEqual("This is an admin comment", comment.CommentBody);
    }


    [TestMethod]
    public void DeleteCommentFromPanelTaskValidCommentDeletesComment()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Comment comment = new Comment("Comment 1", "Body", task, _admin);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.DeleteCommentFromPanelTask(_user, "Panel A", "Team A", "Task 3", "Comment 1");

        Comment deletedComment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNull(deletedComment);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void DeleteCommentFromPanelTaskUserWithoutPermissionThrowsException()
    {

        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Comment comment = new Comment("Comment 1", "Body", task, _admin);

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.DeleteCommentFromPanelTask(_userNotInTeam, "Panel A", "Team A", "Task 3", "Comment 1");
    }

    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void DeleteCommentFromPanelTaskCommentNotFoundThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);


        _commentLogic.DeleteCommentFromPanelTask(_user, "Panel A", "Team A", "Task 3", "Nonexistent Comment");
    }


    [TestMethod]
    public void ResolvedCommentValidCommentResolvesComment()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Comment comment = new Comment("Comment 1", "Body", task, _admin) { CommentResolved = false };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);


        _commentLogic.ResolvedComment(_user, "Panel A", "Team A", "Task 3", "Comment 1");


        Assert.IsTrue(comment.CommentResolved);
        Assert.AreEqual(_user, comment.CommentResolvedBy);
        Assert.IsNotNull(comment.CommentResolvedDate);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void ResolvedCommentUserWithoutPermissionThrowsException()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Comment comment = new Comment("Comment 1", "Body", task, _admin) { CommentResolved = false };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.ResolvedComment(_userNotInTeam, "Panel A", "Team A", "Task 3", "Comment 1");
    }


    [TestMethod]
    public void ConvertListToDtoValidCommentsReturnsCorrectDtos()
    {
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } } };
        Comment comment1 = new Comment("Comment 1", "Body 1", task, _admin);
        Comment comment2 = new Comment("Comment 2", "Body 2", task, _admin);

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
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } } };
        Comment comment = new Comment("Comment 1", "Body 1", task, _admin)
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
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "Body 1", CreatorComment = _user};

        Comment result = _commentLogic.ConvertToDomain(commentDto, task);

        Assert.AreEqual("Comment 1", result.CommentTitle);
        Assert.AreEqual("Body 1", result.CommentBody);
        Assert.AreEqual(task, result.Task);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void ConvertToDomainNullDtoThrowsException()
    {
        _commentLogic.ConvertToDomain(null, new PanelTask());
    }

}
*/

