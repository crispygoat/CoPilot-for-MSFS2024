using Microsoft.FlightSimulator.SimConnect;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace MSFSCopilot.RoleSwap
{
    /// <summary>
    /// Role-based control where only one person flies at a time
    /// Press F1 to swap Pilot Flying (PF) and Pilot Monitoring (PM) roles
    /// </summary>
    public enum Role
    {
        PilotFlying,      // Currently flying
        PilotMonitoring   // Currently watching
    }

    public class RoleSwapMessage
    {
        public string Type { get; set; } = "";
        public FlightControlData? FlightData { get; set; }
        public bool RequestSwap { get; set; }
        public bool ConfirmSwap { get; set; }
    }

    public class RoleSwapMasterClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocketServer? wsServer;
        private Role currentRole = Role.PilotFlying; // Master starts as PF
        private DateTime lastSwapTime = DateTime.MinValue;

        public void Start()
        {
            Console.WriteLine("\n[ROLE-BASED CONTROL - Player 1]");
            Console.WriteLine("Press F1 to swap roles between Pilot Flying and Pilot Monitoring\n");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            // Start WebSocket server
            wsServer = new WebSocketServer("ws://0.0.0.0:8080");
            wsServer.AddWebSocketService<RoleSwapService>("/copilot", () =>
                new RoleSwapService(OnRemoteMessage));
            wsServer.Start();
            Console.WriteLine("✓ WebSocket server started on ws://localhost:8080/copilot");

            simConnect.OnDataReceived += (sender, data) =>
            {
                // Only send if we're Pilot Flying
                if (currentRole == Role.PilotFlying)
                {
                    SendFlightData(data);
                }
            };

            DisplayRoleStatus();

            Console.WriteLine("\n📡 Ready for role-based operations...");
            Console.WriteLine("Press ESC to stop\n");

            // Main loop with keyboard monitoring
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.F1)
                    {
                        RequestRoleSwap();
                    }
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        break;
                    }
                }

                simConnect.RequestData();
                simConnect.ReceiveMessage();
                Thread.Sleep(50);
            }

            wsServer.Stop();
            simConnect.Disconnect();
        }

        private void OnRemoteMessage(RoleSwapMessage message)
        {
            if (message.Type == "flight_data" && currentRole == Role.PilotMonitoring)
            {
                // We're PM, so apply controls from PF
                if (message.FlightData != null)
                {
                    simConnect.SetControlData(message.FlightData);
                }
            }
            else if (message.Type == "swap_request")
            {
                // Other player wants to swap
                Console.WriteLine("\n⚠️  Player 2 requested role swap!");
                Console.WriteLine("Press F1 to confirm, or ignore to decline");
                Console.Beep(800, 200);
            }
            else if (message.Type == "swap_confirm")
            {
                // Swap confirmed by other player
                SwapRoles();
            }
        }

        private void RequestRoleSwap()
        {
            var timeSinceLastSwap = (DateTime.Now - lastSwapTime).TotalSeconds;
            if (timeSinceLastSwap < 3)
            {
                Console.WriteLine("⚠️  Wait a moment before swapping again...");
                return;
            }

            if (currentRole == Role.PilotFlying)
            {
                // We're PF, ask PM to take over
                SendMessage(new RoleSwapMessage { Type = "swap_request" });
                Console.WriteLine("\n📞 Requesting role swap from Player 2...");
                Console.WriteLine("Waiting for confirmation...");
            }
            else
            {
                // We're PM, confirm the swap
                SendMessage(new RoleSwapMessage { Type = "swap_confirm" });
                SwapRoles();
            }
        }

        private void SwapRoles()
        {
            currentRole = currentRole == Role.PilotFlying
                ? Role.PilotMonitoring
                : Role.PilotFlying;

            lastSwapTime = DateTime.Now;
            Console.Beep(1000, 100);
            Console.Beep(1200, 100);

            DisplayRoleStatus();
            Console.WriteLine($"✓ Role swap complete at {DateTime.Now:HH:mm:ss}\n");
        }

        private void DisplayRoleStatus()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");

            if (currentRole == Role.PilotFlying)
            {
                Console.WriteLine("║  YOU ARE: PILOT FLYING (PF) ✈️         ║");
                Console.WriteLine("║  OTHER:   Pilot Monitoring (PM)       ║");
                Console.WriteLine("║  YOU have control of the aircraft     ║");
            }
            else
            {
                Console.WriteLine("║  YOU ARE: Pilot Monitoring (PM) 👁️      ║");
                Console.WriteLine("║  OTHER:   PILOT FLYING (PF) ✈️         ║");
                Console.WriteLine("║  OTHER has control of the aircraft    ║");
            }

            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Controls:");
            Console.WriteLine("  F1  - Request role swap");
            Console.WriteLine("  ESC - Exit");
            Console.WriteLine();
        }

        private void SendFlightData(FlightControlData data)
        {
            var message = new RoleSwapMessage
            {
                Type = "flight_data",
                FlightData = data
            };
            SendMessage(message);
        }

        private void SendMessage(RoleSwapMessage message)
        {
            var json = JsonConvert.SerializeObject(message);
            wsServer?.WebSocketServices["/copilot"].Sessions.Broadcast(json);
        }
    }

    public class RoleSwapService : WebSocketBehavior
    {
        private Action<RoleSwapMessage>? onMessage;

        public RoleSwapService(Action<RoleSwapMessage>? onMessage = null)
        {
            this.onMessage = onMessage;
        }

        protected override void OnOpen()
        {
            Console.WriteLine($"✓ Player 2 connected: {ID}");
        }

        protected override void OnMessage(MessageEventArgs e)
        {
            try
            {
                var message = JsonConvert.DeserializeObject<RoleSwapMessage>(e.Data);
                if (message != null)
                {
                    onMessage?.Invoke(message);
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

    public class RoleSwapSlaveClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocket? ws;
        private Role currentRole = Role.PilotMonitoring; // Slave starts as PM
        private DateTime lastSwapTime = DateTime.MinValue;

        public void Start()
        {
            Console.WriteLine("\n[ROLE-BASED CONTROL - Player 2]");
            Console.WriteLine("Press F1 to swap roles between Pilot Flying and Pilot Monitoring\n");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            Console.Write("Enter Player 1's IP address (or 'localhost'): ");
            var ip = Console.ReadLine();

            ws = new WebSocket($"ws://{ip}:8080/copilot");

            ws.OnMessage += (sender, e) =>
            {
                try
                {
                    var message = JsonConvert.DeserializeObject<RoleSwapMessage>(e.Data);
                    if (message != null)
                    {
                        HandleMessage(message);
                    }
                }
                catch { }
            };

            ws.OnOpen += (sender, e) =>
            {
                Console.WriteLine("✓ Connected to Player 1");
                DisplayRoleStatus();
                Console.WriteLine("\n📡 Ready for role-based operations...");
                Console.WriteLine("Press ESC to stop\n");
            };

            ws.OnError += (sender, e) =>
            {
                Console.WriteLine($"✗ Connection error: {e.Message}");
            };

            ws.Connect();

            simConnect.OnDataReceived += (sender, data) =>
            {
                // Only send if we're Pilot Flying
                if (currentRole == Role.PilotFlying)
                {
                    SendFlightData(data);
                }
            };

            // Main loop with keyboard monitoring
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.F1)
                    {
                        RequestRoleSwap();
                    }
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        break;
                    }
                }

                simConnect.RequestData();
                simConnect.ReceiveMessage();
                Thread.Sleep(50);
            }

            ws?.Close();
            simConnect.Disconnect();
        }

        private void HandleMessage(RoleSwapMessage message)
        {
            if (message.Type == "flight_data" && currentRole == Role.PilotMonitoring)
            {
                // We're PM, so apply controls from PF
                if (message.FlightData != null)
                {
                    simConnect.SetControlData(message.FlightData);
                }
            }
            else if (message.Type == "swap_request")
            {
                // Other player wants to swap
                Console.WriteLine("\n⚠️  Player 1 requested role swap!");
                Console.WriteLine("Press F1 to confirm, or ignore to decline");
                Console.Beep(800, 200);
            }
            else if (message.Type == "swap_confirm")
            {
                // Swap confirmed by other player
                SwapRoles();
            }
        }

        private void RequestRoleSwap()
        {
            var timeSinceLastSwap = (DateTime.Now - lastSwapTime).TotalSeconds;
            if (timeSinceLastSwap < 3)
            {
                Console.WriteLine("⚠️  Wait a moment before swapping again...");
                return;
            }

            if (currentRole == Role.PilotFlying)
            {
                // We're PF, ask PM to take over
                SendMessage(new RoleSwapMessage { Type = "swap_request" });
                Console.WriteLine("\n📞 Requesting role swap from Player 1...");
                Console.WriteLine("Waiting for confirmation...");
            }
            else
            {
                // We're PM, confirm the swap
                SendMessage(new RoleSwapMessage { Type = "swap_confirm" });
                SwapRoles();
            }
        }

        private void SwapRoles()
        {
            currentRole = currentRole == Role.PilotFlying
                ? Role.PilotMonitoring
                : Role.PilotFlying;

            lastSwapTime = DateTime.Now;
            Console.Beep(1000, 100);
            Console.Beep(1200, 100);

            DisplayRoleStatus();
            Console.WriteLine($"✓ Role swap complete at {DateTime.Now:HH:mm:ss}\n");
        }

        private void DisplayRoleStatus()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");

            if (currentRole == Role.PilotFlying)
            {
                Console.WriteLine("║  YOU ARE: PILOT FLYING (PF) ✈️         ║");
                Console.WriteLine("║  OTHER:   Pilot Monitoring (PM)       ║");
                Console.WriteLine("║  YOU have control of the aircraft     ║");
            }
            else
            {
                Console.WriteLine("║  YOU ARE: Pilot Monitoring (PM) 👁️      ║");
                Console.WriteLine("║  OTHER:   PILOT FLYING (PF) ✈️         ║");
                Console.WriteLine("║  OTHER has control of the aircraft    ║");
            }

            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Controls:");
            Console.WriteLine("  F1  - Request role swap");
            Console.WriteLine("  ESC - Exit");
            Console.WriteLine();
        }

        private void SendFlightData(FlightControlData data)
        {
            var message = new RoleSwapMessage
            {
                Type = "flight_data",
                FlightData = data
            };
            SendMessage(message);
        }

        private void SendMessage(RoleSwapMessage message)
        {
            if (ws?.ReadyState == WebSocketState.Open)
            {
                var json = JsonConvert.SerializeObject(message);
                ws.Send(json);
            }
        }
    }
}
