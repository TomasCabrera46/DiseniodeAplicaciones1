using Domain;

namespace Repository;

public class CommentRepositoryMemory : IRepository<Comment,string>
{
    private readonly List<Comment> _comments;
    
    
    public CommentRepositoryMemory()
    {
        _comments = new List<Comment>();
    }

    public Comment Add(Comment item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _comments.Add(item);
        return item;    }

    public void Remove(Comment item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _comments.Remove(item);      }

    public Comment FindByParameter(string t)
    {
        if (string.IsNullOrWhiteSpace(t))
        {
            throw new ArgumentException("El titulo del comentario no puede estar vacío o nulo.", nameof(t));
        }

        return _comments.FirstOrDefault(u =>
            u.CommentTitle.ToLower().Equals(t.ToLower(), StringComparison.OrdinalIgnoreCase));
    }

    public IList<Comment> GetList()
    {
        return _comments;
    }

    public bool Exists(string key)
    {
        throw new NotImplementedException();
    }

    public void Update(Comment item)
    {
        var existingItem = FindByParameter(item.CommentTitle);
        if (existingItem != null)
        {
            _comments.Remove(existingItem);
            _comments.Add(item);
        }    
    }    
}