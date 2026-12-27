using Photino.NET;
using TacMesh.Builder.database;
using TacMesh.Builder.photino_ipc;

namespace TacMesh.Builder
{
    internal class Program
    {
        /// <summary>
        /// Global Mission Package version constant
        /// </summary>
        internal const double MissionPackageVersion = 1.0;

        [STAThread] // Required by Photino.NET (WebView2) on Windows
        static void Main(string[] args)
        {
            // ui is loaded using 2 different modes: dev mode
            // and production mode. on prod mode window must 
            // load wwwroot/index.html
            //
            bool isDev = args.Contains("--dev");

            // create the browser window instance
            //
            PhotinoWindow window = new PhotinoWindow()
                .SetTitle("TACMESH Mission Package Builder")
                .SetUseOsDefaultSize(true)
                .SetDevToolsEnabled(isDev)
                .Center();

            // create IpcListener, IpcHandler & the Builder's database
            //
            PackageBuilderDatabase database = new PackageBuilderDatabase(databaseName: "builderDB");
            IpcListener ipcListener = new IpcListener(window, new IpcHandler(database, window));

            if (isDev)
            {
                // if on dev mode, loads localhost window
                window.Load(new Uri("http://localhost:5173"));
            }
            else
            {
                // disable console logging when in production mode
                // to not waste time on console outputs
                //
                window.SetLogVerbosity(0);

                // loads from <output-dir>/wwwroot/index.html
                window.Load("wwwroot/index.html");
            }

            window.WaitForClose(); // block main thread here until ui window closes
        }
    }
}