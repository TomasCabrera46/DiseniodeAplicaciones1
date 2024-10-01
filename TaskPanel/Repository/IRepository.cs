namespace Repository;

public interface IRepository<T, Tkey>
{
    T Add(T item);
    void Remove(T item);
    T FindByParameter(T item);
    
    T FindByName(Tkey id);
    IList<T> GetList();

    
    void Update(T item);

}