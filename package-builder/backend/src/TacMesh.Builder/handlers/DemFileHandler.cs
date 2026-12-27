using System.Text.Json.Nodes;
using Photino.NET;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;

namespace TacMesh.Builder.handlers;

public class DemFileHandler : IHandler
{
    // photino window to open user select file dialog
    private readonly PhotinoWindow _window;

    // dem file request listener url to supply the ui with it
    private readonly string _listenerUrl;

    /// <summary>
    /// public file selected event for the Digital Elevation Model
    /// </summary>
    public event EventHandler<string>? OnFileSelect;

    // constructor
    public DemFileHandler(PhotinoWindow window, string listenerUrl)
    {
        _window = window;
        _listenerUrl = listenerUrl;
    }

    /// <summary>
    /// Handles the selection of the Digital Elevation Model file 
    /// </summary>
    /// <param name="payload">The provided IPC message payload</param>
    /// <returns>
    /// The file path for the DEM file on the computer
    /// </returns>
    public IpcMessage Handle(JsonObject? payload)
    {
        // show user a file select diaglog to 
        // select the dt2 file
        //
        string[]? files = null;
        _window.Invoke(() =>
        {
            files = _window.ShowOpenFile(
                title: "Select DTED2 File",
                multiSelect: false,
                filters: [("DTED2 Elevation", ["dt2"])]
            );
        });

        // check selected file 
        //
        string? filePath = files?.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(filePath))
            return new IpcMessage(IpcType.Response, IpcCommand.SelectDemFile, null);

        OnFileSelect?.Invoke(this, filePath); // invoke file selected event

        IpcMessage response = new IpcMessage(
            IpcType.Response,
            IpcCommand.SelectDemFile,
            new JsonObject()
            {
                ["filePath"] = filePath,
                ["listenerUrl"] = _listenerUrl
            }
        );
        return response;
    }
}
