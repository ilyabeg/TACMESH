using System.Text.Json.Nodes;

namespace TacMesh.Builder.photino_ipc;

/// <summary>
/// definition of a Photino IPC message
/// </summary>
public class IpcMessage
{
    public string Type { get; private set; } = "";
    public string Command { get; private set; } = "";
    public JsonObject Payload { get; private set; } = [];
}
