using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class CommentRepositoryMemory : IRepository<Comment, string>
{
    private readonly SqlContext _context;

    public CommentRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public Comment Add(Comment item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Comments.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(Comment item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Comments.Remove(item);
        _context.SaveChanges();
    }

    public Comment FindByParameter(string t)
    {
        if (string.IsNullOrWhiteSpace(t))
        {
            throw new ArgumentException("El titulo del comentario no puede estar vacío o nulo.", nameof(t));
        }

        return _context.Comments
            .FirstOrDefault(u => u.CommentTitle.ToLower().Equals(t.ToLower(), StringComparison.OrdinalIgnoreCase));
    }

    public IList<Comment> GetList()
    {
        return _context.Comments.ToList();
    }

    public bool Exists(string key)
    {
        return _context.Comments.Any(c => c.CommentTitle.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Comment item)
    {
        var existingItem = FindByParameter(item.CommentTitle);
        if (existingItem != null)
        {
            _context.Comments.Update(item);
            _context.SaveChanges();
        }
    }
}