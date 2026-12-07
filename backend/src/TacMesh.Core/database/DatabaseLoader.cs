using TacMesh.Core.assets.graph;
using TacMesh.Core.assets.node.packet;
using TacMesh.Core.assets.node.packet.buffer;
using TacMesh.Core.interfaces;
using TacMesh.Core.interfaces.clock_interfaces;
using TacMesh.Core.packet;

namespace TacMesh.Core.database
{
    /// <summary>
    /// Database Loader class to load all of the database data
    /// from the disk into the node's RAM at the application startup
    /// </summary>
    public class DatabaseLoader
    {
        private readonly NodeDatabase _db;
        private readonly string _nodeId; // the source node's identifier
        private readonly IByteSerializer<DataPacket> _packetSerializer; // Packet serializer to load pending messages
        private readonly IClock _systemClock; // System clock to determine expired pending messages
        private readonly PacketBuffer _packetBuffer;
        private readonly NetworkTopology _networkTopology;
        private readonly SenderCounter _senderCounter;

        // constructor
        public DatabaseLoader(NodeDatabase db, string nodeId, IByteSerializer<DataPacket> packetSerializer, IClock systemClock, PacketBuffer packetBuffer, NetworkTopology networkTopology, SenderCounter senderCounter)
        {
            _db = db;
            _nodeId = nodeId;
            _packetSerializer = packetSerializer;
            _systemClock = systemClock;
            _packetBuffer = packetBuffer;
            _networkTopology = networkTopology;
            _senderCounter = senderCounter;
        }


        /// <summary>
        /// Reads all of the saved data from the Node Database and 
        /// loads it into memory
        /// </summary>
        public void Load()
        {
            // implementation will come later...
            //
            //List<ForwardedMessageRecord> forwardedMessages = db.ReadForwardedMessages();
            //List<WoundedEventRecord> woundedEvents = db.ReadWoundedEvents();

            LoadPendingMessages();
            //LoadForwardedMessages(); // implementation will come later
            LoadLocations();
            //LoadWoundedEvents(); // implementation will come later
            LoadSecurityStates();
        }

        // --- Seperate private loader helpers ---

        private void LoadPendingMessages()
        {
            List<PendingMessageRecord> pendingMessages = _db.ReadPendingMessages();

            foreach (PendingMessageRecord pendingMsg in pendingMessages)
            {                
                DateTime now = _systemClock.GetTime();
                DateTime created = pendingMsg.Created_ms;

                DateTime expirationTime = created.AddMilliseconds(pendingMsg.Ttl);

                // determine if packet expired. if not, add to buffer
                // otherwise skip it
                //
                if (now < expirationTime)
                {
                    // re-create the pending packet object and add to the buffer
                    //                
                    DataPacket packet = _packetSerializer.Deserialize(pendingMsg.Raw_packet);

                    _packetBuffer.LoadIntoMemory(packet, expirationTime); // load packet into the buffer memory
                }
                else
                {
                    // delete expired pending message from the database
                    _db.DeletePendingMessage(pendingMsg.Message_id);
                }
            }
        }

        private void LoadLocations()
        {
            List<LocationRecord> locationRecords = _db.ReadLocations();

            foreach (LocationRecord locationRecord in locationRecords)
            {
                // re-create node's location object and add to the topology
                //
                Location nodeLocation = new Location(locationRecord.Location_x, locationRecord.Location_y);
                _networkTopology.LoadLocation(locationRecord.Source_id, nodeLocation);
            }
        }

        private void LoadSecurityStates()
        {
            List<SecurityStateRecord> securityStates = _db.ReadSecurityState();

            // find the specific node's record
            //
            SecurityStateRecord? nodeSecurityRecord = securityStates.Find(record => record.Node_id.Equals(_nodeId));

            if (nodeSecurityRecord == null) return; // no saved record yet

            // load up to date counter from database into memory
            //
            _senderCounter.LoadCounter(nodeSecurityRecord.Sender_counter);
        }
    }
}
