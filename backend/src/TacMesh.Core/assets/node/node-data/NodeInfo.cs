using System.Text.Json.Serialization;
using TacMesh.Core.assets.mission_package;

namespace TacMesh.Core.assets.node
{
    /// <summary>
    /// define a class to hold the engine process node's imutable information, such as 
    /// the node id or the role, which are defines before starting the scenario mission.
    /// </summary>
    public class NodeInfo
    {
        [JsonInclude]
        public string NodeId { get; private set; }
        [JsonInclude]
        public UserRole Role { get; private set; }

        // empty constructor for json deserialization
        public NodeInfo() { }
        public NodeInfo(string nodeId, UserRole role)
        {
            NodeId = nodeId;
            Role = role;
        }
    }
}
