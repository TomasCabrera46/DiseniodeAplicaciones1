namespace Repository;

public interface IRepository<T>
{
    T Add(T item);
    void Remove(T item);
    /*
    T FindById(int id);
    */
    IList<T> GetList();

    IEnumerable<T> GetAll();
    /*
    void Update(T item);
*/
}