namespace oisp_console.Interfaces;

public interface IRepo<T, TKey>
{
    public T? Add(T newValue);
    public IEnumerable<T> AddRange(IEnumerable<T> newValues);
    public IEnumerable<T> GetEntries();
    public IEnumerable<T> GetEntries(Func<T, bool> predicate);
    public T? Get(TKey key);
    public T? Get(Func<T, bool> predicate);
    public T? Replace(TKey key, T newValue);
    public T? Replace(Func<T, bool> predicate, T newValue);
    public bool Remove(TKey key);
    public bool Remove(Func<T, bool> predicate);
    public IEnumerable<T> RemoveRange(Func<T, bool> predicate);
    public bool Exists(TKey key);
}
