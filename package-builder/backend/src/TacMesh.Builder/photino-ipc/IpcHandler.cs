using System.Collections.Concurrent;
using Photino.NET;
using TacMesh.Builder.database;
using TacMesh.Builder.handlers;
using TacMesh.Builder.interfaces;
using TacMesh.Core.assets.mission_package;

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

    /// <summary>
    /// Digital Elevation Model request listener for ui DEM file request listening
    /// </summary>
    private readonly DemRequestListener _demRequestListener;

    // constructor
    public IpcHandler(PackageBuilderDatabase database, PhotinoWindow window)
    {
        _serializer = new IpcMessageSerializer();

        // create the DEM request listener
        //
        _demRequestListener = new DemRequestListener();
        _demRequestListener.Start();

        // inject the listener url into the DemFileHandler
        // and attach event handler
        //
        DemFileHandler demFileHandler = new DemFileHandler(
            window, _demRequestListener.Url
        );
        demFileHandler.OnFileSelect += _demRequestListener.SaveFilePath;

        // create issued keys dict for KeyHandler & ExportHandler
        //
        ConcurrentDictionary<string, PrivateUserKeys> issuedKeys = new();

        _handlers = new Dictionary<IpcCommand, IHandler>()
        {
            [IpcCommand.GetPkgVersion] = new PkgVersionHandler(),
            [IpcCommand.CalculateViewshed] = new ViewshedHandler(),
            [IpcCommand.SignPkg] = new SignHandler(),
            [IpcCommand.IssueUserKeys] = new KeyHandler(issuedKeys),
            [IpcCommand.ExportPkg] = new ExportHandler(database, window, issuedKeys),
            [IpcCommand.SelectDemFile] = demFileHandler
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
