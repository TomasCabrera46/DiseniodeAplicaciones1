namespace Repository;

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
}