using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WebSocketSharp.Server;

namespace MSFSCopilot
{
    // Bridge-based Master client - reads controls and broadcasts
    public class BridgeMasterClient : IDisposable
    {
        private BridgeSimConnectClient? simConnect;
        private WebSocketServer? wsServer;
        private FlightControlData? lastData;
        private bool isRunning = false;

        public async Task StartAsync()
        {
            Console.WriteLine("\n[MASTER MODE - Pilot Flying]");
            Console.WriteLine("Using SimConnect Bridge architecture...\n");

            simConnect = new BridgeSimConnectClient();

            if (!await simConnect.ConnectAsync())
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

            // Start polling
            simConnect.StartPolling(50); // 20Hz

            Console.WriteLine("\n📡 Broadcasting your controls...");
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

        private void BroadcastData(FlightControlData data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                wsServer?.WebSocketServices["/copilot"].Sessions.Broadcast(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Broadcast error: {ex.Message}");
            }
        }

        public void Dispose()
        {
            isRunning = false;
            wsServer?.Stop();
            simConnect?.Dispose();
        }
    }
}
