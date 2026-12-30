using TacMesh.Core.assets.node.packet;
using TacMesh.Core.assets.node.packet.buffer;
using TacMesh.Core.packet;

namespace TacMesh.Core.assets.routing.epidemic
{
    /// <summary>
    /// Handler class to handle Epidemic rouing protocol routing exchange messages
    /// </summary>
    public class EpidemicExchangeHandler
    {
        // dependencies
        private readonly PacketBuffer _packetBuffer;
        private readonly PacketSender _packetSender;
        private readonly PacketCreator _packetCreator;

        // constructor
        public EpidemicExchangeHandler(PacketBuffer packetBuffer, PacketSender packetSender, PacketCreator packetCreator)
        {
            _packetBuffer = packetBuffer;
            _packetSender = packetSender;
            _packetCreator = packetCreator;
        }

        // --- Vector dispatch logic ---

        /// <summary>
        /// Summary Vector dispatcher to a specified neighbor
        /// </summary>
        /// <param name="neighbor">The neigbor identifier</param>
        public void DispatchVector(string neighbor)
        {
            BloomFilter filter = new BloomFilter(); // create new bloom filter

            // add each packet id to the filter
            //
            foreach (DataPacket packet in _packetBuffer.GetCurrentPackets())
            {
                filter.Add(packet.PacketHeader.MsgID);
            }

            byte[] sumVectorBytes = filter.ComputeFilter(); // get the filter bytes

            // build the sum vector packet and send to the neighbor
            //
            DataPacket vectorExchange = _packetCreator.CreateRoutingExchange(neighbor, sumVectorBytes);
            _packetSender.SendPacket(vectorExchange);
        }

        // --- Pairwise exchange processing ---

        /// <summary>
        /// Vector exchange processor to handle incoming Summary vector exchanges
        /// </summary>
        /// <param name="remoteNeighbor">The remote neighbor's id</param>
        /// <param name="vectorBytes">The received payload bytes</param>
        public void ProcessVectorExchange(string remoteNeighbor, byte[] vectorBytes)
        {
            // build filter from received filter bytes
            //
            BloomFilter receivedFilter = new BloomFilter(vectorBytes);

            // check if packet is missing from remote neighbors
            // summary vector
            //
            foreach (DataPacket packet in _packetBuffer.GetCurrentPackets())
            {
                // send the missing packet to the remote neighbor
                //
                if (!receivedFilter.Contains(packet.PacketHeader.MsgID))
                {
                    _packetSender.ExecuteSend(packet, remoteNeighbor);
                }
            }
        }
    }
}
