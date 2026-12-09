using System.Net;
using TacMesh.Core.database;
using TacMesh.Core.interfaces;
using TacMesh.Core.interfaces.clock_interfaces;
using TacMesh.Core.packet;
using TacMesh.Core.tables.node;

namespace TacMesh.Core.assets.node.packet
{
    /// <summary>
    /// Sender class used as a wrapper for the Transport interface, and for sending packets through it.
    /// Understands concepts like: string id's, and pulls addresses of neighbors through the neighbor table.
    /// </summary>
    public class PacketSender
    {
        // dependencies
        private readonly IByteSerializer<DataPacket> _packetSerializer;
        private readonly NeighborTable _neighborTable;
        private readonly ITransport _transporter;
        private readonly IClock _systemClock;
        private readonly NodeDatabase _nodeDatabase;


        // constructor
        public PacketSender(IByteSerializer<DataPacket> packetSerializer, NeighborTable neighborTable, ITransport transporter, IClock systemClock, NodeDatabase nodeDatabase)
        {
            _packetSerializer = packetSerializer;
            _neighborTable = neighborTable;
            _transporter = transporter;
            _systemClock = systemClock;
            _nodeDatabase = nodeDatabase;
        }

        /// <summary>
        /// method used to send a message to the provided peer
        /// </summary>
        /// <param name="packet">The message to send</param>
        /// <param name="exluciveAddress">Non-mandatory address to exclude when sending the packet</param>
        /// <returns>True if the message was sent successfuly, or False otherwise.</returns>
        public bool SendPacket(DataPacket packet, IPEndPoint? exluciveAddress = null)
        {
            // if the provided peer is a current neighbor
            //
            string peerId = packet.PacketHeader.DstID;

            // transmit the packet to all current neighbors
            //
            if (peerId.Equals(PacketHeader.ALL_SPECIFIER))
                return TransmitToAll(packet, exluciveAddress);

            // transmit to specific neighbor
            //
            return ExecuteSend(packet, peerId, exluciveAddress);
        }

        /// <summary>
        /// Transmits the packet to all the current neighbors of this node
        /// </summary>
        /// <param name="packet">The packet to send</param>
        /// <param name="exluciveAddress">Address to exclude when sending the packet</param>
        /// <returns>True if transmitted successfuly to all neighbors or False otherwise</returns>
        private bool TransmitToAll(DataPacket packet, IPEndPoint? exluciveAddress)
        {
            // flag to determine if the packets were sent to all
            //
            bool transmittedToAll = true; // true untill proven false
            List<string> currentNeighbors = _neighborTable.GetCurrentNeighbors();

            foreach (string neighbor in currentNeighbors)
            {
                bool sent = ExecuteSend(packet, neighbor, exluciveAddress);

                if (!sent) transmittedToAll = false;
            }
            return transmittedToAll;
        }

        /// <summary>
        /// Transmits the packet to the specific neighbor
        /// </summary>
        /// <param name="packet">The packet to send</param>
        /// <param name="peerId">The specified peer</param>
        /// <param name="exluciveAddress">Address to exclude when sending the packet</param>
        /// <returns>True if transmitted successfuly or False otherwise</returns>
        public bool ExecuteSend(DataPacket packet, string peerId, IPEndPoint? exluciveAddress = null)
        {
            IPEndPoint? peerAddress = _neighborTable.GetNeigborAddress(peerId);
            
            if (peerAddress != null)
            {
                // exclude this transmission if the address is the excluded one
                //
                if (exluciveAddress != null && peerAddress.Equals(exluciveAddress)) 
                    return false;

                byte[] packetBytes = _packetSerializer.Serialize(packet);

                // if message was sent successfuly
                //
                if (_transporter.Transmit(packetBytes, peerAddress) != -1)
                {
                    // update database only if the packet is a user message to
                    // not blow it up with link state and heartbet packets...
                    //
                    if (packet.PacketHeader.MsgType == PacketType.UserMessage) 
                        UpdateDatabase(packet);

                    return true;
                }                    
            }
            return false;
        }

        /// <summary>
        /// Adds the forwarded message to the database, and increments the copies 
        /// transferred of this packet in the pending messages table in the database
        /// </summary>
        /// <param name="packet">The successfuly forwarded message</param>
        private void UpdateDatabase(DataPacket packet)
        {
            // save the packet to the database forwarded message table
            //
            _nodeDatabase.AddOrUpdateForwardedMessages(new ForwardedMessageUpsertRecord(
                packet.PacketHeader.MsgID,
                _systemClock.GetTime(),
                packet.PacketHeader.HopCount
            ));

            // increment the copies transferred of this packet in
            // the pending messages table
            //
            _nodeDatabase.IncCopiesTransferred(packet.PacketHeader.MsgID);
        }
    }
}
