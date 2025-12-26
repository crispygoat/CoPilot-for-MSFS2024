using System;
using System.Threading.Tasks;

namespace MSFSCopilot
{
    /// <summary>
    /// SimConnect client that uses the bridge architecture
    /// Compatible interface with the original SimConnectClient
    /// </summary>
    public class BridgeSimConnectClient : IDisposable
    {
        private BridgeClient? bridge;
        private bool isConnected = false;
        private System.Threading.Timer? pollTimer;

        public event EventHandler<FlightControlData>? OnDataReceived;

        public async Task<bool> ConnectAsync()
        {
            try
            {
                bridge = new BridgeClient();

                // Try to connect to existing bridge, or auto-start it
                bool connected = await bridge.ConnectAsync(autoStart: true);

                if (connected)
                {
                    isConnected = true;
                    Console.WriteLine("✓ Connected to MSFS via SimConnect Bridge");
                    return true;
                }
                else
                {
                    Console.WriteLine("✗ Failed to connect to SimConnect Bridge");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Failed to connect to MSFS: {ex.Message}");
                return false;
            }
        }

        public void StartPolling(int intervalMs = 50)
        {
            if (!isConnected || bridge == null)
                return;

            // Start polling timer
            pollTimer = new System.Threading.Timer(async _ =>
            {
                await PollDataAsync();
            }, null, 0, intervalMs);
        }

        public void StopPolling()
        {
            pollTimer?.Dispose();
            pollTimer = null;
        }

        private async Task PollDataAsync()
        {
            if (!isConnected || bridge == null)
                return;

            try
            {
                var response = await bridge.ReadFlightDataAsync();

                if (response != null && response.status?.ToString() == "data")
                {
                    var data = response.data;

                    var flightData = new FlightControlData
                    {
                        // Controls
                        Aileron = data.aileronPosition,
                        Elevator = data.elevatorPosition,
                        Rudder = data.rudderPosition,
                        Throttle = data.throttlePosition,
                        // Position (for shared cockpit)
                        Latitude = data.latitude,
                        Longitude = data.longitude,
                        Altitude = data.altitude,
                        Heading = data.heading,
                        Pitch = data.pitch,
                        Bank = data.bank
                    };

                    OnDataReceived?.Invoke(this, flightData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Poll error: {ex.Message}");
            }
        }

        public async Task SetControlDataAsync(FlightControlData data)
        {
            if (!isConnected || bridge == null)
                return;

            try
            {
                // Use complete data write to include position (for shared cockpit)
                await bridge.WriteCompleteDataAsync(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Write error: {ex.Message}");
            }
        }

        public void Dispose()
        {
            StopPolling();
            isConnected = false;
            bridge?.Dispose();
            bridge = null;
        }
    }
}
