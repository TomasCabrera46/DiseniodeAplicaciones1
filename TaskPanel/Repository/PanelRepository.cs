using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class PanelRepositoryMemory : IRepository<Panel, string>

{
    private readonly SqlContext _context;

    public PanelRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public PanelRepositoryMemory()
    {
        throw new NotImplementedException();
    }

    public Panel Add(Panel item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Panels.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(Panel item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Panels.Remove(item);
        _context.SaveChanges();
    }


    public Panel FindByParameter(string t)
    {
        if (string.IsNullOrWhiteSpace(t))
            throw new ArgumentException("The panel name cannot be empty or null.", nameof(t));
        return _context.Panels
            .Include(p => p.Team)
            .FirstOrDefault(u => u.PanelName.ToLower().Equals(t.ToLower(), StringComparison.OrdinalIgnoreCase));
    }

    public IList<Panel> GetList()
    {
        return _context.Panels
            .Include(p => p.Team)
            .Include(p => p.CreatorUser)
            .ToList();
    }

    public bool Exists(string key)
    {
        return _context.Panels.Any(t => t.PanelName.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Panel item)
    {
        var existingItem = FindByParameter(item.PanelName);
        if (existingItem != null)
        {
            _context.Panels.Update(item);
            _context.SaveChanges();
        }
    }

    public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
    {
        return _context.Panels
            .Include(p => p.Team)
            .Include(p => p.Tasks)
            .FirstOrDefault(p =>
                p.Team.TeamName.ToLower() == teamOriginal.ToLower() &&
                p.PanelName.ToLower() == nameOriginal.ToLower());
    }
}