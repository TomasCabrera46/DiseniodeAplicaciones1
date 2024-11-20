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
    
    public Comment FindById(int id)
    {
        if (id < 0)
        {
            throw new ArgumentException("Id must be at least 1.", nameof(id));
        }

        return _context.Comments
            .FirstOrDefault(u => u.Id == id);
    }
    
    public IList<Comment> GetList()
    {
        return _context.Comments
            .Include(c => c.Task) // Incluye la relación con PanelTask
            .ThenInclude(pt => pt.Panel) // Incluye la relación anidada con Panel
            .ThenInclude(p => p.Team) // Incluye la relación anidada con Team
            .ToList();
    }


    public bool Exists(string key)
    {
        return _context.Comments.Any(c => c.CommentTitle.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Comment item)
    {
        // Validar que el elemento tiene un Id válido
        if (item == null || item.Id <= 0)
        {
            throw new ArgumentException("The comment to update is invalid.");
        }

        // Buscar el comentario en la base de datos por Id
        var existingItem = _context.Comments.FirstOrDefault(c => c.Id == item.Id);
        if (existingItem == null)
        {
            throw new InvalidOperationException("The comment to update does not exist.");
        }

        // Actualizar únicamente las propiedades necesarias
        existingItem.CommentTitle = item.CommentTitle;
        existingItem.CommentBody = item.CommentBody;
        existingItem.CommentResolved = item.CommentResolved;
        existingItem.CommentResolvedDate = item.CommentResolvedDate;
        existingItem.CommentResolvedBy = item.CommentResolvedBy;

        // Guardar los cambios
        _context.Comments.Update(existingItem);
        _context.SaveChanges();
    }

}