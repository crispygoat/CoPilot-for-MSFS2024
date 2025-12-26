using Microsoft.FlightSimulator.SimConnect;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace MSFSCopilot
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Check for bridge test mode
            if (args.Length > 0 && args[0] == "--bridge-test")
            {
                await TestBridgeAsync();
                return;
            }

            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║  MSFS Copilot - Shared Cockpit POC    ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Using SimConnect Bridge Architecture");
            Console.WriteLine();

            // Check if MSFS is running
            Console.WriteLine(SimConnectHelper.GetMSFSStatus());
            Console.WriteLine();

            // Connection mode selection
            Console.WriteLine("Select connection type:");
            Console.WriteLine("  1. Direct (LAN only)");
            Console.WriteLine("  2. Relay (Internet - requires relay server)");
            Console.WriteLine("  3. Help me choose");
            Console.WriteLine();
            Console.Write("Connection type (1, 2, or 3): ");

            var connType = Console.ReadLine();

            if (connType == "3")
            {
                ShowConnectionHelp();
                Console.Write("\nConnection type (1 or 2): ");
                connType = Console.ReadLine();
            }

            bool useRelay = connType == "2";

            Console.WriteLine();

            // Control mode selection
            Console.WriteLine("Select control mode:");
            Console.WriteLine("  1. One-Way    - Only Player 1 can fly (default)");
            Console.WriteLine("  2. Shared     - Both players can fly together");
            Console.WriteLine("  3. Role-Swap  - Take turns flying (press F1 to swap)");
            Console.WriteLine("  4. Help me choose");
            Console.WriteLine();
            Console.Write("Control mode (1, 2, 3, or 4): ");

            var controlMode = Console.ReadLine();

            if (controlMode == "4")
            {
                ShowControlModeHelp();
                Console.Write("\nControl mode (1, 2, or 3): ");
                controlMode = Console.ReadLine();
            }

            bool sharedControl = controlMode == "2";
            bool roleSwap = controlMode == "3";

            Console.WriteLine();

            // Mode selection
            Console.WriteLine("Select your role:");
            Console.WriteLine("  1. Player 1 (Creates session)");
            Console.WriteLine("  2. Player 2 (Joins session)");
            Console.WriteLine();
            Console.Write("Choice (1 or 2): ");

            var choice = Console.ReadLine();

            if (useRelay)
            {
                Console.Write("\nEnter relay server URL (or press Enter for default): ");
                var relayUrl = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(relayUrl))
                {
                    relayUrl = "ws://localhost:8080/relay"; // Change to your cloud server
                }

                if (choice == "1")
                {
                    var master = new Relay.RelayMasterClient();
                    master.Start(relayUrl);
                }
                else if (choice == "2")
                {
                    var slave = new Relay.RelaySlaveClient();
                    slave.Start(relayUrl);
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }
            }
            else
            {
                if (roleSwap)
                {
                    // Role swap mode
                    if (choice == "1")
                    {
                        var master = new RoleSwap.RoleSwapMasterClient();
                        master.Start();
                    }
                    else if (choice == "2")
                    {
                        var slave = new RoleSwap.RoleSwapSlaveClient();
                        slave.Start();
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice!");
                    }
                }
                else if (sharedControl)
                {
                    // Shared control mode
                    if (choice == "1")
                    {
                        var master = new SharedControl.SharedMasterClient();
                        master.Start();
                    }
                    else if (choice == "2")
                    {
                        var slave = new SharedControl.SharedSlaveClient();
                        slave.Start();
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice!");
                    }
                }
                else
                {
                    // One-way control mode (using bridge architecture)
                    if (choice == "1")
                    {
                        var master = new BridgeMasterClient();
                        await master.StartAsync();
                    }
                    else if (choice == "2")
                    {
                        var slave = new BridgeSlaveClient();
                        await slave.StartAsync();
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice!");
                    }
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void ShowConnectionHelp()
        {
            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  Connection Type Help                          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("DIRECT (Option 1):");
            Console.WriteLine("  ✓ Best for: Same house/building (LAN)");
            Console.WriteLine("  ✓ Lowest latency (<10ms)");
            Console.WriteLine("  ✗ Requires: Both on same network");
            Console.WriteLine("  ✗ Won't work: Over internet without port forwarding");
            Console.WriteLine();
            Console.WriteLine("RELAY (Option 2):");
            Console.WriteLine("  ✓ Best for: Different locations (Internet)");
            Console.WriteLine("  ✓ No port forwarding needed");
            Console.WriteLine("  ✓ Works anywhere");
            Console.WriteLine("  ✗ Requires: Relay server running somewhere");
            Console.WriteLine("  ✗ Slightly higher latency (+20-50ms)");
            Console.WriteLine();
            Console.WriteLine("RECOMMENDED:");
            Console.WriteLine("  • Same location? Use DIRECT (1)");
            Console.WriteLine("  • Different cities? Use RELAY (2) or ZeroTier");
            Console.WriteLine();
            Console.WriteLine("See docs/INTERNET-CONNECTIVITY.md for more options!");
            Console.WriteLine();
        }

        static void ShowControlModeHelp()
        {
            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  Control Mode Help                             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("ONE-WAY (Option 1 - Default):");
            Console.WriteLine("  • Only Player 1 can fly");
            Console.WriteLine("  • Player 2 watches and observes");
            Console.WriteLine("  • No control conflicts");
            Console.WriteLine("  ✓ Best for: Training, demonstrations, one pilot resting");
            Console.WriteLine();
            Console.WriteLine("SHARED (Option 2):");
            Console.WriteLine("  • BOTH players can fly simultaneously");
            Console.WriteLine("  • Like two people holding the same yoke");
            Console.WriteLine("  • Last input wins (requires coordination)");
            Console.WriteLine("  ✓ Best for: Taking turns, true shared cockpit, helping in emergencies");
            Console.WriteLine();
            Console.WriteLine("ROLE-SWAP (Option 3):");
            Console.WriteLine("  • ONE person flies at a time (Pilot Flying)");
            Console.WriteLine("  • Other watches (Pilot Monitoring)");
            Console.WriteLine("  • Press F1 to request role swap");
            Console.WriteLine("  • Clear who's in control, no conflicts");
            Console.WriteLine("  ✓ Best for: Long flights, realistic crew operations, taking breaks");
            Console.WriteLine();
            Console.WriteLine("RECOMMENDED:");
            Console.WriteLine("  • First time? Use ONE-WAY (1) - safest");
            Console.WriteLine("  • Want to take turns? Use ROLE-SWAP (3) - most realistic!");
            Console.WriteLine("  • Both want to fly together? Use SHARED (2) - most fun!");
            Console.WriteLine();
            Console.WriteLine("See docs/CONTROL-MODES.md for more details!");
            Console.WriteLine();
        }

        static async Task TestBridgeAsync()
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║  SimConnect Bridge Test               ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Testing bridge connection...");
            Console.WriteLine("Make sure run-bridge.bat is running!");
            Console.WriteLine();

            try
            {
                using var bridge = new BridgeClient();

                Console.WriteLine("Connecting to bridge...");
                bool connected = await bridge.ConnectAsync();

                if (!connected)
                {
                    Console.WriteLine("\n✗ Failed to connect to bridge!");
                    Console.WriteLine("Make sure run-bridge.bat is running in another window.");
                    return;
                }

                Console.WriteLine("\n✅ Connected to bridge successfully!");
                Console.WriteLine();
                Console.WriteLine("Reading flight data (10 times)...");
                Console.WriteLine();

                for (int i = 0; i < 10; i++)
                {
                    var data = await bridge.ReadFlightDataAsync();

                    if (data != null && data.status?.ToString() == "data")
                    {
                        var flightData = data.data;
                        Console.WriteLine($"[{i + 1}] Aileron: {flightData.aileronPosition:F3} | " +
                                        $"Elevator: {flightData.elevatorPosition:F3} | " +
                                        $"Throttle: {flightData.throttlePosition:F1}%");
                    }
                    else
                    {
                        Console.WriteLine($"[{i + 1}] No data received");
                    }

                    await Task.Delay(500);
                }

                Console.WriteLine();
                Console.WriteLine("✅ Bridge test completed successfully!");
                Console.WriteLine();
                Console.WriteLine("The bridge is working! You can now use the full copilot app.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Bridge test failed: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    // Data structure for flight controls
    public class FlightControlData
    {
        public double Aileron { get; set; }
        public double Elevator { get; set; }
        public double Rudder { get; set; }
        public double Throttle { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Altitude { get; set; }
        public double Heading { get; set; }
        public double Pitch { get; set; }
        public double Bank { get; set; }
    }

    // SimConnect wrapper for reading flight data
    public class SimConnectClient
    {
        private SimConnect? simConnect;
        private const int WM_USER_SIMCONNECT = 0x0402;

        // Enums for SimConnect
        private enum DEFINITIONS
        {
            FlightControls,
        }

        private enum DATA_REQUESTS
        {
            REQUEST_1,
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        struct FlightControlStruct
        {
            public double aileron;
            public double elevator;
            public double rudder;
            public double throttle;
            public double latitude;
            public double longitude;
            public double altitude;
            public double heading;
            public double pitch;
            public double bank;
        }

        public event EventHandler<FlightControlData>? OnDataReceived;

        public bool Connect()
        {
            try
            {
                simConnect = new SimConnect("MSFS Copilot", IntPtr.Zero, WM_USER_SIMCONNECT, null, 0);

                // Define data structure
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "AILERON POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "ELEVATOR POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "RUDDER POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "GENERAL ENG THROTTLE LEVER POSITION:1", "Percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "PLANE LATITUDE", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "PLANE LONGITUDE", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "PLANE ALTITUDE", "Feet", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "PLANE HEADING DEGREES TRUE", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "PLANE PITCH DEGREES", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightControls, "PLANE BANK DEGREES", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

                simConnect.RegisterDataDefineStruct<FlightControlStruct>(DEFINITIONS.FlightControls);

                // Set up event handlers
                simConnect.OnRecvSimobjectDataBytype += SimConnect_OnRecvSimobjectDataBytype;

                Console.WriteLine("✓ Connected to MSFS via SimConnect");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Failed to connect to MSFS: {ex.Message}");
                return false;
            }
        }

        public void RequestData()
        {
            simConnect?.RequestDataOnSimObjectType(DATA_REQUESTS.REQUEST_1, DEFINITIONS.FlightControls, 0, SIMCONNECT_SIMOBJECT_TYPE.USER);
        }

        public void ReceiveMessage()
        {
            simConnect?.ReceiveMessage();
        }

        private void SimConnect_OnRecvSimobjectDataBytype(SimConnect sender, SIMCONNECT_RECV_SIMOBJECT_DATA_BYTYPE data)
        {
            if (data.dwRequestID == (uint)DATA_REQUESTS.REQUEST_1)
            {
                var controlData = (FlightControlStruct)data.dwData[0];

                var flightData = new FlightControlData
                {
                    Aileron = controlData.aileron,
                    Elevator = controlData.elevator,
                    Rudder = controlData.rudder,
                    Throttle = controlData.throttle,
                    Latitude = controlData.latitude,
                    Longitude = controlData.longitude,
                    Altitude = controlData.altitude,
                    Heading = controlData.heading,
                    Pitch = controlData.pitch,
                    Bank = controlData.bank
                };

                OnDataReceived?.Invoke(this, flightData);
            }
        }

        public void SetControlData(FlightControlData data)
        {
            // Write control inputs back to sim
            simConnect?.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER,
                DEFINITIONS.FlightControls,
                (uint)(data.Aileron * 16384),
                NOTIFICATION_GROUPS.GROUP0,
                SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }

        private enum NOTIFICATION_GROUPS
        {
            GROUP0,
        }

        public void Disconnect()
        {
            simConnect?.Dispose();
            simConnect = null;
        }
    }

    // Master client - reads controls and broadcasts
    public class MasterClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocketServer? wsServer;
        private FlightControlData? lastData;

        public void Start()
        {
            Console.WriteLine("\n[MASTER MODE - Pilot Flying]");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            // Start WebSocket server
            wsServer = new WebSocketServer("ws://0.0.0.0:8080");
            wsServer.AddWebSocketService<CopilotService>("/copilot");
            wsServer.Start();
            Console.WriteLine("✓ WebSocket server started on ws://localhost:8080/copilot");

            simConnect.OnDataReceived += (sender, data) =>
            {
                lastData = data;
                BroadcastData(data);
            };

            Console.WriteLine("\n📡 Broadcasting your controls...");
            Console.WriteLine("Press ESC to stop\n");

            // Main loop
            while (!(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape))
            {
                simConnect.RequestData();
                simConnect.ReceiveMessage();
                Thread.Sleep(50); // ~20Hz update rate
            }

            wsServer.Stop();
            simConnect.Disconnect();
        }

        private void BroadcastData(FlightControlData data)
        {
            var json = JsonConvert.SerializeObject(data);
            wsServer?.WebSocketServices["/copilot"].Sessions.Broadcast(json);
        }
    }

    // WebSocket service
    public class CopilotService : WebSocketBehavior
    {
        protected override void OnOpen()
        {
            Console.WriteLine($"✓ Slave connected: {ID}");
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Console.WriteLine($"✗ Slave disconnected: {ID}");
        }
    }

    // Slave client - receives controls and applies them
    public class SlaveClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocket? ws;

        public void Start()
        {
            Console.WriteLine("\n[SLAVE MODE - Pilot Monitoring]");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            Console.Write("Enter master IP address (or 'localhost'): ");
            var ip = Console.ReadLine();

            ws = new WebSocket($"ws://{ip}:8080/copilot");

            ws.OnMessage += (sender, e) =>
            {
                var data = JsonConvert.DeserializeObject<FlightControlData>(e.Data);
                if (data != null)
                {
                    Console.WriteLine($"Aileron: {data.Aileron:F2} | Elevator: {data.Elevator:F2} | Alt: {data.Altitude:F0}ft");
                    simConnect.SetControlData(data);
                }
            };

            ws.OnOpen += (sender, e) =>
            {
                Console.WriteLine("✓ Connected to master");
            };

            ws.OnError += (sender, e) =>
            {
                Console.WriteLine($"✗ Connection error: {e.Message}");
            };

            ws.Connect();

            Console.WriteLine("\n📡 Receiving controls from master...");
            Console.WriteLine("Press ESC to stop\n");

            while (!(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape))
            {
                simConnect.ReceiveMessage();
                Thread.Sleep(50);
            }

            ws.Close();
            simConnect.Disconnect();
        }
    }
}
