namespace Repository;

public interface IRepository<T>
{
    T Add(T item);
    void Remove(T item);
    T FindByParameter(string t);

    IList<T> GetList();

    /*
    void Update(T item);
*/
}