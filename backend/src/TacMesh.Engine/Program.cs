using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using TacMesh.Core.assets;
using TacMesh.Core.assets.clocks;
using TacMesh.Core.assets.cryptography;
using TacMesh.Core.assets.graph;
using TacMesh.Core.assets.mission_package;
using TacMesh.Core.assets.node;
using TacMesh.Core.assets.node.packet;
using TacMesh.Core.assets.node.packet.buffer;
using TacMesh.Core.assets.node.packet.validation;
using TacMesh.Core.assets.routing.epidemic;
using TacMesh.Core.assets.routing.prophet;
using TacMesh.Core.communication.radio_communication;
using TacMesh.Core.communication.simulation_communication;
using TacMesh.Core.database;
using TacMesh.Core.database_related;
using TacMesh.Core.events.dispatchers;
using TacMesh.Core.hardware_mode;
using TacMesh.Core.interfaces;
using TacMesh.Core.interfaces.beacon_and_destination;
using TacMesh.Core.interfaces.clock_interfaces;
using TacMesh.Core.interfaces.communication;
using TacMesh.Core.interfaces.communication_interfaces;
using TacMesh.Core.interfaces.cryptography;
using TacMesh.Core.interfaces.raster;
using TacMesh.Core.interfaces.routing;
using TacMesh.Core.launcher;
using TacMesh.Core.map_related;
using TacMesh.Core.models;
using TacMesh.Core.packet;
using TacMesh.Core.tables.node;
using TacMesh.Core.utils;
using TacMesh.Core.utils.serializers;

namespace TacMesh.Engine
{
    public class Program
    {
        const int arguments_length = 4; // arguments count

