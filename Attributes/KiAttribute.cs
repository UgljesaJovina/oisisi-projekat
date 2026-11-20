namespace oisp_console.Attributes;

[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class KiAttribute(int order = 0) : Attribute
{
    public int Order { get; set; } = order;
}