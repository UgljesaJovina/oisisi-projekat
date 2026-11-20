using System.Diagnostics.CodeAnalysis;

namespace oisp_console.Models.Keys;

public readonly struct ModelKey(object[]? keyComponents) : IEquatable<ModelKey>
{
    public readonly object[]? components = keyComponents;

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj == null) return false;

        if (obj.GetType() == typeof(ModelKey))
            return Equals(obj);
        
        return false;
    }

    public bool Equals(ModelKey other)
    {
        object[] components = this.components ?? [];
        object[] otherComponents = other.components ?? [];

        if (components.Length != otherComponents.Length)
            return false;
        
        for (int i = 0; i < components.Length; i++)
        {
            if (components[i] is null && otherComponents[i] is null)
                continue;
            else if (!components[i].Equals(otherComponents[i]))
                return false;
        }

        return true;
    }
}