        static void Main(string[] args)
        {
            try
            {
                if (args.Length != arguments_length)
                {
                    Console.WriteLine("ERROR: Engine Process arguments did not match. Terminating process...\n");
                    return;
                }

                // set the output encoding to UTF-8 encoding
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                // --- arguments ---

                // save node info
                string nodeInfoJson = args[0];
                NodeInfo nodeInfo = JsonSerializer.Deserialize<NodeInfo>(nodeInfoJson)!;
                string nodeId = nodeInfo.NodeId; // save the node identifier

                // save node config settings to access the engine's specific node settings anywhere               
                string configsJson = args[1];
                NodeConfigs nodeConfigs = JsonSerializer.Deserialize<NodeConfigs>(configsJson)!;

                // save mission package & user private keys file paths
                //
                string packagePath = Path.GetFullPath(args[2]);
                string keysPath = Path.GetFullPath(args[3]);

                // --- create all dependencies ---

                // Mission Package, Package Loader & ScenarioParams
                MissionPackageLoader packageLoader = new MissionPackageLoader(new EcdsaDigitalSigner());
                MissionPackage missionPackage = packageLoader.LoadAndVerify(packagePath);
                ScenarioParams scenarioParams = missionPackage.ScenarioParams!;

                // Private Keys of the user
                PrivateUserKeys privateKeys = JsonSerializer.Deserialize<PrivateUserKeys>(File.ReadAllBytes(keysPath))!;

                // Cryptography interfaces
                IKeyExchanger ecdh = new EcdhKeyExchange();
                IKeyDerivation hkdf = new HkdfKeyDerivation(HashAlgorithmName.SHA256);
                IKeyProvider keyProvider = new KeyProvider(ecdh, hkdf);
                IAuthenticatedCipher aes = new AesGcmCipher();
                IDigitalSigner ecdsa = new EcdsaDigitalSigner();

                // force users from package
                Dictionary<string, ForceUser> users = missionPackage.Users.ToDictionary(user => user.Id);
                Crypto crypto = new Crypto(keyProvider, aes, ecdsa, users, privateKeys);

                // Engine socket & port
                Socket engine_socket = GetEngineSocket();
                int assignedPort = ((IPEndPoint)engine_socket.LocalEndPoint!).Port;

                // Beacon Emitter
                IBeaconEmitter beaconEmitter = new SimBeaconEmitter(nodeId, assignedPort, SysConfigs.McastEndPoint);

                // RadioModel
                Socket radio_socket = GetRadioSocket();
                IReceiver radioReceiver = new SimReceiver(radio_socket);
                ILineOfSight terrainLoS = new TerrainLineOfSight();
                DRandom dRandom = new DRandom();
                IRadioModel radioModel = new VirtualRadioModel(nodeConfigs, dRandom, radioReceiver, terrainLoS, scenarioParams.PacketDelayRange);

                // Transport
                ITransport simTransport = new SimTransport(engine_socket, radioModel);

                // Clock and Lamport Logical Clock
                IClock systemClock = new SystemClock();
                LamportClock lamportClock = new LamportClock();

                // Seralizers
                IByteSerializer<DataPacket> packetSerializer = new PacketSerializer();
                PacketHeaderSerializer headerSerializer = new PacketHeaderSerializer();
                IByteSerializer<List<string>> linkStateSerializer = new LinkStateSerializer();
                IByteSerializer<ConcurrentDictionary<string, double>> prophetSerializer = new ProphetExchangeSerializer();

                // Node Database
                NodeDatabase nodeDatabase = new NodeDatabase(nodeId);

                // Sender Counter state
                SenderCounter senderCounter = new SenderCounter(nodeDatabase, nodeId);

                // Packet Creator
                PacketCreator packetCreator = new PacketCreator(nodeId, lamportClock, senderCounter, crypto, headerSerializer);

                // Heartbeater & NeighbourTable
                HeartBeater heartbeater = new HeartBeater(nodeId, nodeConfigs, new HeartbeatLogger(), simTransport, radioModel, packetSerializer, scenarioParams.HeartbeatsDelay, packetCreator);
                NeighborTable neighborTable = new NeighborTable(systemClock, scenarioParams.HeartbeatsDelay);

                // Packet Buffer, Packet Sender
                PacketBuffer packetBuffer = new PacketBuffer(systemClock, packetSerializer, nodeDatabase, scenarioParams.PacketBufferCap);
                PacketSender packetSender = new PacketSender(packetSerializer, neighborTable, simTransport, systemClock, nodeDatabase);

                // Routing Exchange Handlers
                ProphetExchangeHandler prophetExchangeHandler = new ProphetExchangeHandler(prophetSerializer, packetBuffer, packetSender, packetCreator);
                EpidemicExchangeHandler epidemicExchangeHandler = new EpidemicExchangeHandler(packetBuffer, packetSender, packetCreator);

                // Routing Algorithm
                IRouting routing;
                switch (scenarioParams.RoutingProtocol)
                {
                    case RoutingProtocol.PRoPHET:
                        routing = new ProphetRouting(nodeId, packetBuffer, packetSender, neighborTable, prophetExchangeHandler);
                        break;
                    default:
                        routing = new EpidemicRouting(neighborTable, epidemicExchangeHandler);
                        break;
                }

                // Topology Filter & Network Topology
                TopologyFilter topologyFilter = new TopologyFilter(nodeConfigs);
                NetworkTopology networkTopology = new NetworkTopology(nodeDatabase);

                // Packet Validator, Packet Dispatcher, Packet Processor
                PacketValidator packetValidator = new PacketValidator(lamportClock, headerSerializer, crypto, scenarioParams.MaxPacketHops);
                PacketDispatcher packetDispatcher = new PacketDispatcher(routing, packetSender, packetBuffer);
                PacketProcessor packetProcessor = new PacketProcessor(packetSerializer, linkStateSerializer, topologyFilter, heartbeater, neighborTable, packetValidator, packetDispatcher, packetSender, networkTopology, routing, crypto, nodeId);

                // Link State Dispatcher
                LinkStateDispatcher linkStateDispatcher = new LinkStateDispatcher(nodeId, nodeConfigs, packetSender, neighborTable, linkStateSerializer, networkTopology, packetCreator);

                // Input Listener
                IInputListener inputControl = new LauncherControl(nodeId, nodeConfigs, beaconEmitter);
                //IInputListener inputControl = new UserControl(packetDispatcher, nodeConfigs, beaconEmitter, lamportClock, senderCounter);

                // Load Database into memory
                DatabaseLoader databaseLoader = new DatabaseLoader(nodeDatabase, nodeId, packetSerializer, systemClock, packetBuffer, networkTopology, senderCounter);
                databaseLoader.Load();

                // --- inject all dependencies --- 
                Node node = new Node(nodeInfo, nodeConfigs, simTransport, neighborTable, heartbeater, packetProcessor, inputControl);


                // Release the Semaphore to allow the next engine to be initialized in the launcher
                string semName = "TacMesh-Global-Sem";

                if (Semaphore.TryOpenExisting(semName, out Semaphore? semaphore))
                {
                    using (semaphore)
                    {
                        // un-freeze the launcher
                        semaphore.Release();
                    }
                }

                Thread.Sleep(Timeout.Infinite);
            }
            catch (Exception e)
            {
                Console.WriteLine($"[ENGINE ERROR] {e}");
            }
        }

        static Socket GetEngineSocket()
        {
            // create and bind socket to a random free port assigned by the OS and the localhoast ip
            Socket s = SocketGenerator.GenerateUdpSocket();
            SocketGenerator.BindSocket(s, IPAddress.Loopback);
            return s;
        }

        static Socket GetRadioSocket()
            => SocketGenerator.GenerateMcastListenerSocket(SysConfigs.McastGroupIp, SysConfigs.McastPort);
    }
}
