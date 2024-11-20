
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
    private SessionRepository _sessionRepository;
    
    private PanelTasksBusinessLogic _tasksLogic;
    private CommentBusinessLogic _commentLogic;
    private UsersBusinessLogic _userLogic;
    private BinBusinessLogic _binLogic;
    private TeamsBusinessLogic _teamsLogic;
    private PanelBusinessLogic _panelLogic;
    private SessionBusinessLogic _sessionBusinessLogic;

    private SqlContext _context;
    private User _admin;
    private User _user;
    private User _userNotInTeam;
    private UserDto _adminDto;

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
        _sessionRepository = new SessionRepository();
        
        _userLogic = new UsersBusinessLogic(_userRepository, _binRepository);
        _teamsLogic = new TeamsBusinessLogic(_teamRepository, _userLogic, _panelRepository);
        _sessionBusinessLogic = new SessionBusinessLogic(_userRepository, _sessionRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _userLogic, _teamRepository ,_teamsLogic, _userRepository);
        _binLogic = new BinBusinessLogic(_tasksRepository, _binRepository, _sessionBusinessLogic);
        _tasksLogic = new PanelTasksBusinessLogic(_tasksRepository, _panelRepository, _binLogic, _sessionBusinessLogic);
        _commentLogic = new CommentBusinessLogic(_commentRepository,_userRepository, _teamRepository, _tasksLogic, _sessionBusinessLogic);
        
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
        
        _adminDto = new UserDto()
        {
            Name = "Javier",
            LastName = "Gonazalez",
            Email = "javier@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator"
        };
        
        _userRepository.Add(_admin);
        _userRepository.Add(_user);
        _userRepository.Add(_userNotInTeam);
        _userLogic.AddUser(_admin, _adminDto);
        _sessionBusinessLogic.Login(_adminDto);
        
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void GetCommentsFromTasksValidTaskReturnsComments()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { Id = 1, TaskTitle = "Task 3", Panel = panel };
        Comment comment1 = new Comment("Comment 1", "Body 1", task, _admin);
        Comment comment2 = new Comment("Comment 2", "Body 2", task, _admin);

        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment1);
        _commentRepository.Add(comment2);

        List<CommentDto> result = _commentLogic.GetCommentsFromTasks(1);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Comment 1", result[0].Title);
        Assert.AreEqual("Comment 2", result[1].Title);
    }


    [TestMethod]
    public void GetCommentsFromTasksTaskNotFoundReturnsEmptyList()
    {

        List<CommentDto> result = _commentLogic.GetCommentsFromTasks(1);

        Assert.AreEqual(0, result.Count);
    }


    [TestMethod]
    public void GetCommentsFromTasksTaskWithoutCommentsReturnsEmptyList()
    {
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { Id = 1, TaskTitle = "Task 3", Panel = panel };

        _panelRepository.Add(panel);
        _tasksRepository.Add(task);

        List<CommentDto> result = _commentLogic.GetCommentsFromTasks(1);

        Assert.AreEqual(0, result.Count);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void CreateCommentToPanelTaskDuplicateCommentTitleThrowsException()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { Id = 1, TaskTitle = "Task 3", Panel = panel };
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(new Comment("Comment 1", "Existing comment", task, _admin));

        _commentLogic.CreateCommentToPanelTask(commentDto, task.Id);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void CreateCommentToPanelTaskUserNotInTeamThrowsException()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { } };
        _teamRepository.Add(team);
        Panel panel = new Panel { PanelName = "Panel A", Team = team };
        _panelRepository.Add(panel);
        PanelTask task = new PanelTask { Id = 1, TaskTitle = "Task 3", Panel = panel };
        _tasksRepository.Add(task);
        CommentDto commentDto = new CommentDto { Title = "Comment 1", Body = "This is a comment" };
        _sessionRepository.LoggedUser = _userNotInTeam;

        
        _commentLogic.CreateCommentToPanelTask(commentDto, task.Id);
    }
    
    [TestMethod]
    public void CreateCommentToPanelTaskAdminUserAddsCommentToRepository()
    {

        Team team = new Team
        {
            TeamName = "Team A",
            TeamDescription = "team a",
            MaxUsers = 10
        };
        _teamRepository.Add(team);

        Panel panel = new Panel
        {
            PanelName = "Panel A",
            Team = team,
            PanelDescription = "panel a",
            CreatorUser = _admin,
            Tasks = new List<PanelTask>()
        };
        _panelRepository.Add(panel);

        PanelTask task = new PanelTask
        {
            TaskTitle = "Task 3",
            Panel = panel
        };
        _tasksRepository.Add(task);

        CommentDto commentDto = new CommentDto
        {
            Title = "Admin Comment",
            Body = "This is an admin comment"
        };

        _sessionBusinessLogic.Login(_adminDto);

        _commentLogic.CreateCommentToPanelTask(commentDto, task.Id);

        Comment comment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNotNull(comment, "The comment was not added to the repository.");
        Assert.AreEqual("Admin Comment", comment.CommentTitle, "The comment title does not match.");
        Assert.AreEqual("This is an admin comment", comment.CommentBody, "The comment body does not match.");
    }


    [TestMethod]
    public void DeleteCommentFromPanelTaskValidCommentDeletesComment()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task = new PanelTask { Id = 1, TaskTitle = "Task 3", Panel = panel };
        Comment comment = new Comment{Id = 1, CommentTitle = "Comment 1", CommentBody = "Body", Task = task, CreatorUser = _admin};

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);

        _commentLogic.DeleteCommentFromPanelTask(comment.Id);

        Comment deletedComment = _commentRepository.GetList().FirstOrDefault();
        Assert.IsNull(deletedComment);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void DeleteCommentFromPanelTaskUserWithoutPermissionThrowsException()
    {

        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Comment comment = new Comment{Id = 1, CommentTitle = "Comment 1", CommentBody = "Body", Task = task, CreatorUser = _user};

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);
        _sessionRepository.LoggedUser = _userNotInTeam;

        _commentLogic.DeleteCommentFromPanelTask(comment.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void DeleteCommentFromPanelTaskCommentNotFoundThrowsException()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        int commentId = 1;


        _commentLogic.DeleteCommentFromPanelTask(commentId);
    }

//
    [TestMethod]
    public void ResolvedCommentValidCommentResolvesComment()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Comment comment = new Comment{Id = 1, CommentTitle = "Comment 1", CommentBody = "Body", Task = task, CreatorUser = _user};

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);
        _sessionRepository.LoggedUser = _admin;

        _commentLogic.ResolvedComment(comment.Id);


        Assert.IsTrue(comment.CommentResolved);
        Assert.AreEqual(_admin, comment.CommentResolvedBy);
        Assert.IsNotNull(comment.CommentResolvedDate);
    }


    [TestMethod]
    [ExpectedException(typeof(CommentLogicException))]
    public void ResolvedCommentUserWithoutPermissionThrowsException()
    {
        Team team = new Team { TeamName = "Team A", MaxUsers = 10, Users = new List<User> { _user } };
        Panel panel = new Panel { PanelName = "Panel A", Team = new Team { TeamName = "Team A" } };
        PanelTask task= new PanelTask { TaskTitle = "Task 3", Panel = panel };
        Comment comment = new Comment{Id = 1, CommentTitle = "Comment 1", CommentBody = "Body", Task = task, CreatorUser = _admin};

        _teamRepository.Add(team);
        _panelRepository.Add(panel);
        _tasksRepository.Add(task);
        _commentRepository.Add(comment);
        _sessionRepository.LoggedUser = _userNotInTeam;
        

        _commentLogic.ResolvedComment(comment.Id);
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


