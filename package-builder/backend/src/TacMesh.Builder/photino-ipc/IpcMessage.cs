using System.Text.Json.Nodes;

namespace TacMesh.Builder.photino_ipc;

/// <summary>
/// IPC messages types definitions
/// </summary>
public enum IpcType
{
    Request, Response
}

/// <summary>
/// IPC messages commands definitions
/// </summary>
public enum IpcCommand
{
    GetPkgVersion,
    CalculateViewshed,
    SignPkg,
    IssueUserKeys,
    ExportPkg,
    SelectDemFile
}

/// <summary>
/// definition of a Photino IPC message
/// </summary>
public class IpcMessage
{
    public IpcType Type { get; private set; }
    public IpcCommand Command { get; private set; }
    public JsonObject? Payload { get; private set; }

    // constructor
    public IpcMessage(IpcType type, IpcCommand command, JsonObject? payload)
    {
        Type = type;
        Command = command;
        Payload = payload;
    }
}
