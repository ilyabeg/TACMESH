using System.Collections.Concurrent;
using System.Security.Cryptography;
using TacMesh.Core.assets.node.packet;
using TacMesh.Core.assets.node.packet.buffer;
using TacMesh.Core.assets.routing.epidemic;
using TacMesh.Core.interfaces.routing;
using TacMesh.Core.packet;
using TacMesh.Core.tables.node;

namespace TacMesh.Core.assets.routing.prophet
{
    public class ProphetRouting : IRouting
    {
        // delivery probability for every known neighbor of the node.
        // determines the probability of the packet getting delivered to the node 
        //
        private readonly ConcurrentDictionary<string, double> _deliveryProbability;

        // remote node's own probability vectors received from the network
        //
        private ConcurrentDictionary<string, ConcurrentDictionary<string, double>> _remotePrVectors;

        // --- Dependencies ---
        private readonly string _sourceNode;
        private readonly PacketBuffer _packetBuffer;
        private readonly PacketSender _packetSender;
        private readonly NeighborTable _neighborTable;
        private readonly ProphetExchangeHandler _exchangeHandler;


        // --- PRoPHET constants ---

        /// <summary>
        /// the delay before adding the aging factor to probabilities
        /// and dispatching the probability vector state to neighbors
        /// </summary>
        private const int ProphetDelay = 10000; // 10 sec

        /// <summary>
        /// the probability aging cycle unit. every 'ProphetDelay' seconds = 1 cycle.
        ///
        /// per the PRoPHET protocol: "K is the number of time units that have elapsed since
        /// the last time the metric was aged and the time unit used can differ and should
        /// be defined based on the application and the expected delays in the
        /// targeted network".
        ///
        /// aging the probability by 1 unit since the last change by 'ProphetDelay' seconds
        /// makes perfect sense.
        /// </summary>
        private const int AgingUnit = 1; // 1 unit since last update

        /// <summary>
        /// the initial probability constant
        /// a scaling factor setting
        /// the rate at which the predictability increases upon a direct
        /// physical encounter between two nodes
        /// 
        /// the reason for 0.75 is so the initial predictability of two nodes
        /// won't be 1 (meaning 100% delivery), but high enough to make the 
        /// remote node a candidate for a next hop
        /// </summary>
        private const double EncounterProbability = .75;

        /// <summary>
        /// delta is a small positive number that effectively sets an upper 
        /// bound for P_(A, B). the limit is set so that predictabilities 
        /// between different nodes stay strictly less than 1. a predictability
        /// of 1 is strictly reserved for a delivery from a node to itself
        /// </summary>
        private const double Delta = 0.01;

        /// <summary>
        /// the aging factor constant (or Gamma as specified in the protocol)
        /// a decay multiplier applied every time cycle to the predictability of 
        /// unheard nodes. it ensures that older routing information loses it's
        /// relevance over time
        /// 
        /// the reason for the factor being 0.98 is to make sure the predictability
        /// won't drop down too fast (if it were a lower value), while making the factor 
        /// effect the value so it loses it's relevance over time
        /// </summary>
        private const double AgingFactor = .98;

        /// <summary>
        /// the "transitivity" constant (or Beta as specified in the protocol)
        ///
        /// Transitivity principle: if node A encounters node B frequently, and node B
        /// encounters node C frequently, than node A can determine that node B is a
        /// trusted "transmitter" node to node C
        ///
        /// the constant is a scaling factor which determines what percentage of the
        /// indirect delivery potential (A->B * B->C) is added to the overall
        /// probability of delivery to the target
        /// 
        /// the reason for the factor being 0.25 is to prioritize direct physical
        /// encounters over indirect recommendations. if this value was too high, 
        /// the system would mistakenly think that a long chain of nodes is a reliable 
        /// path, and will cause the network to send too many messages through weak, 
        /// long paths, which wastes network speed (bandwidth) and fills up node 
        /// memory buffers with stuck messages
        /// </summary>
        private const double TransitivityFactor = .25;

        // the default constant in case a probability does not exist
        private const double DefaultValue = 0.0;


        // constructor
        public ProphetRouting(string sourceNode, PacketBuffer packetBuffer, PacketSender packetSender, NeighborTable neighborTable, ProphetExchangeHandler exchangeHandler)
        {
            _deliveryProbability = new ConcurrentDictionary<string, double>();
            _remotePrVectors = new ConcurrentDictionary<string, ConcurrentDictionary<string, double>>();
            _sourceNode = sourceNode;
            _packetBuffer = packetBuffer;
            _packetSender = packetSender;
            _neighborTable = neighborTable;
            _exchangeHandler = exchangeHandler;

            // attach event handler for discovering new neighbors
            _neighborTable.OnNeighborDiscovered += (s, e) =>
            {
                UpdateProbability(e);
                _exchangeHandler.DispatchVectorExchange(e, _deliveryProbability);
            };

            // run bg thread for aging the probabilities and
            // dispatching the local vector state
            //
            RunExpirationAndExchange();
        }


