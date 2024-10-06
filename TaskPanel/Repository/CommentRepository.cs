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
        throw new NotImplementedException();
    }

    public Comment FindByParameter(string t)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}