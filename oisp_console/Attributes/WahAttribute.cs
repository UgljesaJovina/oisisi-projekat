namespace oisp_console.Attributes;

// dont serialize this field
[AttributeUsage(AttributeTargets.Property)]
public class WahAttribute : Attribute
{  }