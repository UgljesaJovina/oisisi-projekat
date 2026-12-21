using System.Data;
using System.Reflection;
using oisp_console.Attributes;
using oisp_console.Interfaces;
using oisp_console.Models.Keys;

namespace oisp_console.Repositories;

public class Repo<T> : IRepo<T> where T : class
{
    private List<T> _values = [];

    static PropertyInfo[] keyProperties = [];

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

    public virtual bool Exists(ModelKey key)
    {
        return _values.Any(v => GetKey(v).Equals(key));
    }

    public virtual T? Get()
    {
        return _values.FirstOrDefault();
    }

    public virtual T? Get(ModelKey key)
    {
        return _values.FirstOrDefault(v => GetKey(v).Equals(key));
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

    public virtual bool Remove(ModelKey key)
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

    public virtual T? Replace(ModelKey key, T newValue)
    {
        T? val = _values.FirstOrDefault(v => GetKey(v).Equals(key));
        if (val is null) return null;

        var properties = typeof(T).GetProperties().Where(p => p.GetCustomAttribute<KiAttribute>() is null);
        foreach (var p in properties)
        {
            p.SetValue(val, p.GetValue(newValue));
        }

        return val;
    }

    public virtual T? Replace(Func<T, bool> predicate, T newValue)
    {
        T? val = _values.FirstOrDefault(predicate);
        if (val is null) return null;

        var properties = typeof(T).GetProperties().Where(p => p.GetCustomAttribute<KiAttribute>() is null);
        foreach (var p in properties)
        {
            p.SetValue(val, p.GetValue(newValue));
        }

        return val;
    }

    public virtual ModelKey GetKey(T val)
    {
        if (keyProperties.Length == 0)
        {
            keyProperties = typeof(T).GetProperties()
                .Select(p => new { prop=p, kiattr=p.GetCustomAttribute<KiAttribute>() })
                .Where(o => o.kiattr is not null)
                .OrderBy(o => o.kiattr!.Order)
                .Select(o => o.prop)
                .ToArray();

            if (keyProperties.Length == 0)
                throw new MissingPrimaryKeyException("There is no keys on this model");
        }

        return new ModelKey(keyProperties.Select(k => k.GetValue(val)!).ToArray());
    }
}