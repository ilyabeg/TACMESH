using System.Text.Json.Nodes;
using Photino.NET;
using TacMesh.Builder.interfaces;
using TacMesh.Builder.photino_ipc;

namespace TacMesh.Builder.handlers;

public class DemFileHandler : IHandler
{
    // photino window to open user select file dialog
    private readonly PhotinoWindow _window;

    // constructor
    public DemFileHandler(PhotinoWindow window)
    {
        _window = window;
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

        // pull the file bytes as a string
        //
        string fileBytes = Convert.ToBase64String(File.ReadAllBytes(filePath));

        IpcMessage response = new IpcMessage(
            IpcType.Response,
            IpcCommand.SelectDemFile,
            new JsonObject()
            {
                ["filePath"] = filePath,
                ["fileBytes"] = fileBytes
            }
        );
        return response;
    }
}
