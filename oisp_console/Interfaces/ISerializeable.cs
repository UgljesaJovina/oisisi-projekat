namespace oisp_console.Interfaces;

public interface ISerializeable
{
    public string Serialize();
    public T Deserialize<T>();
}