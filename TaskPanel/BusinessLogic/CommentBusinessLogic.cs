using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class CommentBusinessLogic
{
    private readonly IRepository<Comment, string> _commentRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly IRepository<Team, string> _teamRepository;
    private readonly PanelTasksBusinessLogic _panelTasksBusinessLogic;
    private readonly SessionBusinessLogic _sessionBusinessLogic;

    public CommentBusinessLogic(IRepository<Comment, string> commentRepository,
        IRepository<User, string> userRepository
        , IRepository<Team, string> teamRepository,
        PanelTasksBusinessLogic panelTasksBusinessLogic,
        SessionBusinessLogic sessionBusinessLogic)
    {
        _commentRepository = commentRepository;
        _userRepository = userRepository;
        _teamRepository = teamRepository;
        _panelTasksBusinessLogic = panelTasksBusinessLogic;
        _sessionBusinessLogic = sessionBusinessLogic;
    }

    public List<CommentDto> GetCommentsFromTasks(int taskId)
    {
        List<Comment> allComments = _commentRepository.GetList().ToList();
        List<Comment> taskComments = allComments
            .Where(c =>
                c.Task.Id == taskId
            )
            .ToList();

        return ConvertListToDto(taskComments);
    }


    public void CreateCommentToPanelTask(CommentDto newComment, int taskId)
    {
        PanelTask taskPanel = _panelTasksBusinessLogic.GetTask(taskId);
        if (taskPanel == null)
        {
            throw new CommentLogicException("Task not found.");
        }

        User user = _sessionBusinessLogic.GetSessionUser();
        if (user == null)
        {
            throw new CommentLogicException("No user is currently logged in.");
        }
        if (taskPanel.Panel == null || taskPanel.Panel.Team == null || taskPanel.Panel.Team.Users == null)
        {
            throw new CommentLogicException("The panel, team, or users list is not properly initialized.");
        }

        if (!taskPanel.Panel.Team.Users.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can make comments on tasks.");
        }

        List<CommentDto> comments = GetCommentsFromTasks(taskId);
        if (comments.Any(c =>
                c.Title.ToLower().Equals(newComment.Title.ToLower(), StringComparison.OrdinalIgnoreCase)))
            throw new CommentLogicException(
                $"There is already a comment by this title in this task:'{newComment.Title}' .");

        var creatorUser = _userRepository.FindByParameter(user.EmailAddress); 
        if (creatorUser == null)
        {
            throw new CommentLogicException("The user could not be found in the repository.");
        }
        newComment.CreatorComment = creatorUser;
        Comment comment = ConvertToDomain(newComment, taskPanel);
        _commentRepository.Add(comment);
    }

    public void DeleteCommentFromPanelTask(int commentId)
    {
        Comment comment = _commentRepository.FindById(commentId);
        if (comment == null)
        {
            throw new CommentLogicException("Comment not found.");
        }
        User user = _sessionBusinessLogic.GetSessionUser();
        if (!comment.Task.Panel.Team.Users.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can delete comments on tasks.");
        }

        _commentRepository.Remove(comment);
    }


    public void ResolvedComment(int commentId)
    {
        User user = _sessionBusinessLogic.GetSessionUser();
        
        Comment comment = _commentRepository.FindById(commentId);

        if (!comment.Task.Panel.Team.Users.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException("Only administrators or team members can edit comments on tasks.");
        }

        if (comment.CommentResolved)
        {
            throw new CommentLogicException("This Comment has already been resolved.");
        }

        var resolvedByUser = _userRepository.FindByParameter(user.EmailAddress);

        if (resolvedByUser == null)
        {
            throw new CommentLogicException("The resolving user could not be found.");
        }

        comment.CommentResolved = true;
        comment.CommentResolvedBy = resolvedByUser;
        comment.CommentResolvedDate = DateTime.Now;

        User creator = comment.CreatorUser;
        if (creator == null)
        {
            throw new CommentLogicException("The creator of the comment could not be found.");
        }

        string notificationMessage =
            $"Your comment '{comment.CommentTitle}' has been resolved by {resolvedByUser.Name} {resolvedByUser.LastName}.";
        Notification notification = new Notification(notificationMessage)
        {
            UserId = creator.Id,
            User = creator
        };

        creator.Notifications.Add(notification);

        _commentRepository.Update(comment);
        _userRepository.Update(creator);
    }


    public Comment GetComment(string panelName, string panelTeamName, string taskTitle, string commentTitle)
    {
        List<Comment> allComments = _commentRepository.GetList().ToList();
        Comment comment = allComments.FirstOrDefault(comment =>
            comment.Task != null &&
            comment.Task.Panel != null &&
            comment.Task?.Panel?.PanelName == panelName &&
            comment.Task?.Panel?.Team?.TeamName == panelTeamName &&
            comment.Task?.TaskTitle == taskTitle &&
            comment.CommentTitle == commentTitle);
        if (comment == null)
            throw new CommentLogicException("Clould not find comment");
        return comment;
    }

    public List<CommentDto> ConvertListToDto(List<Comment> coments)
    {
        var comentsDtos = new List<CommentDto>();
        foreach (var comment in coments)
        {
            var dto = ConvertToDto(comment);
            comentsDtos.Add(dto);
        }

        return comentsDtos;
    }

    public CommentDto ConvertToDto(Comment comment)
    {
        if (comment == null) throw new CommentLogicException("Comment can not be null");

        return new CommentDto
        {
            Title = comment.CommentTitle ?? "Unknown Title",
            Body = comment.CommentBody ?? "Unknown Body",
            CreationDate = comment.CommentDate,
            ResolvedDate = comment.CommentResolvedDate,
            Resolved = comment.CommentResolved,
            TaskTitle = comment.Task?.TaskTitle ?? "Unknown Task",
            PanelName = comment.Task?.Panel?.PanelName ?? "Unknown Panel",
            PanelTeam = comment.Task?.Panel?.Team?.TeamName ?? "Unknown Team",
            UserResolvedEmail =
                comment.CommentResolvedBy?.EmailAddress ?? "Unresolved",
            CreatorComment = comment.CreatorUser,
            Id = comment.Id
        };
    }

    public Comment ConvertToDomain(CommentDto commentDto, PanelTask
        taskPanel)
    {
        if (commentDto == null) throw new CommentLogicException("Comment can not be null");

        return new Comment(commentDto.Title, commentDto.Body, taskPanel, commentDto.CreatorComment);
    }
}