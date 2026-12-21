using oisp_console.Models.Keys;

namespace oisp_console.Interfaces;

public interface IRepo<T>
{
    public T? Add(T newValue);
    public IEnumerable<T> AddRange(IEnumerable<T> newValues);
    public IEnumerable<T> GetEntries();
    public IEnumerable<T> GetEntries(Func<T, bool> predicate);
    public T? Get();
    public T? Get(ModelKey key);
    public T? Get(Func<T, bool> predicate);
    public T? Replace(ModelKey key, T newValue);
    public T? Replace(Func<T, bool> predicate, T newValue);
    public bool Remove(ModelKey key);
    public bool Remove(Func<T, bool> predicate);
    public IEnumerable<T> RemoveRange(Func<T, bool> predicate);
    public bool Exists(ModelKey key);
    public ModelKey GetKey(T val);
}
