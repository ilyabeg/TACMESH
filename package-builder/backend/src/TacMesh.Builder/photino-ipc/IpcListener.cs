using Photino.NET;

namespace TacMesh.Builder.photino_ipc;

public class IpcListener
{
    // dependencies
    private readonly PhotinoWindow _window;
    private readonly IpcHandler _ipcHandler;

    // constructor
    public IpcListener(PhotinoWindow window, IpcHandler ipcHandler)
    {
        // save window object instance and register message
        // received handler
        // 
        _window = window;
        _window.RegisterWebMessageReceivedHandler(OnIpcMessageReceived);

        _ipcHandler = ipcHandler;
    }

    /// <summary>
    /// Photino IPC messgae handler method.
    /// </summary>
    /// <param name="sender">the message sender object</param>
    /// <param name="message">the received ip message</param>
    public void OnIpcMessageReceived(object? sender, string message)
    {
        // to do ...
    }
}
