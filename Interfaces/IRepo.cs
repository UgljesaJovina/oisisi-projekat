namespace oisp_console.Interfaces;

public interface IRepo<T, TKey>
{
    public T? Add(T newValue);
    public ICollection<T> AddRange(ICollection<T> newValues);
    public ICollection<T> GetEntries();
    public ICollection<T> GetEntries(Func<T, bool> predicate);
    public T? Get(TKey key);
    public T? Get(Func<T, bool> predicate);
    public T? Replace(TKey key, T newValue);
    public T? Replace(Func<T, bool> predicate, T newValue);
    public T? Remove(TKey key);
    public T? Remove(Func<T, bool> predicate);
    public ICollection<T> RemoveRange(Func<T, bool> predicate);
}
