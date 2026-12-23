using System.Text.Json.Nodes;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;

namespace TacMesh.Builder.handlers;

/// <summary>
/// Concrete handler class to handle viewshed 
/// calculations for hostile points
/// </summary>
public class ViewshedHandler : IHandler
{
    // constructor
    public ViewshedHandler() { }

    /// <summary>
    /// Handles providing the hostile point viewshed calculation result
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>The provided hostile point's viewshed</returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        // to do ... Will come in future task (TM-105)

        return new IpcMessage(IpcType.Response, IpcCommand.CalculateViewshed, null); // temporary
    }
}
