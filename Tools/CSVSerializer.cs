using System.Collections;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using oisp_console.Attributes;
using oisp_console.Interfaces;

namespace oisp_console.Tools;

public static class CSVSerializer
{
    public static string SerializeObject<T>(T obj)
    {
        StringBuilder sb = new();
        var properties = typeof(T).GetProperties().Where(p => p.GetCustomAttribute<WahAttribute>() is null);

        foreach (var prop in properties)
        {
            sb.Append(SerializeProperty(prop.GetValue(obj)) + ",");
        }

        if (properties.Any())
            sb.Remove(sb.Length - 1, 1);

        return sb.ToString();
    }

    public static string SerializeCollection<T>(IEnumerable<T> list)
    {
        StringBuilder sb = new();
        sb.AppendLine(GetTypeHeader<T>());
        foreach (var elem in list)
        {
            if (elem is not null)
                sb.AppendLine(SerializeObject(elem));
        }

        return sb.ToString();
    }

    static string GetTypeHeader<T>()
    {
        return string.Join(",", typeof(T).GetProperties()
            .Where(p => p.GetCustomAttribute<WahAttribute>() is null)
            .Select(p => p.Name)
        );
    }

    static string SerializeProperty(object? obj)
    {
        StringBuilder sb = new();
        
        if (obj is null)
        {
            return "null";
        }
        else if (obj.GetType() == typeof(string))
        {
            return (string)obj;
        }
        else if (obj.GetType().GetInterface(nameof(IEnumerable<object>)) is not null)
        {
            sb.Append('[');
            var collection = (IEnumerable<object>)obj;
            foreach (var i in collection)
                sb.Append(SerializeProperty(i) + '|');
            
            if (collection.Any())
                sb.Remove(sb.Length - 1, 1);
            sb.Append(']');
            return sb.ToString();
        }
        else if (obj.GetType().IsEnum)
        {
            return ((int)obj).ToString();
        }
        else if (obj.GetType().IsValueType)
        {
            var toStr = obj.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == nameof(object.ToString) && m.GetParameters().Length == 0);
            
            if (toStr is not null && toStr.DeclaringType == obj.GetType())
            {
                var ret_str = toStr.Invoke(obj, []) ?? throw new MethodAccessException("Somehow the object's ToString method returned null???");
                return (string)ret_str;
            }
            else
                throw new NotImplementedException($"Struct without a ToString method, {obj.GetType()}");
        }
        else if (obj.GetType().IsClass)
        {
            if (obj.GetType().GetInterface(nameof(ISerializeable)) is not null)
            {
                return ((ISerializeable)obj).Serialize();
            }
            else if (obj.GetType().GetProperties().Any(p => p.GetCustomAttribute<KiAttribute>() is not null))
            {
                sb.Append('<');
                var key_props = obj.GetType().GetProperties().Where(p => p.GetCustomAttribute<KiAttribute>() is not null);
                sb.AppendJoin('|', key_props.Select(k => k.Name + "=" + SerializeProperty(k.GetValue(obj))));
                sb.Append('>');
                return sb.ToString();
            }
            else
            {
                throw new NotImplementedException($"Found a class without a Key or a serialize function, {obj.GetType()}");
            }
        }

        return sb.ToString();
    }

    public static List<T> DeserializeCollection<T>(string input)
    {
        List<T> ret = [];
        
        var lines = input.Split('\n');
        var stringProps = lines[0].Split(',');
        if (string.IsNullOrEmpty(lines[0])) return []; 

        PropertyInfo[] properties = new PropertyInfo[stringProps.Length];

        for (int i = 0; i < stringProps.Length; i++)
        {
            properties[i] = typeof(T).GetProperties().FirstOrDefault(p => p.Name == stringProps[i]) ?? throw new NoNullAllowedException($"Cant read property {stringProps[i]}");
        } 

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrEmpty(lines[i])) continue;
            
            ret.Add(DeserializeObject<T>(lines[i], properties));
        }

        return ret;
    }

    public static T DeserializeObject<T>(string serialized, PropertyInfo[] propertyOrder)
    {
        T ret = (T)RuntimeHelpers.GetUninitializedObject(typeof(T));
        
        var values = serialized.Split(',');
        if (values.Length != propertyOrder.Length)
            throw new ArgumentException("CSV line length missmatch");
        
        for (int i = 0; i < values.Length; i++)
        {
            propertyOrder[i].SetValue(ret, DeserializeProperty(values[i], propertyOrder[i]));
        }

        return ret;
    }

    public static object? DeserializeProperty(string serialized, PropertyInfo info)
    {
        return DeserializeValue(serialized, info.PropertyType);
    }

    public static object? DeserializeValue(string serialized, Type target)
    {
        if (string.IsNullOrEmpty(serialized) || serialized == "null")
        {
            return null;
        }

        var baseType = Nullable.GetUnderlyingType(target) ?? target;
        
        if (baseType == typeof(string))
        {
            return serialized;
        }
        else if (baseType.IsEnum)
        {
            return Enum.ToObject(baseType, Convert.ToInt32(serialized));
        }
        else if (baseType.IsValueType)
        {
            return Convert.ChangeType(serialized, baseType);
        }
        else if (baseType.GetInterface(nameof(ICollection<object>)) is not null)
        {
            ICollection<object?> ret = [];
            serialized = serialized.Trim('[', ']');
            var elems = serialized.Split('|');
            var targetType = baseType.GetInterface(nameof(ICollection<object>))!.GetGenericArguments()[0] 
                ?? throw new ArgumentException("Generic parameter cannot be null");
            
            foreach (var e in elems)
            {
                ret.Add(DeserializeValue(e, targetType));
            }

            return ret;
        }
        else if (baseType.IsClass)
        {
            var keys = baseType.GetProperties().Where(p => p.GetCustomAttribute<KiAttribute>() is not null);
            if (!keys.Any())
                throw new KeyNotFoundException($"Cant find the key on type {baseType}");
            
            serialized = serialized.Trim('<', '>');
            var keyComponents = serialized.Split('|');

            var retObj = RuntimeHelpers.GetUninitializedObject(baseType);

            foreach (var comp in keyComponents)
            {
                var kvp = comp.Split('=');
                var prop = baseType.GetProperty(kvp[0]) ?? throw new KeyNotFoundException($"Cant find property {kvp[0]} on {baseType}");

                prop.SetValue(retObj, DeserializeProperty(kvp[1], prop));
            }

            return retObj;
        }
        return null;
    }
}