using Microsoft.FlightSimulator.SimConnect;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace MSFSCopilot.SharedControl
{
    /// <summary>
    /// Shared control mode where both players can fly simultaneously
    /// Last input wins - like two people holding the same yoke
    /// </summary>
    public class SharedMasterClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocketServer? wsServer;
        private DateTime lastRemoteUpdate = DateTime.MinValue;
        private DateTime lastLocalUpdate = DateTime.MinValue;
        private FlightControlData? lastLocalData;

        public void Start()
        {
            Console.WriteLine("\n[SHARED CONTROL - Player 1]");
            Console.WriteLine("Both players can fly simultaneously!\n");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            // Start WebSocket server
            wsServer = new WebSocketServer("ws://0.0.0.0:8080");
            wsServer.AddWebSocketService<SharedCopilotService>("/copilot", () =>
                new SharedCopilotService(OnRemoteControlData));
            wsServer.Start();
            Console.WriteLine("✓ WebSocket server started on ws://localhost:8080/copilot");

            // Send local controls to remote
            simConnect.OnDataReceived += (sender, data) =>
            {
                lastLocalData = data;
                lastLocalUpdate = DateTime.Now;
                BroadcastData(data);
            };

            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║       SHARED CONTROL MODE              ║");
            Console.WriteLine("║  Both players can fly the aircraft     ║");
            Console.WriteLine("║  Last input wins (like shared yoke)    ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("📡 Sending and receiving controls...");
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

        private void OnRemoteControlData(FlightControlData data)
        {
            lastRemoteUpdate = DateTime.Now;

            // Apply remote controls to our sim
            // Only if remote data is newer than our last local update
            // This prevents feedback loops
            if ((DateTime.Now - lastLocalUpdate).TotalMilliseconds > 100)
            {
                simConnect.SetControlData(data);
                Console.WriteLine($"← Remote: Aileron {data.Aileron:F2} | Elevator {data.Elevator:F2}");
            }
        }

        private void BroadcastData(FlightControlData data)
        {
            var json = JsonConvert.SerializeObject(data);
            wsServer?.WebSocketServices["/copilot"].Sessions.Broadcast(json);

            // Show what we're sending
            if ((DateTime.Now - lastRemoteUpdate).TotalMilliseconds > 200)
            {
                Console.WriteLine($"→ Local:  Aileron {data.Aileron:F2} | Elevator {data.Elevator:F2}");
            }
        }
    }

    public class SharedCopilotService : WebSocketBehavior
    {
        private Action<FlightControlData>? onRemoteData;

        public SharedCopilotService(Action<FlightControlData>? onRemoteData = null)
        {
            this.onRemoteData = onRemoteData;
        }

        protected override void OnOpen()
        {
            Console.WriteLine($"✓ Player 2 connected: {ID}");
        }

        protected override void OnMessage(MessageEventArgs e)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<FlightControlData>(e.Data);
                if (data != null)
                {
                    onRemoteData?.Invoke(data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Console.WriteLine($"✗ Player 2 disconnected: {ID}");
        }
    }

    /// <summary>
    /// Slave in shared control mode - can also send controls
    /// </summary>
    public class SharedSlaveClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocket? ws;
        private DateTime lastRemoteUpdate = DateTime.MinValue;
        private DateTime lastLocalUpdate = DateTime.MinValue;

        public void Start()
        {
            Console.WriteLine("\n[SHARED CONTROL - Player 2]");
            Console.WriteLine("Both players can fly simultaneously!\n");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            Console.Write("Enter Player 1's IP address (or 'localhost'): ");
            var ip = Console.ReadLine();

            ws = new WebSocket($"ws://{ip}:8080/copilot");

            // Receive remote controls
            ws.OnMessage += (sender, e) =>
            {
                try
                {
                    var data = JsonConvert.DeserializeObject<FlightControlData>(e.Data);
                    if (data != null)
                    {
                        lastRemoteUpdate = DateTime.Now;

                        // Apply if we haven't moved locally recently
                        if ((DateTime.Now - lastLocalUpdate).TotalMilliseconds > 100)
                        {
                            simConnect.SetControlData(data);
                            Console.WriteLine($"← Remote: Aileron {data.Aileron:F2} | Elevator {data.Elevator:F2}");
                        }
                    }
                }
                catch { }
            };

            ws.OnOpen += (sender, e) =>
            {
                Console.WriteLine("✓ Connected to Player 1");
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║       SHARED CONTROL MODE              ║");
                Console.WriteLine("║  Both players can fly the aircraft     ║");
                Console.WriteLine("║  Last input wins (like shared yoke)    ║");
                Console.WriteLine("╚════════════════════════════════════════╝\n");
                Console.WriteLine("📡 Sending and receiving controls...");
                Console.WriteLine("Press ESC to stop\n");
            };

            ws.OnError += (sender, e) =>
            {
                Console.WriteLine($"✗ Connection error: {e.Message}");
            };

            ws.Connect();

            // Send local controls to Player 1
            simConnect.OnDataReceived += (sender, data) =>
            {
                lastLocalUpdate = DateTime.Now;

                if (ws?.ReadyState == WebSocketState.Open)
                {
                    var json = JsonConvert.SerializeObject(data);
                    ws.Send(json);

                    // Show what we're sending
                    if ((DateTime.Now - lastRemoteUpdate).TotalMilliseconds > 200)
                    {
                        Console.WriteLine($"→ Local:  Aileron {data.Aileron:F2} | Elevator {data.Elevator:F2}");
                    }
                }
            };

            // Main loop - both send and receive
            while (!(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape))
            {
                simConnect.RequestData();
                simConnect.ReceiveMessage();
                Thread.Sleep(50);
            }

            ws?.Close();
            simConnect.Disconnect();
        }
    }
}
