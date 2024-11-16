using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using Dtos;

namespace BusinessLogic;

public class CommentBusinessLogic
{
    private readonly IRepository<Comment, string> _commentRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly IRepository<Team, string> _teamRepository; 
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly PanelTasksBusinessLogic _panelTasksBusinessLogic;

    public CommentBusinessLogic(IRepository<Comment, string> commentRepository,
        IRepository<User, string> userRepository
        , IRepository<Team, string> teamRepository, 
        UsersBusinessLogic userBusinessLogic, PanelTasksBusinessLogic panelTasksBusinessLogic)
    {
        _commentRepository = commentRepository;
        _userRepository = userRepository;
        _teamRepository = teamRepository;
        _userBusinessLogic = userBusinessLogic;
        _panelTasksBusinessLogic = panelTasksBusinessLogic;
    }

    public List<CommentDto> GetCommentsFromTasks(string panelName, string teamName, string taskTitle)
    {
        List<Comment> allComments = _commentRepository.GetList().ToList();

        // Filtrar los comentarios asegurándose de que todas las propiedades necesarias no sean nulas
        List<Comment> taskComments = allComments
            .Where(c => 
                c.PanelTask != null && 
                c.PanelTask.Panel != null && 
                c.PanelTask.Panel.Team != null &&
                string.Equals(c.PanelTask.TaskTitle?.Trim(), taskTitle?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(c.PanelTask.Panel.PanelName?.Trim(), panelName?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(c.PanelTask.Panel.Team.TeamName?.Trim(), teamName?.Trim(), StringComparison.OrdinalIgnoreCase)
            )
            .ToList();


        return ConvertListToDto(taskComments);
    }


    public void CreateCommentToPanelTask(CommentDto newComment, User user, string panelName, string panelTeamName,
        string taskTitle)
    {
        Team team = _teamRepository.FindByParameter(panelTeamName);
        if (!team.Users.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can make comments on tasks.");
        }

        PanelTask taskPanel = _panelTasksBusinessLogic.GetTask(panelName, panelTeamName, taskTitle);
        List<CommentDto> comments = GetCommentsFromTasks(panelName, panelTeamName, taskTitle);
        if (comments.Any(c =>
                c.Title.ToLower().Equals(newComment.Title.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new CommentLogicException(
                $"There is already a comment by this title in this task:'{newComment.Title}' .");
        }

        var creatorUser = _userRepository.FindByParameter(user.EmailAddress); // Asegúrate de que `FindByParameter` obtenga el usuario desde la DB
        newComment.CreatorComment = creatorUser;
        Comment comment = ConvertToDomain(newComment, taskPanel);
        _commentRepository.Add(comment);
    }

    public void DeleteCommentFromPanelTask(User user, string panelName, string panelTeamName, string taskTitle,
        string commentTitle)
    {
        Team team = _teamRepository.FindByParameter(panelTeamName);
        if (!team.Users.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can delete comments on tasks.");
        }

        Comment comment = GetComment(panelName, panelTeamName, taskTitle, commentTitle);
        _commentRepository.Remove(comment);
    }


    public void ResolvedComment(User user, string panelName, string panelTeamName, string taskTitle, string commentTitle)
    {
        Team team = _teamRepository.FindByParameter(panelTeamName);
        if (!team.Users.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException("Only administrators or team members can edit comments on tasks.");
        }

        Comment comment = GetComment(panelName, panelTeamName, taskTitle, commentTitle);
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

        string notificationMessage = $"Your comment '{comment.CommentTitle}' has been resolved by {resolvedByUser.Name} {resolvedByUser.LastName}.";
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
            comment.PanelTask != null &&
            comment.PanelTask.Panel != null &&
            comment.PanelTask?.Panel?.PanelName == panelName &&
            comment.PanelTask?.Panel?.Team?.TeamName == panelTeamName &&
            comment.PanelTask?.TaskTitle == taskTitle &&
            comment.CommentTitle == commentTitle);
        if (comment == null)
            throw new CommentLogicException("Clould not find comment");
        return comment;
    }

    public List<CommentDto> ConvertListToDto(List<Comment> coments)
    {
        List<CommentDto> comentsDtos = new List<CommentDto>();
        foreach (var comment in coments)
        {
            var dto = ConvertToDto(comment);
            comentsDtos.Add(dto);
        }

        return comentsDtos;
    }

    public CommentDto ConvertToDto(Comment comment)
    {
        if (comment == null)
        {
            throw new CommentLogicException("Comment can not be null");
        }

        return new CommentDto()
        {
            Title = comment.CommentTitle ?? "Unknown Title",
            Body = comment.CommentBody ?? "Unknown Body",
            CreationDate = comment.CommentDate,
            ResolvedDate = comment.CommentResolvedDate,
            Resolved = comment.CommentResolved, 
            TaskTitle = comment.PanelTask?.TaskTitle ?? "Unknown Task", 
            PanelName = comment.PanelTask?.Panel?.PanelName ?? "Unknown Panel", 
            PanelTeam = comment.PanelTask?.Panel?.Team?.TeamName ?? "Unknown Team", 
            UserResolvedEmail =
                comment.CommentResolvedBy?.EmailAddress ?? "Unresolved",
            CreatorComment = comment.CreatorUser
        };
    }

    public Comment ConvertToDomain(CommentDto commentDto, PanelTask
        taskPanel)
    {
        if (commentDto == null)
        {
            throw new CommentLogicException("Comment can not be null");
        }

        return new Comment(commentDto.Title, commentDto.Body, taskPanel,commentDto.CreatorComment);
    }
}