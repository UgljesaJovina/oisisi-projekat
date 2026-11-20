using System.Data;
using System.Reflection;
using oisp_console.Attributes;
using oisp_console.Interfaces;

namespace oisp_console.Repositories;

public class Repo<T, TKey> : IRepo<T, TKey> where T : class where TKey : IEquatable<T>, IEquatable<TKey>, new()
{
    private List<T> _values = [];

    public Repo()
    { }

    public Repo(List<T> initialValues)
    {
        _values = initialValues;
    }

    public virtual T? Add(T newValue)
    {
        if (!Exists(GetKey(newValue)))
        {
            _values.Add(newValue);
            return newValue;
        }
        return null;
    }

    public virtual IEnumerable<T> AddRange(IEnumerable<T> newValues)
    {
        return newValues.Where(v => Add(v) is not null);
    }

    public virtual bool Exists(TKey key)
    {
        return _values.Any(v => GetKey(v)?.Equals(key) ?? throw new NoNullAllowedException($"Key of {v} is null!"));
    }

    public virtual T? Get(TKey key)
    {
        return _values.FirstOrDefault(v => GetKey(v)?.Equals(key) ?? throw new NoNullAllowedException($"Key of {v} is null!"));
    }

    public virtual T? Get(Func<T, bool> predicate)
    {
        return _values.FirstOrDefault(predicate);
    }

    public virtual IEnumerable<T> GetEntries()
    {
        return _values;
    }

    public virtual IEnumerable<T> GetEntries(Func<T, bool> predicate)
    {
        return _values.Where(predicate);
    }

    public virtual bool Remove(TKey key)
    {
        T? val = _values.FirstOrDefault(v => GetKey(v).Equals(key));
        return val is not null && _values.Remove(val);
    }

    public virtual bool Remove(Func<T, bool> predicate)
    {
        T? val = _values.FirstOrDefault(predicate);
        return val is not null && _values.Remove(val);
    }

    // will wait for the user to call a ToList/ToArray on the object
    public virtual IEnumerable<T> RemoveRange(Func<T, bool> predicate)
    {
        foreach (var val in _values.ToList())
        {
            if (predicate(val))
            {
                _values.Remove(val);
                yield return val;
            }
        }
    }

    public virtual T? Replace(TKey key, T newValue)
    {
        throw new NotImplementedException();
    }

    public virtual T? Replace(Func<T, bool> predicate, T newValue)
    {
        throw new NotImplementedException();
    }

    protected virtual TKey GetKey(T val)
    {
        TKey ret = new();
        foreach (var key_prop in typeof(TKey).GetProperties())
        {
            ChoAttribute? cho;
            object? prop_val = null;
            string key_name = key_prop.Name;
            if ((cho = key_prop.GetCustomAttribute<ChoAttribute>()) is not null)
                key_name = cho.OriginalFieldName;
            
            prop_val = typeof(T).GetProperties().FirstOrDefault(prop => prop.Name == key_name)?.GetValue(val)
                    ?? throw new NoNullAllowedException("Cho attribute names a property that doesnt exist, or that property has a null value");
            
            key_prop.SetValue(ret, prop_val);
        }

        return ret;
    }
}