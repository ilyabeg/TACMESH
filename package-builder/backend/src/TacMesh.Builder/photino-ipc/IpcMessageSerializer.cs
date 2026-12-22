using System.Text.Json;
using System.Text.Json.Serialization;
using TacMesh.Core.interfaces.serializers;

namespace TacMesh.Builder.photino_ipc;

/// <summary>
/// IPC message serializer used to serialize/deserialize 
/// Ipc messages to a json string fit for Inter Process 
/// Communication in the Mission Package Builder app
/// </summary>
public class IpcMessageSerializer : ISerializer<string, IpcMessage>
{
    // json serializing options to ensure the 
    // json string is in camelCase
    // 
    JsonSerializerOptions _options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    /// <summary>
    /// Serializes the provided IPC message into it's json string
    /// </summary>
    /// <param name="input">The provided IPC message to serialize</param>
    /// <returns>The serialized IPC message as a json string</returns>
    public string Serialize(IpcMessage input) => JsonSerializer.Serialize(input, _options);

    /// <summary>
    /// Deserializes the provided json string into it's IPC message object
    /// </summary>
    /// <param name="input">The provided json IPC string deserialize</param>
    /// <returns>The deserialized json string as an IPC message object</returns>
    public IpcMessage Deserialize(string input) => JsonSerializer.Deserialize<IpcMessage>(input, _options)
        ?? throw new JsonException("[IPC Message Serializer] Failed to deserialize the IPC json string!");
}
