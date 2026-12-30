using System.Collections.Concurrent;
using TacMesh.Core.assets.clocks;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.interfaces;
using TacMesh.Core.packet;
using TacMesh.Core.utils.serializers;

namespace TacMesh.Core.assets.node.packet.validation
{
    /// <summary>
    /// Packet validation class responsible for validating if a packet is valid or not.
    /// Open for more validation chhecks in the future
    /// </summary>
    public class PacketValidator : IPacketValidator
    {
        private readonly LamportClock _lamportClock; // local clock state to sync with others
        private readonly ConcurrentDictionary<string, ValidationRecord> _userValidationRecords; // save user validation data
        private readonly PacketHeaderSerializer _headerSerializer; // to get signable header bytes
        private readonly Crypto _crypto; // to verify a packet signature
        private readonly byte _maxPacketHops; // system packet hops

        // constructor
        public PacketValidator(LamportClock lamportClock, PacketHeaderSerializer headerSerializer, Crypto crypto, byte maxPacketHops)
        {
            _userValidationRecords = new ConcurrentDictionary<string, ValidationRecord>();
            _lamportClock = lamportClock;
            _headerSerializer = headerSerializer;
            _crypto = crypto;
            _maxPacketHops = maxPacketHops;
        }

        /// <summary>
        /// Standard validation function. Validates the neccessary packet header fields 
        /// for each packet which is received
        /// </summary>
        /// <param name="packet">The packet to validate</param>
        /// <returns>True if the packet is valid or False otherwise</returns>
        public bool Validate(DataPacket packet)
        {
            // check packet version
            if (packet.PacketHeader.ProtocolVersion != PacketHeader.PROTOCOL_VERSION)
                return false;

            // check hop count
            if (packet.PacketHeader.HopCount > _maxPacketHops)
                return false;

            // check signature
            if (!ValidateSignature(packet))
                return false;

            // if a new record added,it can't be invalid
            if (NewUser(packet)) return true;

            // check sender counter
            //
            if (!ValidateSenderCount(packet))
                return false;

            // if the packet is valid, sync the local lamport clock
            //
            _lamportClock.Sync(packet.PacketHeader.LogicalClock);
            return true;
        }

        // validates if the received packet is signed by a 
        // trusted user via the mission package
        private bool ValidateSignature(DataPacket packet)
        {
            if (packet.Signature == null) return false;

            // get the header signable bytes & combine
            // into the signable packet bytes
            //
            byte[] headerBytes = _headerSerializer.Serialize(packet.PacketHeader, excludeHops: true);
            byte[] signableBytes = [.. headerBytes, .. packet.Payload];

            // verify the remote user's signature on the signable bytes
            //
            return _crypto.Verify(signableBytes, packet.Signature, packet.PacketHeader.SrcID);
        }

        // validates if the sender counter is a valid one for this sender
        private bool ValidateSenderCount(DataPacket packet)
        {
            // try to update the new value
            string source = packet.PacketHeader.SrcID;
            long newValue = packet.PacketHeader.SenderCounter;

            // return true if successfuly updated the sender counter,
            // false if failed
            //
            return _userValidationRecords[source].TryUpdateSenderCount(newValue);
        }

        /// <summary>
        /// Topology related validation function. Validates if the received packet, which is
        /// related to topolofy updates, is valid in terms of events order
        /// </summary>
        /// <param name="packet">The packet to validate</param>
        /// <returns>True if the packet is valid or False otherwise</returns>
        public bool ValidateLogicalClock(DataPacket packet)
        {
            // if a new record added,it can't be invalid
            if (NewUser(packet)) return true;

            // try to update the new value
            string source = packet.PacketHeader.SrcID;
            long newValue = packet.PacketHeader.LogicalClock;

            // return true if successfuly updated the logical clock,
            // false if failed
            //
            return _userValidationRecords[source].TryUpdateClock(newValue);
        }

        /// <summary>
        /// Adds a new user if he does not exist yet and syncs with his clock
        /// </summary>
        /// <param name="packet">The new receive packet</param>
        /// <returns>True if the a new remote user was added and synced with, or False otherwise</returns>
        private bool NewUser(DataPacket packet)
        {
            string source = packet.PacketHeader.SrcID;

            // init with the value of the current logical clock - 1, so the first ever record
            // doesn't get dropped immedietly after the standard validation
            //
            if (_userValidationRecords.TryAdd(source, new ValidationRecord(packet.PacketHeader.LogicalClock - 1)))
            {
                // sync clocks ...
                //
                _lamportClock.Sync(packet.PacketHeader.LogicalClock);
                return true;
            }
            return false;
        }
    }
}
