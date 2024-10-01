namespace Repository;

public interface IRepository<T>
{
    void Add(T item);
    void Remove(T item);
    T FindByParameter(T item);
    IEnumerable<T> GetAll();
    /*
    void Update(T item);
*/
}