using System.Diagnostics;
using System.Text.Json;
using TacMesh.Core.assets.graph;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.assets.node;

namespace TacMesh.Launcher.processes
{
    /// <summary>
    /// Engine creator class
    /// </summary>
    public class ProcessCreator
    {
        // get the full path of the engine exe
        private static readonly string _baseDir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string _enginePath = Path.GetFullPath(Path.Combine(_baseDir, @"..\..\..\..\TacMesh.Engine\bin\Debug\net10.0\TacMesh.Engine.exe"));


        // generate N engines
        public static Dictionary<string, Process> CreateEngines(List<ForceUser> usersList, string packagePath, ScenarioParams scenarioParams)
        {
            Dictionary<string, Process> engines = new();

            foreach (ForceUser user in usersList)
            {
                string currentId = user.Id;

                // create a default permitted nodes list containing all
                // of the node id's except this current node
                //
                List<string> permittedNodes = CreateDefaultPermitted(currentId, usersList);

                string userKeysPath = GetUserKeysPath(currentId, packagePath); // get the user keys file path

                // init engine process with the start info
                //
                Process engine = CreateNewEngineInstance(user, permittedNodes, packagePath, userKeysPath, scenarioParams);
                engines.Add(currentId, engine);
            }
            return engines;
        }

        private static List<string> CreateDefaultPermitted(string currentId, List<ForceUser> usersList)
        {
            List<string> allNodeIds = usersList
                .FindAll(user => user.Id != currentId)
                .Select(user => user.Id)
                .ToList();
            return allNodeIds;
        }

        private static string GetUserKeysPath(string userId, string packagePath)
        {
            string zipDirectory = Path.GetDirectoryName(packagePath) ?? "";
            string pkgName = Path.GetFileNameWithoutExtension(packagePath);
            string keysDirectory = Path.Combine(zipDirectory, $"{pkgName}-keys");
            return Path.GetFullPath(Path.Combine(keysDirectory, $"{userId}.bin"));
        }

        // single Process generator
        public static Process CreateNewEngineInstance(ForceUser user, List<string> permittedNodes, string packagePath, string userKeysPath, ScenarioParams scenarioParams)
        {
            // init start info

            // temporarly create node info with same node role for everyone
            NodeInfo nodeInfo = new NodeInfo(user.Id, user.Role);
            string nodeInfoJson = JsonSerializer.Serialize(nodeInfo);

            // if node dies and restarted, the default configs are initiated with it again
            //
            NodeConfigs configs = CreateNodeConfigs(scenarioParams, permittedNodes);
            string configsJson = JsonSerializer.Serialize(configs);

            // pass in arguments
            ProcessStartInfo start_info = InitStartInfo(_enginePath, [nodeInfoJson, configsJson, packagePath, userKeysPath]);

            // init engine process with the start info
            return new Process() { StartInfo = start_info };
        }

        private static NodeConfigs CreateNodeConfigs(ScenarioParams scenarioParams, List<string> permittedNodes)
        {
            return new NodeConfigs(
                speed: NodeConfigs.MIN_SPEED,
                location: new Location(NodeConfigs.DEFAULT_LOCATION_X, NodeConfigs.DEFAULT_LOCATION_Y),
                linkRange: scenarioParams.MaxRadioRange,
                permitted: permittedNodes,
                waypoints: new Queue<Location>()
            );
        }

        private static ProcessStartInfo InitStartInfo(string filename, string[] args)
        {
            return new ProcessStartInfo(filename, args)
            {
                UseShellExecute = false,
                WorkingDirectory = Path.GetDirectoryName(filename),
                RedirectStandardOutput = true, // redirect output stream to the launcher process
                RedirectStandardInput = true, // redirect input stream to the launcher process
                CreateNoWindow = false,
                StandardOutputEncoding = System.Text.Encoding.UTF8
            };
        }
    }
}
