namespace Messaging.Shared.Serialization;

public interface ISerializer
{
    TObject? Deserialize<TObject>(byte[] objectBytes);
}