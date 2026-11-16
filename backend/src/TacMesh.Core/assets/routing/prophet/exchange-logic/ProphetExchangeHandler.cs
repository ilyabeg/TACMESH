using System.Collections.Concurrent;
using TacMesh.Core.assets.clocks;
using TacMesh.Core.assets.node.packet;
using TacMesh.Core.assets.node.packet.buffer;
using TacMesh.Core.assets.routing.epidemic;
using TacMesh.Core.interfaces;
using TacMesh.Core.packet;

namespace TacMesh.Core.assets.routing.prophet
{
    /// <summary>
    /// Handler class to handle PRoPHET rouing protocol routing exchange messages
    /// </summary>
    public class ProphetExchangeHandler
    {
        // dependencies
        private readonly IByteSerializer<ConcurrentDictionary<string, double>> _serializer;
        private readonly PacketBuffer _packetBuffer;
        private readonly PacketSender _packetSender;
        private readonly LamportClock _lamportClock;
        private readonly SenderCounter _senderCounter;
        private readonly string _sourceNode;

        // constructor
        public ProphetExchangeHandler(IByteSerializer<ConcurrentDictionary<string, double>> serializer, PacketBuffer packetBuffer, PacketSender packetSender, LamportClock lamportClock, SenderCounter senderCounter, string sourceNode)
        {
            _serializer = serializer;
            _packetBuffer = packetBuffer;
            _packetSender = packetSender;
            _lamportClock = lamportClock;
            _senderCounter = senderCounter;
            _sourceNode = sourceNode;
        }

        // --- Probability Vector exchange methods ---

        /// <summary>
        /// Dispatcher method that transmits the probability vector to a specific neighbor
        /// </summary>
        /// <param name="neighbor">The specific neighbor</param>
        /// <param name="prVector">The current probability vector</param>
        public void DispatchVectorExchange(string neighbor, ConcurrentDictionary<string, double> prVector)
        {
            // bloom filter to hold all current node's packets
            BloomFilter filter = new BloomFilter();

            // serialize each packet id into the filter
            //
            foreach (DataPacket packet in _packetBuffer.GetCurrentPackets())
            {
                filter.Add(packet.PacketHeader.MsgID);
            }

            byte[] filterBytes = filter.ComputeFilter(); // get bytes of the filter

            // serialize the current probability vector, excluding practically 0 probability entries
            //
            ConcurrentDictionary<string, double> vector = new ConcurrentDictionary<string, double>(
                prVector.Where(kvp => kvp.Value >= ProphetRouting.ProbabilityThreshold));

            byte[] currentVector = _serializer.Serialize(vector);

            // append vector bytes to filter
            //
            byte[] payload = [.. filterBytes, .. currentVector];

            // build the actual packet
            DataPacket routingExchange = BuildExchangeVector(neighbor, payload);

            // transmit the packet to the neighbor
            _packetSender.SendPacket(routingExchange);
        }

        /// <summary>
        /// Processes the received vector bytes payload. pulls the bloom filter of the remote node and
        /// his probability vector from the payload
        /// </summary>
        /// <param name="payload">The received payload bytes</param>
        /// <returns>A touple consisting of the remote bloom filter and probability vector</returns>
        public (BloomFilter remoteFilter, ConcurrentDictionary<string, double> remoteVector) ProcessReceivedVector(byte[] payload)
        {
            // get remote filter from the start of the payload (first 'FilterSize' bytes)
            //
            byte[] filterBytes = payload.AsSpan(0, BloomFilter.FilterSize).ToArray();
            BloomFilter remoteFilter = new BloomFilter(filterBytes);

            // get the next bytes and deserialize the probability vector of the remote node
            //
            byte[] vectorBytes = payload.AsSpan(BloomFilter.FilterSize).ToArray();
            ConcurrentDictionary<string, double> remoteVector = _serializer.Deserialize(vectorBytes);

            return (remoteFilter, remoteVector);
        }

        /// <summary>
        /// Builds a probability vector exchange packet to a specific node
        /// </summary>
        /// <param name="destination">The node's identifier</param>
        /// <param name="payload">The serialized probability vector as payload</param>
        /// <returns>The built vector exchange packet</returns>
        private DataPacket BuildExchangeVector(string destination, byte[] payload)
        {
            // build the header
            //
            PacketHeader header = new PacketHeader(
                msgType: PacketType.RoutingExchange,
                srcID: _sourceNode,
                dstID: destination,
                msgID: Guid.NewGuid(),
                logicalClock: _lamportClock.GetCurrent(),
                senderCounter: _senderCounter.GetCurrent()
            );
            return new DataPacket(header, payload);
        }
    }
}
