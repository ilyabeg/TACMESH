using System.Diagnostics;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.assets.mission_package;
using TacMesh.Launcher.commands;
using TacMesh.Launcher.processes;
using TacMesh.Launcher.startup;

namespace TacMesh.Launcher
{
    public class Program
    {
        // Ctrl+c event handler
        public static event ConsoleCancelEventHandler? CancelKeyPress;

        static void Main(string[] args)
        {
            // color output for better visibility
            Console.ForegroundColor = ConsoleColor.Green;
            // set the output encoding to UTF-8 encoding
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // reject execution without arguments
            if (args.Length < 1)
                throw new ArgumentException("[LAUNCHER] Error: Expected Mission Package as an Argument.");
            Console.WriteLine("[LAUNCHER] Launching Engine Processes...");

            // pull mission package file path and load mission package
            string packagePath = Path.GetFullPath(args[0]);
            MissionPackageLoader packageLoader = new MissionPackageLoader(new EcdsaDigitalSigner());
            MissionPackage missionPackage = packageLoader.LoadAndVerify(packagePath);

            // inject engines created
            Dictionary<string, Process> engines = ProcessCreator.CreateEngines(missionPackage.Users, packagePath, missionPackage.ScenarioParams!);
            EngineManager engineManager = new EngineManager(engines);
            engineManager.StartEngines();

            // inject engine manager
            CommandParser commandParser = new(engineManager);

            // kill processes when Ctrl+C is pressed
            Console.CancelKeyPress += (s, e) => myHandler(s, e);
            Console.WriteLine("[LAUNCHER] Press Ctrl+C to end.\n");
            commandParser.StartParsing();

            // shutdown on Ctrl+C because it breaks the main thread out of the command parse loop
            engineManager.Shutdown();
        }

        // don't kill main process if Ctrl+C was pressed just yet
        static void myHandler(object sender, ConsoleCancelEventArgs args)
        {
            // ConsoleCancelEventArgs.Cancel = true
            // The value of the Cancel property indicates whether the current
            // process should resume when the event handler concludes
            args.Cancel = true;
        }
    }
}
