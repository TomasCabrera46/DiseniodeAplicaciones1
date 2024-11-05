using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;
using Dtos;

namespace BusinessLogic;

public class CommentBusinessLogic
{
    private readonly IRepository<Comment, string> _commentRepository;
    private readonly IRepository<PanelTask, string> _taskRepository;
    private readonly IRepository<Team, string> _teamRepository;
    private readonly IRepository<Panel, string> _panelRepository;
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly PanelTasksBusinessLogic _panelTasksBusinessLogic;

    public CommentBusinessLogic(IRepository<Comment, string> commentRepository,
        IRepository<PanelTask, string> taskRepository
        , IRepository<Team, string> teamRepository, IRepository<Panel, string> panelRepository,
        UsersBusinessLogic userBusinessLogic, PanelTasksBusinessLogic panelTasksBusinessLogic)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _teamRepository = teamRepository;
        _panelRepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _panelTasksBusinessLogic = panelTasksBusinessLogic;
    }

    public List<CommentDto> GetCommentsFromTasks(string panelName, string teamName, string taskTitle)
    {
        List<Comment> allComments = _commentRepository.GetList().ToList();
        List<Comment> taskComments = allComments.FindAll(c =>
            c.PanelTask.TaskTitle.Trim().Equals(taskTitle.Trim(), StringComparison.OrdinalIgnoreCase) &&
            c.PanelTask.Panel.PanelName.Trim().Equals(panelName.Trim(), StringComparison.OrdinalIgnoreCase) &&
            c.PanelTask.Panel.PanelTeam.TeamName.Trim()
                .Equals(teamName.Trim(), StringComparison.OrdinalIgnoreCase)
        ).ToList();
        return ConvertListToDto(taskComments);
    }

    public void CreateCommentToPanelTask(CommentDto newComment, User user, string panelName, string panelTeamName,
        string taskTitle)
    {
        Team team = _teamRepository.FindByParameter(panelTeamName);
        /*if (!team.ListUser.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can make comments on tasks.");
        }*/

        PanelTask taskPanel = _panelTasksBusinessLogic.GetTask(panelName, panelTeamName, taskTitle);
        List<CommentDto> comments = GetCommentsFromTasks(panelName, panelTeamName, taskTitle);
        if (comments.Any(c =>
                c.Title.ToLower().Equals(newComment.Title.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new CommentLogicException(
                $"There is already a comment by this title in this task:'{newComment.Title}' .");
        }

        Comment comment = ConvertToDomain(newComment, taskPanel);
        _commentRepository.Add(comment);
    }

    public void DeleteCommentFromPanelTask(User user, string panelName, string panelTeamName, string taskTitle,
        string commentTitle)
    {
        Team team = _teamRepository.FindByParameter(panelTeamName);
        /*if (!team.ListUser.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can delete comments on tasks.");
        }*/

        Comment comment = GetComment(panelName, panelTeamName, taskTitle, commentTitle);
        _commentRepository.Remove(comment);
    }


    public void ResolvedComment(User user, string panelName, string panelTeamName, string taskTitle,
        string commentTitle)
    {
        Team team = _teamRepository.FindByParameter(panelTeamName);
        /*if (!team.ListUser.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Only administrators or team members can edit comments on tasks.");
        }*/

        Comment comment = GetComment(panelName, panelTeamName, taskTitle, commentTitle);
        if (comment.CommentResolved)
        {
            throw new CommentLogicException("This Comment has already been resolved.");
        }

        comment.CommentResolved = true;
        comment.CommentResolvedBy = user;
        comment.CommentResolvedDate = DateTime.Now;
    }

    public Comment GetComment(string panelName, string panelTeamName, string taskTitle, string commentTitle)
    {
        List<Comment> allComments = _commentRepository.GetList().ToList();
        Comment comment = allComments.FirstOrDefault(comment =>
            comment.PanelTask != null &&
            comment.PanelTask.Panel != null &&
            comment.PanelTask?.Panel?.PanelName == panelName &&
            comment.PanelTask?.Panel?.PanelTeam?.TeamName == panelTeamName &&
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
            PanelTeam = comment.PanelTask?.Panel?.PanelTeam?.TeamName ?? "Unknown Team", 
            UserResolvedEmail =
                comment.CommentResolvedBy?.EmailAddress ?? "Unresolved" 
        };
    }

    public Comment ConvertToDomain(CommentDto commentDto, PanelTask
        taskPanel)
    {
        if (commentDto == null)
        {
            throw new CommentLogicException("Comment can not be null");
        }

        return new Comment(commentDto.Title, commentDto.Body, taskPanel);
    }
}