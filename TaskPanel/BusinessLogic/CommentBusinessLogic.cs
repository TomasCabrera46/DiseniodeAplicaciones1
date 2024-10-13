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


    public CommentBusinessLogic(IRepository<Comment, string> commentRepository,
        IRepository<PanelTask, string> taskRepository
        , IRepository<Team, string> teamRepository, IRepository<Panel, string> panelRepository,
        UsersBusinessLogic userBusinessLogic)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _teamRepository = teamRepository;
        _panelRepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
    }

    public void CreateCommentToPanelTask(Comment newComment, Panel panel, User user, PanelTask taskPanel, Team team)
    {
        if (!team.ListUser.Contains(user) && !user.IsAdmin)
        {
            throw new CommentLogicException(
                "Solo los usuarios que pertenecen al equipo o los administradores del sistema pueden modificar un panel.");
        }

        if (taskPanel.ListComments.Any(c =>
                c.CommentTitle.ToLower().Equals(newComment.CommentTitle.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new CommentLogicException(
                $"Ya existe un panel con el nombre '{newComment.CommentTitle}' en este equipo.");
        }

        taskPanel.ListComments.Add(newComment);
        panel.ListPanelTask.Add(taskPanel);
        _commentRepository.Add(newComment);
        _taskRepository.Update(taskPanel);
        _panelRepository.Update(panel);
    }

    public string DeleteCommentFromPanelTask(Comment commentToDelete, User user, PanelTask task, Team team)
    {
        string errorMesagge = string.Empty;

        if (!task.ListComments.Contains(commentToDelete))
        {
            errorMesagge = "El comment no pertenece a la tarea.";
        }

        _userBusinessLogic.CheckPermissionsAdmin(user);
        if (!team.ListUser.Contains(user))
        {
            errorMesagge = "Solo el creador del panel o un administrador del sistema pueden eliminar este panel.";
        }

        task.ListComments.Remove(commentToDelete);
        _commentRepository.Remove(commentToDelete);
        _taskRepository.Update(task);

        return errorMesagge;
    }


    public string ResolvedComment(User user, Comment commentToResolve, PanelTask panelTask)
    {
        string errorMesagge = string.Empty;

        if (!panelTask.Panel.PanelTeam.ListUser.Contains(user) && !user.IsAdmin)
        {
            errorMesagge =
                "Solo los usuarios que pertenecen al equipo o los administradores del sistema pueden modificar un comentario.";
        }

        if (commentToResolve.CommentResolved)
        {
            errorMesagge = "Este comentario ya ha sido marcado como resuelto.";
        }

        if (errorMesagge == string.Empty)
        {
            commentToResolve.CommentResolved = true;
            //commentToResolve.CommentResolvedBy = user.Name;
            commentToResolve.CommentResolvedDate = DateTime.Now;
            _commentRepository.Update(commentToResolve);
        }

        return errorMesagge;
    }

    public CommentDto ConvertToDto(Comment comment)
    {
        if (comment == null)
        {
            throw new CommentLogicException("Comment can not be null");
        }

        return new CommentDto()
        {
            Title = comment.CommentTitle,
            Body = comment.CommentBody,
            CreationDate = comment.CommentDate,
            
        };
    }
}