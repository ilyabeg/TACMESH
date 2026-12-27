using System.Net;
using System.Net.Sockets;

namespace TacMesh.Builder.photino_ipc;

/// <summary>
/// To avoid sending the Digital Elevation Model bytes through
/// the IPC messages using Base64 encoding, this listener class
/// sends them over the localhoast address using an HttpListener
/// </summary>
public class DemRequestListener
{
    private readonly HttpListener _listener;
    private string? _filePath = null;

    public string Url { get; private set; }

    // constructor
    public DemRequestListener()
    {
        // create the http listener and set prefix
        //
        _listener = new HttpListener();

        // create and add listener prefix 
        //
        Url = CreatePrefx();
        _listener.Prefixes.Add(Url);
    }

    // save the file path to the dem file select event
    public void SaveFilePath(object? sender, string filePath) => _filePath = filePath;

    /// <summary>
    /// Creates a listening prefix for the http listener using 
    /// a temporary Socket object to obtain a free port on the 
    /// OS to let the listener bind to it
    /// </summary>
    /// <returns></returns>
    private string CreatePrefx()
    {
        // create a socket and bind it to any free port
        //
        using Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(new IPEndPoint(IPAddress.Loopback, port: 0));

        // get the port number which the socket was bound to
        //
        IPEndPoint socketEP = (IPEndPoint)socket.LocalEndPoint!;
        int port = socketEP.Port;

        // close the socket and return the http 
        // listener prefix with the free port
        //
        socket.Close();
        return $"http://localhost:{port}/";
    }

    /// <summary>
    /// Starts the Digital Elevation Model bytes request listener
    /// </summary>
    public void Start()
    {
        StartListener();
        Task.Run(() =>
        {
            while (true)
            {
                HttpListenerContext? context = null;
                try
                {
                    // get the listener context whenever a request arrives
                    //
                    context = _listener.GetContext();

                    // allow cross-origin fetch() from the ui (different port than this listener)
                    // and mark the response as raw binary file bytes rather than text/JSON
                    //
                    context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                    context.Response.ContentType = "application/octet-stream";

                    if (_filePath == null)
                        throw new Exception(message: "No selected file path found.");

                    byte[] bytes = File.ReadAllBytes(_filePath); // read dted bytes

                    // get the response output stream and 
                    // copy all the dted bytes into it                    
                    //
                    using Stream responseStream = context.Response.OutputStream;
                    responseStream.Write(bytes);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"[DemRequestListener] Error! Due to: \"{e.Message}\"");
                }
                finally
                {
                    context?.Response.Close(); // close response after handling request
                }
            }
        });
    }

    /// <summary>
    /// Small helper to ensure listener starts even if a process 
    /// "stole" the listener port at the moment he starts.
    /// </summary>
    private void StartListener()
    {
        int tries = 0;
        while (tries < 10)
        {
            // if succeeded, breaks out of the loop
            try
            {
                _listener.Start(); // start http listener
                return;
            }
            // if failed, tries 10 times or successful
            catch
            {
                // clear previous url and get a new port
                //
                _listener.Prefixes.Clear();
                Url = CreatePrefx();

                _listener.Prefixes.Add(Url);
                tries++;
            }
        }
        throw new Exception("[DemRequestListener] Failed to start listener.");
    }
}
