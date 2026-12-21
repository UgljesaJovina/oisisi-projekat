namespace oisp_console.Attributes;


[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ChoAttribute(string originalFieldName) : Attribute
{
    public string OriginalFieldName { get; set; } = originalFieldName;
}