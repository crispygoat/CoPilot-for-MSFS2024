using WebSocketSharp;
using Newtonsoft.Json;

namespace MSFSCopilot.Relay
{
    /// <summary>
    /// Client that connects through a relay server instead of direct connection
    /// This allows internet play without port forwarding
    /// </summary>
    public class RelayMasterClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocket? ws;
        private string? sessionCode;

        public void Start(string relayServerUrl = "ws://localhost:8080/relay")
        {
            Console.WriteLine("\n[RELAY MASTER MODE - Pilot Flying]");
            Console.WriteLine("Using relay server for internet connectivity\n");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            // Connect to relay server
            ws = new WebSocket(relayServerUrl);

            ws.OnOpen += (sender, e) =>
            {
                Console.WriteLine("✓ Connected to relay server");

                // Create a session
                ws.Send(JsonConvert.SerializeObject(new
                {
                    type = "create_session"
                }));
            };

            ws.OnMessage += (sender, e) =>
            {
                try
                {
                    var message = JsonConvert.DeserializeObject<dynamic>(e.Data);

                    if (message?.type == "session_created")
                    {
                        sessionCode = message.session_code;
                        Console.WriteLine($"\n╔════════════════════════════════════════╗");
                        Console.WriteLine($"║   SESSION CODE: {sessionCode}              ║");
                        Console.WriteLine($"╚════════════════════════════════════════╝");
                        Console.WriteLine($"\nShare this code with the other player!");
                        Console.WriteLine("They will enter it when they connect.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            };

            ws.OnError += (sender, e) =>
            {
                Console.WriteLine($"✗ Connection error: {e.Message}");
            };

            ws.Connect();

            simConnect.OnDataReceived += (sender, data) =>
            {
                if (ws?.ReadyState == WebSocketState.Open)
                {
                    ws.Send(JsonConvert.SerializeObject(new
                    {
                        type = "flight_data",
                        data = data
                    }));
                }
            };

            Console.WriteLine("\n📡 Broadcasting your controls...");
            Console.WriteLine("Press ESC to stop\n");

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

    public class RelaySlaveClient
    {
        private SimConnectClient simConnect = new SimConnectClient();
        private WebSocket? ws;

        public void Start(string relayServerUrl = "ws://localhost:8080/relay")
        {
            Console.WriteLine("\n[RELAY SLAVE MODE - Pilot Monitoring]");
            Console.WriteLine("Using relay server for internet connectivity\n");

            if (!simConnect.Connect())
            {
                Console.WriteLine("Make sure MSFS is running!");
                return;
            }

            Console.Write("Enter the SESSION CODE from the master: ");
            var sessionCode = Console.ReadLine()?.ToUpper().Trim();

            if (string.IsNullOrEmpty(sessionCode))
            {
                Console.WriteLine("Invalid session code!");
                return;
            }

            ws = new WebSocket(relayServerUrl);

            ws.OnOpen += (sender, e) =>
            {
                Console.WriteLine("✓ Connected to relay server");
                Console.WriteLine($"  Joining session: {sessionCode}");

                ws.Send(JsonConvert.SerializeObject(new
                {
                    type = "join_session",
                    session_code = sessionCode
                }));
            };

            ws.OnMessage += (sender, e) =>
            {
                try
                {
                    var message = JsonConvert.DeserializeObject<dynamic>(e.Data);

                    if (message?.type == "session_joined")
                    {
                        if (message.success == true)
                        {
                            Console.WriteLine("✓ Joined session successfully!");
                            Console.WriteLine("\n📡 Receiving controls from master...");
                            Console.WriteLine("Press ESC to stop\n");
                        }
                        else
                        {
                            Console.WriteLine($"✗ Failed to join: {message.error}");
                            Console.WriteLine("  Check the session code and try again.");
                        }
                    }
                    else if (message?.type == "flight_data")
                    {
                        var data = JsonConvert.DeserializeObject<FlightControlData>(
                            message.data.ToString());

                        if (data != null)
                        {
                            Console.WriteLine($"Aileron: {data.Aileron:F2} | Elevator: {data.Elevator:F2} | Alt: {data.Altitude:F0}ft");
                            simConnect.SetControlData(data);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            };

            ws.OnError += (sender, e) =>
            {
                Console.WriteLine($"✗ Connection error: {e.Message}");
            };

            ws.Connect();

            Console.WriteLine("\nPress ESC to stop\n");

            while (!(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape))
            {
                simConnect.ReceiveMessage();
                Thread.Sleep(50);
            }

            ws?.Close();
            simConnect.Disconnect();
        }
    }
}
