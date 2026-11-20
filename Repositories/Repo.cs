using oisp_console.Interfaces;

namespace oisp_console.Repositories;

public class Repo<T, TKey> : IRepo<T, TKey>
{
    private List<T> _values = [];

    public Repo()
    { }

    public Repo(List<T> initialValues)
    {
        _values = initialValues;
    }

    public T? Add(T newValue)
    {
        throw new NotImplementedException();
    }

    public ICollection<T> AddRange(ICollection<T> newValues)
    {
        throw new NotImplementedException();
    }

    public T? Get(TKey key)
    {
        throw new NotImplementedException();
    }

    public T? Get(Func<T, bool> predicate)
    {
        throw new NotImplementedException();
    }

    public ICollection<T> GetEntries()
    {
        throw new NotImplementedException();
    }

    public ICollection<T> GetEntries(Func<T, bool> predicate)
    {
        throw new NotImplementedException();
    }

    public T? Remove(TKey key)
    {
        throw new NotImplementedException();
    }

    public T? Remove(Func<T, bool> predicate)
    {
        throw new NotImplementedException();
    }

    public ICollection<T> RemoveRange(Func<T, bool> predicate)
    {
        throw new NotImplementedException();
    }

    public T? Replace(TKey key, T newValue)
    {
        throw new NotImplementedException();
    }

    public T? Replace(Func<T, bool> predicate, T newValue)
    {
        throw new NotImplementedException();
    }

    private ICollection<object> GetKeyValues(T obj)
    {
        return [];
    }
}