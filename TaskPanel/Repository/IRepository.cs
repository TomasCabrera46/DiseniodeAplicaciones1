namespace Repository;

public interface IRepository<T>
{
    void Add(T item);
    void Remove(T item);
    /*
    T FindById(int id);
    */
    IEnumerable<T> GetAll();
    /*
    void Update(T item);
*/
}