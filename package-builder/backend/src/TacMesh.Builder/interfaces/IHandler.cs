using System.Text.Json.Nodes;
using TacMesh.Builder.photino_ipc;

namespace TacMesh.Builder.interfaces;

/// <summary>
/// Handler interface to handle different  
/// types of IPC message commands
/// </summary>
public interface IHandler
{
    IpcMessage Handle(JsonObject? payload);
}
