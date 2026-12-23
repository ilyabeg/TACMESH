using TacMesh.Builder.database;
using TacMesh.Builder.handlers;
using TacMesh.Builder.interfaces;

namespace TacMesh.Builder.photino_ipc;

/// <summary>
/// Handler class to handle ipc messages sent from the ui.
/// </summary>
public class IpcHandler
{
    // --- dependencies --- 

    /// <summary>
    /// handlers dictionary which holds concrete IHandler classes
    /// to handle different types of ipc commands sent from the ui
    /// </summary>
    private readonly Dictionary<IpcCommand, IHandler> _handlers;

    // IPC message serializer for the provided IPC messages
    private readonly IpcMessageSerializer _serializer;

    // Builder database to save data on disk
    private readonly PackageBuilderDatabase _database;

    // constructor
    public IpcHandler(PackageBuilderDatabase database)
    {
        _database = database;
        _serializer = new IpcMessageSerializer();

        _handlers = new Dictionary<IpcCommand, IHandler>()
        {
            [IpcCommand.GetPkgVersion] = new PkgVersionHandler(),
            [IpcCommand.CalculateViewshed] = new ViewshedHandler(),
            [IpcCommand.SignPkg] = new SignHandler(_database),
            [IpcCommand.IssueUserKeys] = new KeyHandler(_database),
        };
    }

    /// <summary>
    /// Handles any IPC message and returns a Response IPC message
    /// </summary>
    /// <param name="message">The Request IPC message</param>
    /// <returns>The Response IPC message</returns>
    public string Handle(string message)
    {
        // deserialize the provided ipc message
        IpcMessage request = _serializer.Deserialize(message);

        // try get the corrisponding handler for the command
        //
        _handlers.TryGetValue(request.Command, out IHandler? handler);
        if (handler == null)
            throw new Exception("[IPC Handler] Error! Unkown command provided.");

        // handle the command
        IpcMessage response = handler.Handle(request.Payload);

        return _serializer.Serialize(response); // return the response json string
    }
}
