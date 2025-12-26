using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebSocketSharp;

namespace MSFSCopilot
{
    // Bridge-based Slave client - receives controls and applies them
    public class BridgeSlaveClient : IDisposable
    {
        private BridgeSimConnectClient? simConnect;
        private WebSocket? ws;
        private bool isRunning = false;

        public async Task StartAsync()
        {
            Console.WriteLine("\n[SLAVE MODE - Pilot Monitoring]");
            Console.WriteLine("Using SimConnect Bridge architecture...\n");

            Console.Write("Enter master IP address (or 'localhost'): ");
            var ip = Console.ReadLine();

            Console.WriteLine("\nConnecting to SimConnect bridge...");
            simConnect = new BridgeSimConnectClient();

            if (!await simConnect.ConnectAsync())
            {
                Console.WriteLine("⚠ Warning: Could not connect to bridge.");
                Console.WriteLine("This is OK for one-way mode - slave will apply controls via master's bridge.");
                Console.WriteLine();
            }

            ws = new WebSocket($"ws://{ip}:8080/copilot");

            ws.OnMessage += async (sender, e) =>
            {
                try
                {
                    var data = JsonConvert.DeserializeObject<FlightControlData>(e.Data);
                    if (data != null)
                    {
                        Console.WriteLine($"Aileron: {data.Aileron:F2} | Elevator: {data.Elevator:F2} | Alt: {data.Altitude:F0}ft");
                        await simConnect.SetControlDataAsync(data);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Receive error: {ex.Message}");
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

            isRunning = true;

            // Keep running until ESC
            await Task.Run(() =>
            {
                while (isRunning && !(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape))
                {
                    Thread.Sleep(100);
                }
            });

            Dispose();
        }

        public void Dispose()
        {
            isRunning = false;
            ws?.Close();
            simConnect?.Dispose();
        }
    }
}
