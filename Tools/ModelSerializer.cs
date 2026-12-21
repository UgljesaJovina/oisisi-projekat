using System.Collections;
using System.Reflection;
using System.Text;
using oisp_console.Attributes;
using oisp_console.Interfaces;

namespace oisp_console.Tools;

public static class ModelSerializer
{
    public static string Serialize(object? obj, int indentationLevel = 0, bool shouldIndent = true)
    {
        if (obj is null) return "null";
        
        var properties = obj.GetType().GetProperties();
        StringBuilder sb = new(new string('\t', indentationLevel) + "{\n");

        foreach (var p in properties)
        {
            if (p.GetCustomAttribute<WahAttribute>() is not null)
                continue;
            
            sb.Append(new string('\t', indentationLevel + 1));
            sb.Append(p.Name + ":");
            sb.Append(SerializeProperty(p.GetValue(obj), indentationLevel + 1));
            sb.Append(",\n");
        }
        sb.Remove(sb.Length - 2, 2);
        sb.Append("\n" + new string('\t', indentationLevel) + "}");

        return sb.ToString();
    }

    public static string SerializeProperty(object? obj, int indentationLevel = 0)
    {
        StringBuilder sb = new();
        if (obj is null)
        {
            return "null";
        }
        else if (obj.GetType() == typeof(string))
        {
            return obj.ToString()!;
        }
        else if (obj.GetType().GetInterface(nameof(IEnumerable)) is not null)
        {
            sb.Append("[\n");
            sb.Append(new string('\t', indentationLevel + 1));
            var collection = (IEnumerable)obj;
            foreach (var i in collection)
                sb.Append(SerializeProperty(i, indentationLevel) + ',');
            sb.Remove(sb.Length - 1, 1);
            sb.Append("\n" + new string('\t', indentationLevel) + "]");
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
                return Serialize(obj, indentationLevel + 1);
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
                sb.AppendJoin(',', key_props.Select(k => k.Name + "=" + SerializeProperty(k.GetValue(obj))));
                sb.Append('>');
                return sb.ToString();
            }
            else
            {
                return Serialize(obj, indentationLevel + 1, false);
            }
        }
        else
        {
            throw new NotSupportedException($"The field cannot be handled!");
        }
    }
}