using Domain.ExceptionsDomain;

namespace Domain;

public class Comment
{
    private string _commentBody;
    private DateTime _commentDate;
    private bool _commentResolved;
    private User? _commentResolvedBy;
    private DateTime? _commentResolvedDate;
    private string _commentTitle;
    private PanelTask? _panelTask;
    private User? _creatorUser;

    public Comment()
    {
        CommentResolved = false;
        CommentResolvedBy = null;
        CommentResolvedDate = null;
    }

    public Comment(string commentTitle, string commentBody, PanelTask taskPanel, User? commentDtoCreatorComment)
    {
        CommentTitle = commentTitle;
        CommentBody = commentBody;
        CommentDate = DateTime.Today;
        PanelTask = taskPanel;
        CommentResolved = false;
        CommentResolvedBy = null;
        CommentResolvedDate = null;
    }

    public int Id { get; set; }

    public int PanelTaskId { get; set; }

    public virtual PanelTask Task { get; set; }
    
    public User CreatorUser
    {
        get { return _creatorUser; }
        set
        {
            if (value == null)
                throw new PanelException("The comment must have a creator user");
            _creatorUser = value;
        }
    }
    public string? CommentTitle
    {
        get => _commentTitle;
        set
        {
            if (value == null)
                throw new CommentException("The title can not be null");
            ValidateCommentTitle(value);
            _commentTitle = value;
        }
    }

    public string? CommentBody
    {
        get => _commentBody;
        set
        {
            if (value == null)
                throw new CommentException("The body can not be null");
            ValidateCommentBody(value);
            _commentBody = value;
        }
    }

    public DateTime CommentDate
    {
        get => _commentDate;
        set
        {
            if (value.Date != DateTime.Today) throw new CommentException("The comment date must be the current date.");
            _commentDate = value;
        }
    }

    public bool CommentResolved
    {
        get => _commentResolved;
        set
        {
            _commentResolved = value;
            if (!_commentResolved)
            {
                _commentResolvedBy = null;
                _commentResolvedDate = null;
            }
        }
    }

    public User? CommentResolvedBy
    {
        get => _commentResolvedBy;
        set
        {
            if (CommentResolved)
            {
                if (value == null)
                    throw new CommentException("The comment cannot be resolved by a null or empty user.");
                _commentResolvedBy = value;
            }
            else
            {
                if (value != null)
                    throw new CommentException("Cannot set comment resolved by when comment is not resolved.");
            }
        }
    }

    public DateTime? CommentResolvedDate
    {
        get => _commentResolvedDate;
        set
        {
            if (CommentResolved)
            {
                if (value.HasValue && value.Value.Date < _commentDate.Date)
                    throw new CommentException("The comment resolved date cannot be before the comment date.");
                _commentResolvedDate = value;
            }
            else
            {
                if (value != null)
                    throw new CommentException("Cannot set a comment resolved date when comment is not resolved.");
            }
        }
    }

    public PanelTask PanelTask
    {
        get => _panelTask;
        set => _panelTask = value ?? throw new PanelException("The panelTask must have a team associated");
    }
    /*public Comment()
    {
        CommentResolved = false;
        CommentResolvedBy = null;
        CommentResolvedDate = null;
    }
    public Comment(string commentTitle, string commentBody, PanelTask taskPanel, User creatorCommentUser)
    {
        CommentTitle = commentTitle;
        CommentBody = commentBody;
        CommentDate = DateTime.Today;
        PanelTask = taskPanel;
        CommentResolved = false;
        CommentResolvedBy = null;
        CommentResolvedDate = null;
        CreatorUser = creatorCommentUser;
    }*/
    
    private void ValidateCommentTitle(string commentTitle)
    {
        if (string.IsNullOrWhiteSpace(commentTitle))
            throw new CommentException("The comment title cannot be empty.");
    }

    private void ValidateCommentBody(string commentBody)
    {
        if (string.IsNullOrWhiteSpace(commentBody))
            throw new CommentException("The comment body cannot be empty.");
    }

    private void ValidateCommentResolvedBy(string commentResolvedBy)
    {
        if (string.IsNullOrWhiteSpace(commentResolvedBy))
            throw new CommentException("The comment resolved by cannot be empty.");
    }
}