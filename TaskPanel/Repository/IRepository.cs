namespace Repository;

public interface IRepository<T, Tkey>
{
    T Add(T item);
    void Remove(T item);
    T FindByParameter(Tkey t);
    T FindById(int t);

    IList<T> GetList();

    bool Exists(Tkey key);
    void Update(T item);

}