        // --- IRouting interface methods ---

        /// <summary>
        /// Router method to determine the next hops for the DataPacket
        /// </summary>
        /// <param name="packet">The packet to route through to the next hops</param>
        /// <returns>A list containing the identifiers of the next hops</returns>
        public List<string> Route(DataPacket packet)
        {
            List<string> nextHops = new List<string>();

            // pull node C id and A -> C delivery probability
            //
            string nodeC = packet.PacketHeader.DstID;
            double p_AC = _deliveryProbability.TryGetValue(nodeC, out double val) ? val : DefaultValue;

            // debug probability check
            Console.WriteLine($"[PROPHET] Destination: {nodeC}. Local P({_sourceNode}->{nodeC}) = {p_AC:F4}\n");

            // iterate through all current node A's neighbors
            //
            foreach (string nodeB in _neighborTable.GetCurrentNeighbors())
            {
                // if node B is the detination, add to next hop immedietly and continue
                //
                if (nodeB.Equals(nodeC))
                {
                    nextHops.Add(nodeB);
                    continue;
                }

                double p_BC = DefaultValue; // B -> C probability, init as DefaultValue in case no value exists

                // get the remote node B's delivery probability to node C
                //
                if (_remotePrVectors.TryGetValue(nodeB, out var vectorB)) 
                {
                    vectorB.TryGetValue(nodeC, out p_BC);
                }

                // debug check
                Console.WriteLine($"[PROPHET] Checking neighbor {nodeB}: Remote P({nodeB}->{nodeC}) = {p_BC:F4}. NextHop? {p_BC > p_AC}\n");

                // Grater Than Rule: clacify node B as a next hop only if the
                // delivery probability of node B to C is grater than the delivery
                // probability of node A to C
                //
                if (p_BC > p_AC)
                    nextHops.Add(nodeB);
            }
            return nextHops;
        }

        /// <summary>
        /// Processor for PRoPHET routing exchange packet payloads. processes incoming
        /// remote bloom filter and probability vector packet exchanges
        /// </summary>
        /// <param name="senderId">The identifier of the paacket sender.</param>
        /// <param name="exchangePayload">The routing exchange payload bytes.</param>
        public void ProcessRoutingExchange(string senderId, byte[] exchangePayload)
        {
            // deserialize the received filter and vector bytes
            //
            var (remoteFilter, remoteVector) = _exchangeHandler.ProcessReceivedVector(exchangePayload);

            // update direct node delivery probbability of the sender
            //
            UpdateProbability(senderId);

            // get the delivery probability from this node A to
            // the remote node B after the update
            //
            double p_AB = _deliveryProbability[senderId];
            TransitivityUpdate(senderId, remoteVector, p_AB); // update the transitivity using the remote node's vector

            // save the remote node's probability vector locally
            //
            _remotePrVectors.AddOrUpdate(senderId, remoteVector, (key, oldVector) => remoteVector);

            // send the neighbor his packets
            //
            DispatchBuffer(senderId, remoteFilter);

            // debug check
            Console.WriteLine($"[PROPHET] {_sourceNode} updated from {senderId}. Known targets: {string.Join(", ", _deliveryProbability.Select(kv => $"{kv.Key}:{kv.Value:F3}"))}\n");
        }


        // --- Buffer dispatching ---

        /// <summary>
        /// Dispatcher to send packets to the neighbor which are missing from his
        /// filter and that have a greater probability of delivery with him
        /// </summary>
        /// <param name="neighbor">The neighbor identifier</param>
        /// <param name="remoteFilter">The neighbor's bloom filter</param>
        private void DispatchBuffer(string neighbor, BloomFilter remoteFilter)
        {
            foreach (DataPacket packet in _packetBuffer.GetCurrentPackets())
            {
                // packet isn't missing
                //
                if (remoteFilter.Contains(packet.PacketHeader.MsgID))
                    continue;

                string nodeC = packet.PacketHeader.DstID;

                // this node's probability of delivery (A -> C)
                double Pr_AC = _deliveryProbability.TryGetValue(nodeC, out double oldValA) ? oldValA : DefaultValue;
                
                // remote node's probability of delivery (B -> C)
                double Pr_BC = (_remotePrVectors.TryGetValue(neighbor, out var bVector) && 
                    bVector.TryGetValue(nodeC, out double oldValB)) ? oldValB : DefaultValue;

                if (neighbor.Equals(nodeC) || Pr_BC > Pr_AC)
                {
                    _packetSender.ExecuteSend(packet, neighbor);
                }
            }
        }

