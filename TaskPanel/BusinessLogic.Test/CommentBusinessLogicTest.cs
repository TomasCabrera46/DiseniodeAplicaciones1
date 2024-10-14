/*using BusinessLogic.ExceptionBusinessLogic;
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
    private UserRepositoryMemory _userRepository;
    private UsersBusinessLogic _userLogic;
    private BinBusinessLogic _binLogic;
    private BinRepositoryMemory _binRepository;


    [TestInitialize]
    public void Setup()
    {
        _tasksRepository = new PanelTasksRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        _commentRepository = new CommentRepositoryMemory();
        _userRepository = new UserRepositoryMemory();
        _binRepository = new BinRepositoryMemory();
        _binLogic = new BinBusinessLogic(_binRepository, _tasksRepository, _tasksLogic);
        _userLogic = new UsersBusinessLogic(_userRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _userLogic);
        //_panelLogic = new PanelBusinessLogic(_panelRepository, _userLogic, _teamRepository);
        _tasksLogic = new PanelTasksBusinessLogic(_tasksRepository, _panelLogic, _panelRepository,
            _teamRepository , _binLogic);

        _commentLogic =
            new CommentBusinessLogic(_commentRepository, _tasksRepository, _teamRepository, _panelRepository,
                _userLogic, _tasksLogic
            );
    }


    [TestMethod]
    public void CreateCommentToPanelTaskUserBelongingCreateCommentCorrectly()
    {
        User user = new User { Name = "Tomas", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Panel panel = new Panel { PanelName = "Panel 1", ListPanelTask = new List<PanelTask>() };
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", ListComments = new List<Comment>() };
        Comment newComment = new Comment { CommentTitle = "Comment 1", CommentBody = "Text from comment" };


        //_commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team);


        Assert.IsTrue(taskPanel.ListComments.Contains(newComment));
        Assert.IsTrue(panel.ListPanelTask.Contains(taskPanel));

        Assert.IsTrue(_commentRepository.GetList().Contains(newComment));
        Assert.IsTrue(_panelRepository.GetList().Contains(panel));
    }

    [TestMethod]
    public void CreateCommentToPanelTaskUserIsAdminCreatesCommentCorrectly()
    {
        User user = new User { Name = "Admin", Rol = "Administrator" };
        User userPreload = new User { Name = "User", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { userPreload } };
        Panel panel = new Panel { PanelName = "Panel 1", ListPanelTask = new List<PanelTask>() };
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", ListComments = new List<Comment>() };
        Comment newComment = new Comment { CommentTitle = "Comment Admin", CommentBody = "Comment from admin" };

        _panelRepository.Add(panel);

        //_commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team);

        Assert.IsTrue(taskPanel.ListComments.Contains(newComment));
        Assert.IsTrue(panel.ListPanelTask.Contains(taskPanel));

        Assert.IsTrue(_commentRepository.GetList().Contains(newComment));
        Assert.IsTrue(_panelRepository.GetList().Contains(panel));
    }


    [TestMethod]
    public void CreateCommentToPanelTaskUserNotBelongingThrowsException()
    {
        User user = new User { Name = "Tomas", Rol = "User" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { new User { Name = "Gonzalo" } } };
        Panel panel = new Panel { PanelName = "Panel 1", ListPanelTask = new List<PanelTask>() };
        PanelTask taskPanel = new PanelTask { TaskTitle = "Task 1", ListComments = new List<Comment>() };
        Comment newComment = new Comment { CommentTitle = "Comment 1", CommentBody = "Text Comment" };

        /*Assert.ThrowsException<CommentLogicException>(() =>
            _commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team));
    #1#
    }

    [TestMethod]
    public void CreateCommentToPanelTaskCommentAlreadyExistsThrowsException()
    {
        User user = new User { Name = "Inaki", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Panel panel = new Panel { PanelName = "Panel 1", ListPanelTask = new List<PanelTask>() };
        PanelTask taskPanel = new PanelTask
        {
            TaskTitle = "Task 1",
            ListComments = new List<Comment> { new Comment { CommentTitle = "Comment 1", CommentBody = "Text" } }
        };

        Comment newComment = new Comment { CommentTitle = "comment 1", CommentBody = "New comment" };


        /*Assert.ThrowsException<CommentLogicException>(() =>
            _commentLogic.CreateCommentToPanelTask(newComment, panel, user, taskPanel, team));
    #1#
    }

    [TestMethod]
    public void DeleteCommentFromPanelTask_ValidUserAndComment_ShouldDeleteComment()
    {
        User user = new User { Name = "Juan", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Comment comment = new Comment { CommentTitle = "Comentario a borrar" };
        PanelTask task = new PanelTask { TaskTitle = "Tarea 1", ListComments = new List<Comment> { comment } };

        /*string result = _commentLogic.DeleteCommentFromPanelTask(comment, user, task, team);

        Assert.AreEqual(string.Empty, result);#1#
        Assert.IsFalse(task.ListComments.Contains(comment));
        Assert.IsFalse(_commentRepository.GetList().Contains(comment));
    }

    [TestMethod]
    public void DeleteCommentFromPanelTask_InvalidComment_ShouldReturnErrorMessage()
    {
        User user = new User { Name = "Juan", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Comment comment = new Comment { CommentTitle = "Comentario a borrar" };
        Comment unrelatedComment = new Comment { CommentTitle = "Comentario no relacionado" };
        PanelTask task = new PanelTask { TaskTitle = "Tarea 1", ListComments = new List<Comment> { comment } };

        /*string result = _commentLogic.DeleteCommentFromPanelTask(unrelatedComment, user, task, team);

        Assert.AreEqual("El comment no pertenece a la tarea.", result);#1#
        Assert.IsTrue(task.ListComments.Contains(comment), "El comentario original no debería haber sido eliminado.");
    }

    [TestMethod]
    public void DeleteCommentFromPanelTaskUserNotInTeamAndNotAdminThrowException()
    {
        User user = new User { Name = "Juan", Rol = "user" };
        User usernot = new User { Name = "Pedro", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { usernot } };
        Comment comment = new Comment { CommentTitle = "Comentario a borrar" };
        PanelTask task = new PanelTask { TaskTitle = "Tarea 1", ListComments = new List<Comment> { comment } };

        /*Assert.ThrowsException<UserLogicException>(() =>
        {
            string result = _commentLogic.DeleteCommentFromPanelTask(comment, user, task, team);
            ;
        });#1#
        Assert.IsTrue(task.ListComments.Contains(comment), "El comentario no debería haber sido eliminado.");
    }

    [TestMethod]
    public void DeleteCommentFromPanelTask_AdminUser_ShouldDeleteComment()
    {
        User adminUser = new User { Name = "Juan", Rol = "administrator" };
        Team team = new Team
        {
            MaxUsers = 10, ListUser = new List<User> { new User { Name = "Juan" } }
        }; // 'Admin' no está en el equipo pero es admin
        Comment comment = new Comment { CommentTitle = "Comentario a borrar" };
        PanelTask task = new PanelTask { TaskTitle = "Tarea 1", ListComments = new List<Comment> { comment } };

        /*string result = _commentLogic.DeleteCommentFromPanelTask(comment, adminUser, task, team);

        Assert.AreEqual(string.Empty, result, "No debería haber mensaje de error.");
        #1#
        Assert.IsFalse(task.ListComments.Contains(comment), "El comentario debería haber sido eliminado de la tarea.");
        Assert.IsFalse(_commentRepository.GetList().Contains(comment),
            "El comentario debería haber sido eliminado del repositorio.");
    }


    [TestMethod]
    public void DeleteCommentFromPanelTask_UserWithPermissions_ShouldDeleteComment()
    {
        User user = new User { Name = "Juan", Rol = "Administrator" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } }; // 'Juan' está en el equipo
        Comment comment = new Comment { CommentTitle = "Comentario a borrar" };
        PanelTask task = new PanelTask { TaskTitle = "Tarea 1", ListComments = new List<Comment> { comment } };

        /*string result = _commentLogic.DeleteCommentFromPanelTask(comment, user, task, team);

        Assert.AreEqual(string.Empty, result, "No debería haber mensaje de error.");
        #1#
        Assert.IsFalse(task.ListComments.Contains(comment), "El comentario debería haber sido eliminado de la tarea.");
        Assert.IsFalse(_commentRepository.GetList().Contains(comment),
            "El comentario debería haber sido eliminado del repositorio.");
    }

    [TestMethod]
    public void ResolvedComment_TeamMember_ShouldResolveComment()
    {
        User user = new User { Name = "Juan", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Panel panel = new Panel { PanelTeam = team };
        PanelTask task = new PanelTask { Panel = panel };
        Comment comment = new Comment { CommentTitle = "Test", CommentResolved = false };

        //string result = _commentLogic.ResolvedComment(user, comment, task);

        //Assert.AreEqual(string.Empty, result, "No debería haber un mensaje de error.");
        Assert.IsTrue(comment.CommentResolved, "El comentario debería estar marcado como resuelto.");
        Assert.AreEqual("Juan", comment.CommentResolvedBy,
            "El comentario debería haber sido resuelto por el usuario Juan.");
        Assert.IsNotNull(comment.CommentResolvedDate, "La fecha de resolución no debería ser nula.");
    }

    [TestMethod]
    public void ResolvedComment_Admin_ShouldResolveComment()
    {
        User adminUser = new User { Name = "Juan", Rol = "Administrator" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { adminUser } };
        Panel panel = new Panel { PanelTeam = team };
        PanelTask task = new PanelTask { Panel = panel };
        Comment comment = new Comment { CommentTitle = "Test", CommentResolved = false };

        //string result = _commentLogic.ResolvedComment(adminUser, comment, task);

        //Assert.AreEqual(string.Empty, result, "No debería haber un mensaje de error.");
        Assert.IsTrue(comment.CommentResolved, "El comentario debería estar marcado como resuelto.");
        Assert.AreEqual("Juan", comment.CommentResolvedBy,
            "El comentario debería haber sido resuelto por el administrador.");
        Assert.IsNotNull(comment.CommentResolvedDate, "La fecha de resolución no debería ser nula.");
    }


    [TestMethod]
    public void ResolvedComment_NonTeamMember_ShouldReturnErrorMessage()
    {
        User user = new User { Name = "Juan", Rol = "user" };
        User userNotInTeam = new User { Name = "Gonzalo", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Panel panel = new Panel { PanelTeam = team };
        PanelTask task = new PanelTask { Panel = panel };
        Comment comment = new Comment { CommentTitle = "Test", CommentResolved = false };

        /*string result = _commentLogic.ResolvedComment(userNotInTeam, comment, task);

        Assert.AreEqual(
            "Solo los usuarios que pertenecen al equipo o los administradores del sistema pueden modificar un comentario.",
            result);#1#
        Assert.IsFalse(comment.CommentResolved, "El comentario no debería haber sido marcado como resuelto.");
    }


    [TestMethod]
    public void ResolvedComment_AlreadyResolved_ShouldReturnErrorMessage()
    {
        User user = new User { Name = "Juan", Rol = "user" };
        Team team = new Team { MaxUsers = 10, ListUser = new List<User> { user } };
        Panel panel = new Panel { PanelTeam = team };
        PanelTask task = new PanelTask { Panel = panel };
        Comment comment = new Comment { CommentTitle = "Test", CommentResolved = true };

       // string result = _commentLogic.ResolvedComment(user, comment, task);

        //Assert.AreEqual("Este comentario ya ha sido marcado como resuelto.", result);
        Assert.IsTrue(comment.CommentResolved, "El comentario debería seguir marcado como resuelto.");
    }
}*/