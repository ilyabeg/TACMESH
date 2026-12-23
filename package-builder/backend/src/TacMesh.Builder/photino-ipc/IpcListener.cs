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
        _ipcHandler = ipcHandler; // set handler for ipc messages

        // save window object instance and register message
        // received handler
        // 
        _window = window;
        _window.RegisterWebMessageReceivedHandler(OnIpcMessageReceived);
    }

    /// <summary>
    /// Photino IPC messgae handler method.
    /// </summary>
    /// <param name="sender">the message sender object</param>
    /// <param name="message">the received ip message</param>
    public void OnIpcMessageReceived(object? sender, string message)
    {
        Task.Run(() =>
        {
            try
            {
                // let the ipc handler handle the message 
                // and send the response to ui
                //
                string response = _ipcHandler.Handle(message);
                _window.SendWebMessage(response);
            }
            catch (Exception e)
            {
                Console.WriteLine($"[IPC Listener] Caught error while receiving an IPC message due to:\"{e.Message}\"");
            }
        });
    }
}