        /// <summary>
        /// sends packets from the buffer to a known neighbor
        /// based on the stored remote probability vector
        /// </summary>
        /// <param name="neighbor">The neighbor identifier</param>
        private void DispatchBufferToNeighbor(string neighbor)
        {
            if (!_remotePrVectors.TryGetValue(neighbor, out var bVector))
                return;

            foreach (DataPacket packet in _packetBuffer.GetCurrentPackets())
            {
                string nodeC = packet.PacketHeader.DstID;

                double Pr_AC = _deliveryProbability.TryGetValue(nodeC, out double oldValA) ? oldValA : DefaultValue;
                double Pr_BC = bVector.TryGetValue(nodeC, out double oldValB) ? oldValB : DefaultValue;

                if (neighbor.Equals(nodeC) || Pr_BC > Pr_AC)
                {
                    _packetSender.ExecuteSend(packet, neighbor);
                }
            }
        }
        

        // --- Updating/Equations methods ---

        /// <summary>
        /// Updator method to update a direct neighbor node's delivery probability.
        /// </summary>
        /// <param name="nodeId">The neighboring node identifier</param>
        private void UpdateProbability(string nodeId)
        {
            // an initial value in case the node does not exist in the dict
            //
            double initialValue = (1 - Delta) * EncounterProbability;

            // add the initial value to the node id, or update using the
            // PRoPHET probability updater equation
            //
            // direct neighbor encounter probability update per the protocol:
            // P_(A,B) = P_(A, B)_old + (1 - delta - P_(A, B)_old ) * P_encounter (Eq. 1)            
            //
            _deliveryProbability.AddOrUpdate(nodeId, initialValue, 
                (key, oldProbability) => oldProbability + (1 - Delta - oldProbability) * EncounterProbability);
        }

        /// <summary>
        /// Updator method to age a direct neighbor node's delivery probability
        /// when the neighbor was unheared from, for K time cycles.
        /// </summary>
        /// <param name="nodeId">The neighboring node identifier</param>
        /// <param name="k">Integer representing the amount of cycles the nighbor was unheared from</param>
        private void DecayProbability(string nodeId, int k)
        {
            // add the default value to the node id, or update using the
            // PRoPHET probability aging equation
            //
            // neighbor aging probability update per the protocol:
            // P_(A,B) = P_(A,B)_old * gamma^K  (Eq. 2)
            //
            _deliveryProbability.AddOrUpdate(nodeId, DefaultValue,
                (key, oldProbability) => oldProbability * Math.Pow(AgingFactor, k));
        }

        /// <summary>
        /// Updates the probability of delivery for each node C in node B's probability list
        /// via the PRoPHET transitivity probability equation
        /// </summary>
        /// <param name="senderId">The identifier of the probability vector sender.</param>
        /// <param name="remoteNodeProbabilities">The remote node B's list of probabilities</param>
        /// <param name="p_AB">The delivery probability from node A to the remote node B</param>
        private void TransitivityUpdate(string senderId, ConcurrentDictionary<string, double> remoteNodeProbabilities, double p_AB)
        {
            // iterate through all node B's delivery probabilities
            //
            foreach (string node_C_id in remoteNodeProbabilities.Keys)
            {
                // PRoPHET protocol states to not calculate transitivity to 
                // the node itself or to node B, through node B...
                //
                if (node_C_id.Equals(_sourceNode) || node_C_id.Equals(senderId)) 
                    continue;

                double p_BC = remoteNodeProbabilities[node_C_id]; // B -> C probability

                // default value in case no old A -> C probability exists
                //
                double defaultValue = p_AB * p_BC * TransitivityFactor;

                // add the default value to the node C probability, or update using the
                // PRoPHET transitivity probability equation
                //
                // neighbor transitive probability update per the protocol:
                // P_(A,C) = MAX( P_(A,C)_old, P_(A,B) * P_(B,C)_recv * beta )  (Eq. 3)
                //
                _deliveryProbability.AddOrUpdate(node_C_id, defaultValue, 
                    (key, p_AC_old) => Math.Max(p_AC_old, p_AB * p_BC * TransitivityFactor));
            }            
        }


        // --- Expiration and Dispatcher background task ---

        /// <summary>
        /// Runs a backgroung thread to age delivery probabilities to unheard from remote
        /// nodes, and dispatch the current probability vector state after the update on 
        /// a regular basis to keep remote nodes updated to current state
        /// </summary>
        private void RunExpirationAndExchange()
        {
            Task.Run(async () => 
            { 
                while (true)
                {
                    try
                    {
                        // update the current probabilities via the aging equation
                        //
                        foreach (string node in _deliveryProbability.Keys)
                            DecayProbability(node, k: AgingUnit);

                        // iterate through each neighbor and dispatch the local vector
                        // and drain pending buffer packets to candidate next hops
                        //
                        foreach (string neighbor in _neighborTable.GetCurrentNeighbors())
                        {
                            _exchangeHandler.DispatchVectorExchange(neighbor, _deliveryProbability);
                            DispatchBufferToNeighbor(neighbor); // dispatch the buffer between every delay
                        }

                        // delay between each cleanup and dispatch
                        await Task.Delay(ProphetDelay);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"[PRoPHET] Failed to update probability of delivery and dispatch vector. \"{e.Message}\"");
                    }
                }
            });            
        }
    }
}
