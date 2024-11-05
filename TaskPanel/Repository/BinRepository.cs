using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class BinRepositoryMemory : IRepository<Bin, string>
{
    private readonly SqlContext _context;

    public BinRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public Bin Add(Bin item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Bin.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(Bin item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Bin.Remove(item);
        _context.SaveChanges();
    }

    public Bin FindByParameter(string t)
    {
        /*if (string.IsNullOrWhiteSpace(t))
        {
            throw new ArgumentException("The parameter cannot be empty or null.", nameof(t));
        }

        return _context.Bin
            .Include(b => b.Tasks)
            .FirstOrDefault(b => b.User.EmailAddress.ToLower().Equals(t.ToLower(), StringComparison.OrdinalIgnoreCase));*/
        throw new NotImplementedException();
    }

    public IList<Bin> GetList()
    {
        return _context.Bin.Include(b => b.Tasks).ToList();
    }

    public bool Exists(string key)
    {
        //return _context.Bin.Any(b => b.User.EmailAddress.Equals(key, StringComparison.OrdinalIgnoreCase));
        throw new NotImplementedException();
    }

    public void Update(Bin item)
    {
        /*var existingItem = FindByParameter(item.User.EmailAddress);
        if (existingItem != null)
        {
            _context.Bin.Update(item);
            _context.SaveChanges();
        }*/
    }
}



/*namespace Repository;

public class BinRepositoryMemory : IRepository<Bin, string>
{
    private readonly List<Bin> _bins;
    
    public BinRepositoryMemory()
    {
        _bins = new List<Bin>();
    }

    public Bin Add(Bin item)
    {
        throw new NotImplementedException();
    }

    public void Remove(Bin item)
    {
        throw new NotImplementedException();
    }

    public Bin FindByParameter(string t)
    {
        throw new NotImplementedException();
    }

    public IList<Bin> GetList()
    {
        throw new NotImplementedException();
    }

    public bool Exists(string key)
    {
        throw new NotImplementedException();
    }

    public void Update(Bin item)
    {
        throw new NotImplementedException();
    }
}*/