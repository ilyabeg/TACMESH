using System.Text.Json.Nodes;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;

namespace TacMesh.Builder.handlers;

/// <summary>
/// Concrete handler for handling Mission Package version providing
/// </summary>
public class PkgVersionHandler : IHandler
{
    /// <summary>
    /// Handles providing the Mission Package version
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>The Mission Package version</returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        IpcMessage response = new IpcMessage(
            IpcType.Response,
            IpcCommand.GetPkgVersion,
            new JsonObject()
            {
                // creates a json field names "version" with 
                // the corrisponding value
                //
                ["version"] = Program.MissionPackageVersion
            }
        );
        return response;
    }
}
