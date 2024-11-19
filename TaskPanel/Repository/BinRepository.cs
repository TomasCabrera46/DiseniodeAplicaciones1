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

    public Bin FindByParameter(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("The parameter cannot be empty or null.", nameof(email));
        }

        var loweredEmail = email.ToLower();

        return _context.Bin
            .Include(b => b.Tasks)
            .Include(b => b.userBin)
            .FirstOrDefault(b => b.userBin.EmailAddress.ToLower() == loweredEmail);
    }
    
    public Bin FindById(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("Id must be at least 1.", nameof(id));
        }

        return _context.Bin
            .Include(b => b.Tasks)
            .Include(b => b.userBin)
            .FirstOrDefault(b => b.Id == id);
    }
    
    public IList<Bin> GetList()
    {
        return _context.Bin.Include(b => b.Tasks).ToList();
    }

    public bool Exists(string binId)
    {
        if (int.TryParse(binId, out int parsedBinId))
        {
            return _context.Bin.Any(b => b.Id == parsedBinId);
        }
    
        throw new ArgumentException("El binId proporcionado no es válido.");
    }

    public void Update(Bin item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        var existingItem = _context.Bin.Include(b => b.Tasks).FirstOrDefault(b => b.Id == item.Id);

        if (existingItem != null)
        {
            existingItem.CantAct = item.CantAct;
            existingItem.CantMax = item.CantMax;
            existingItem.UserId = item.UserId;

            _context.SaveChanges();
        }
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