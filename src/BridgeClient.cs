using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MSFSCopilot
{
    // Client to communicate with x86 SimConnect Bridge
    public class BridgeClient : IDisposable
    {
        private Process? bridgeProcess;
        private NamedPipeClientStream? pipeClient;
        private bool isConnected = false;
        private readonly string bridgePath;

        public BridgeClient()
        {
            // Try multiple possible paths for the bridge executable
            var possiblePaths = new[]
            {
                // From bin/Release/net6.0 (when running built exe)
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "bridge", "bin", "Release", "net6.0", "SimConnectBridge.exe")),
                // From project root
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bridge", "bin", "Release", "net6.0", "SimConnectBridge.exe")),
                // Relative to current directory
                Path.GetFullPath("bridge\\bin\\Release\\net6.0\\SimConnectBridge.exe")
            };

            // Find the first path that exists
            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    bridgePath = path;
                    return;
                }
            }

            // Default to first path even if not found (will show error later)
            bridgePath = possiblePaths[0];
        }

        public async Task<bool> ConnectAsync(bool autoStart = false)
        {
            try
            {
                // First, try to connect to an already-running bridge
                Console.WriteLine("Attempting to connect to existing bridge...");
                pipeClient = new NamedPipeClientStream(".", "MSFSCopilotBridge", PipeDirection.InOut);

                try
                {
                    await pipeClient.ConnectAsync(1000); // Try for 1 second
                    Console.WriteLine("Connected to existing bridge!");

                    // Verify with ping
                    var pingResponse = await SendCommandAsync(new { action = "ping" });
                    if (pingResponse?.status?.ToString() == "ok")
                    {
                        isConnected = true;
                        return true;
                    }
                }
                catch (TimeoutException)
                {
                    // No existing bridge, try to start one if autoStart is enabled
                    pipeClient.Dispose();
                    pipeClient = null;

                    if (!autoStart)
                    {
                        Console.WriteLine("No running bridge found.");
                        Console.WriteLine("Please start the bridge first: run-bridge.bat");
                        return false;
                    }
                }

                // Auto-start bridge
                Console.WriteLine($"Starting SimConnect Bridge from: {bridgePath}");

                if (!File.Exists(bridgePath))
                {
                    Console.WriteLine($"ERROR: Bridge executable not found at: {bridgePath}");
                    Console.WriteLine("Please build the bridge project first:");
                    Console.WriteLine("  cd bridge");
                    Console.WriteLine("  dotnet build --configuration Release");
                    return false;
                }

                bridgeProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = bridgePath,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = false
                    }
                };

                bridgeProcess.OutputDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                        Console.WriteLine($"[Bridge] {e.Data}");
                };

                bridgeProcess.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                        Console.WriteLine($"[Bridge Error] {e.Data}");
                };

                bridgeProcess.Start();
                bridgeProcess.BeginOutputReadLine();
                bridgeProcess.BeginErrorReadLine();

                Console.WriteLine("Bridge process started, connecting to pipe...");

                // Wait a moment for bridge to start
                await Task.Delay(1000);

                // Connect to named pipe
                pipeClient = new NamedPipeClientStream(".", "MSFSCopilotBridge", PipeDirection.InOut);
                await pipeClient.ConnectAsync(5000);

                Console.WriteLine("Connected to SimConnect Bridge!");

                // Wait for connection confirmation
                var response = await SendCommandAsync(new { action = "ping" });
                if (response?.status?.ToString() == "ok")
                {
                    isConnected = true;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect to bridge: {ex.Message}");
                return false;
            }
        }

        public async Task<dynamic?> ReadFlightDataAsync()
        {
            if (!isConnected || pipeClient == null)
                return null;

            try
            {
                var response = await SendCommandAsync(new { action = "read" });
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Read error: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> WriteFlightDataAsync(double aileron, double elevator, double rudder, double throttle)
        {
            if (!isConnected || pipeClient == null)
                return false;

            try
            {
                var command = new
                {
                    action = "write",
                    data = new
                    {
                        aileronPosition = aileron,
                        elevatorPosition = elevator,
                        rudderPosition = rudder,
                        throttlePosition = throttle,
                        // Position data will be 0 if not provided
                        latitude = 0.0,
                        longitude = 0.0,
                        altitude = 0.0,
                        heading = 0.0,
                        pitch = 0.0,
                        bank = 0.0,
                        airspeed = 0.0,
                        verticalSpeed = 0.0
                    }
                };

                var response = await SendCommandAsync(command);
                return response?.status?.ToString() == "ok";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Write error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Write complete flight data including position (for shared cockpit)
        /// </summary>
        public async Task<bool> WriteCompleteDataAsync(FlightControlData data)
        {
            if (!isConnected || pipeClient == null)
                return false;

            try
            {
                var command = new
                {
                    action = "write",
                    data = new
                    {
                        // Controls
                        aileronPosition = data.Aileron,
                        elevatorPosition = data.Elevator,
                        rudderPosition = data.Rudder,
                        throttlePosition = data.Throttle,
                        // Position (for shared cockpit)
                        latitude = data.Latitude,
                        longitude = data.Longitude,
                        altitude = data.Altitude,
                        heading = data.Heading,
                        pitch = data.Pitch,
                        bank = data.Bank,
                        airspeed = 0.0,
                        verticalSpeed = 0.0
                    }
                };

                var response = await SendCommandAsync(command);
                return response?.status?.ToString() == "ok";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Write error: {ex.Message}");
                return false;
            }
        }

        private async Task<dynamic?> SendCommandAsync(object command)
        {
            if (pipeClient == null || !pipeClient.IsConnected)
                return null;

            try
            {
                // Send command
                string json = JsonConvert.SerializeObject(command);
                byte[] data = Encoding.UTF8.GetBytes(json);
                await pipeClient.WriteAsync(data, 0, data.Length);
                await pipeClient.FlushAsync();

                // Read response
                byte[] buffer = new byte[4096];
                int bytesRead = await pipeClient.ReadAsync(buffer, 0, buffer.Length);

                if (bytesRead > 0)
                {
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    return JsonConvert.DeserializeObject<dynamic>(response);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Send command error: {ex.Message}");
                return null;
            }
        }

        public void Dispose()
        {
            isConnected = false;

            if (pipeClient != null)
            {
                pipeClient.Dispose();
                pipeClient = null;
            }

            if (bridgeProcess != null && !bridgeProcess.HasExited)
            {
                try
                {
                    bridgeProcess.Kill();
                    bridgeProcess.WaitForExit(2000);
                }
                catch { }

                bridgeProcess.Dispose();
                bridgeProcess = null;
            }
        }
    }
}
