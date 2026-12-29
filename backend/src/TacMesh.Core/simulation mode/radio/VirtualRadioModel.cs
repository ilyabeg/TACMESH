using System.Collections.Concurrent;
using System.Net;
using System.Text;
using TacMesh.Core.assets;
using TacMesh.Core.assets.graph;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.assets.node;
using TacMesh.Core.communication.radio_communication;
using TacMesh.Core.events;
using TacMesh.Core.interfaces;
using TacMesh.Core.interfaces.communication_interfaces;
using TacMesh.Core.interfaces.raster;

namespace TacMesh.Core.models
{
    // keep record of node and his location
    internal class EngineRecord
    {
        public string NodeId { get; private set; }
        public Location CurrentLocation { get; set; }

        public EngineRecord(string nodeId, Location currentLocation)
        {
            NodeId = nodeId;
            CurrentLocation = currentLocation;
        }
    }

    /// <summary>
    /// Layer inside the Node process that determines before sending a Packet if the 
    /// communication can be established with the destination node. It simulates a radio communication layer.
    /// When using physical hardware this layer will be turned off and not used.
    /// </summary>
    public class VirtualRadioModel : IRadioModel
    {
        // Radio Receiver to provide an independed component that can receive radio signals
        // that come from the simulated "wireless" VirtualRadio space 
        private readonly IReceiver _radioReceiver;

        // ILineOfSight implementor to check the Line of Sight on the DEM
        private readonly ILineOfSight _terrianTester;


        // virtual radio model field according to the design document
        private readonly ConcurrentDictionary<IPEndPoint, EngineRecord> _engine_locations;
        private readonly DRandom _dRandom; // deterministic random generator
        private readonly PacketDelayRange _delayRange; // the random delay range 


        // hold the node configurations settings to access the link range 
        private readonly NodeConfigs _nodeConfigs;


        // inject max range in constructor
        public VirtualRadioModel(NodeConfigs nodeConfigs, DRandom dRandom, IReceiver radioReceiver, ILineOfSight terrianTester, PacketDelayRange delayRange)
        {
            _engine_locations = new ConcurrentDictionary<IPEndPoint, EngineRecord>();
            _nodeConfigs = nodeConfigs;

            _dRandom = dRandom;
            _delayRange = delayRange;
            _radioReceiver = radioReceiver;
            _radioReceiver.StartReceiving(); // start locations send to virtual space
            _radioReceiver.MessageReceived += (s, e) => OnMessageReceived(s, e);

            _terrianTester = terrianTester;
        }

        // add each node's assined port using the beacon and initial position using system configs
        private void OnMessageReceived(object s, MessageReceivedEventArgs e)
        {
            try
            {
                // try to parse the signal
                string signal = Encoding.UTF8.GetString(e.MessageBytes);

                // temp test
                //Console.WriteLine($"[VRadio Model] {_nodeId} Received: {signal}\n");

                if (SimBeaconEmitter.TryParseBeacon(signal, out string? senderID, out IPEndPoint? receivedEndPoint, out Location? nodeLocation))
                {
                    foreach (KeyValuePair<IPEndPoint, EngineRecord> kvp in _engine_locations)
                    {
                        // pull the saved data of the sender node
                        //
                        string savedId = kvp.Value.NodeId;
                        IPEndPoint savedEndPoint = kvp.Key;

                        // if the saved node's endpoint doesn't match the new one
                        // remove the old stale state
                        //
                        if (savedId == senderID && !savedEndPoint.Equals(receivedEndPoint))
                            _engine_locations.TryRemove(savedEndPoint, out _);
                    }

                    // add node's address and location
                    _engine_locations[receivedEndPoint!] = new EngineRecord(senderID!, nodeLocation!);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VIRTUAL RADIO MODEL CRASH]: '{ex.Message}'");
            }
        }

        /// <summary>
        /// returns the current knwon peers in the network.
        /// </summary>
        public Dictionary<string, IPEndPoint> GetPeers()
        {
            // list to hold only approved endpoints
            Dictionary<string, IPEndPoint> peers = new Dictionary<string, IPEndPoint>();

            // create a dict of the peers by their id
            foreach (KeyValuePair<IPEndPoint, EngineRecord> kvp in _engine_locations)
                peers.TryAdd(kvp.Value.NodeId, kvp.Key);
            return peers;
        }

        /// <summary>
        /// Method to evaluate a connection between two engine nodes.
        /// </summary>
        /// <param name="source">Source address</param>
        /// <param name="destination">Destination address</param>
        /// <returns>True if a connection is valid. False otherwise.</returns>
        public async Task<bool> TestConnection(IPEndPoint source, IPEndPoint destination)
        {
            // check if exists
            //
            if (!_engine_locations.TryGetValue(source, out EngineRecord? srcEngine) ||
                !_engine_locations.TryGetValue(destination, out EngineRecord? dstEngine))
                return false;

            // pull id's
            string srcId = srcEngine.NodeId;
            string dstId = dstEngine.NodeId;

            // combine id's to make dependend seed for the randoms
            string combinedId = srcId + "-" + dstId;

            // get the locations
            Location srcLocation = srcEngine.CurrentLocation;
            Location dstLocation = dstEngine.CurrentLocation;

            // distance between the points
            double distance = srcLocation.Distance(dstLocation);

            // the 3 radio model tests
            if (!TestRange(distance)) return false;
            if (!TestRelativeDistance(distance, combinedId)) return false;
            if (!_terrianTester.TestLineOfSight(srcLocation, dstLocation)) return false;

            // generate a random delay
            await GenerateDelay(combinedId);
            return true;
        }

        // --- private testing methods ---

        // Max range test
        private bool TestRange(double distance) => distance <= _nodeConfigs.LinkRange;

        // Relative Distance test
        private bool TestRelativeDistance(double distance, string id)
        {
            // EXPLANATION: the relative distance of the nodes is determined by the distance RELATIVE to the
            // maximum range between the nodes. since RangeTest succeeded, distance <= _MAX_RANGE whic means
            // distance / _MAX_RANGE return a number between 0.0 and 1.0
            // The Probability of the packet "surviving" the virtual radio transmission is: (1 - Relative_Distance) * 100
            // and the survival is determined by chance: roll a random number between 1-100, if it is less than
            // or equal to the Probability, the packet "survives" the simulated transmission

            // because: distance <= MAXIMUM_RANGE, the relative distance is between 0 and 1
            double relative_distance = distance / _nodeConfigs.LinkRange;
            double probability_percent = (1 - relative_distance) * 100;

            // get a random number betweem 1-100
            double num = _dRandom.DetermineRandom(id) * 100;

            // test to check the genrated random
            //Console.WriteLine($"[DEBUG] ID: {id} | Prob: {probability_percent:F1}% | Rolled: {num:F1} | Passes: {num <= probability_percent}");

            // if number is in the 'probability side'
            return num <= probability_percent;
        }

        // rolls a random generated delay to simulate latency
        private async Task GenerateDelay(string id)
        {
            // _random.Next(RANGE) return a number between 0 and 5, adding the range again
            // makes the range be between 5 and 10 ms
            int delay_ms = _dRandom.DetermineRandom(id, lowerBound: _delayRange.Min, higherBound: _delayRange.Max + 1);
            await Task.Delay(delay_ms);
        }
    }
}
