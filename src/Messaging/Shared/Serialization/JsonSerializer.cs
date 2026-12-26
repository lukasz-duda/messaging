using System.Text;

namespace Messaging.Shared.Serialization;

public class JsonSerializer : ISerializer
{
    public TObject? Deserialize<TObject>(byte[] objectBytes)
    {
        string json = Encoding.UTF8.GetString(objectBytes);
        return System.Text.Json.JsonSerializer.Deserialize<TObject>(json, System.Text.Json.JsonSerializerOptions.Web);
    }
}