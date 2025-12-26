using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.FlightSimulator.SimConnect;
using Newtonsoft.Json;

namespace SimConnectBridge
{
    // Bridge between x64 main app and x86 SimConnect DLL
    class Program
    {
        private static SimConnect? simConnect;
        private static NamedPipeServerStream? pipeServer;
        private static bool isConnected = false;
        private static readonly object lockObject = new object();

        private enum DEFINITIONS
        {
            FlightData
        }

        private enum DATA_REQUESTS
        {
            REQUEST_1
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        struct FlightData
        {
            // Control inputs
            public double aileronPosition;
            public double elevatorPosition;
            public double rudderPosition;
            public double throttlePosition;

            // Position data for shared cockpit
            public double latitude;
            public double longitude;
            public double altitude;
            public double heading;
            public double pitch;
            public double bank;

            // Velocity data
            public double airspeed;
            public double verticalSpeed;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("SimConnect Bridge (x86) Starting...");

            try
            {
                // Create named pipe server
                pipeServer = new NamedPipeServerStream("MSFSCopilotBridge",
                    PipeDirection.InOut,
                    1,
                    PipeTransmissionMode.Message);

                Console.WriteLine("Waiting for main app connection...");
                pipeServer.WaitForConnection();
                Console.WriteLine("Connected to main app!");

                // Don't initialize SimConnect yet - wait for first command
                // This allows the bridge to start even if MSFS isn't running
                Console.WriteLine("Ready to receive commands...");

                // Start listening for commands
                ListenForCommands();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Bridge error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            finally
            {
                CleanUp();
            }
        }

        private static void InitSimConnect()
        {
            try
            {
                simConnect = new SimConnect("MSFS Copilot Bridge", IntPtr.Zero, 0, null, 0);

                // Register data definition - Control inputs
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "AILERON POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "ELEVATOR POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "RUDDER POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "GENERAL ENG THROTTLE LEVER POSITION:1", "Percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

                // Position data for shared cockpit
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE LATITUDE", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE LONGITUDE", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE ALTITUDE", "Feet", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE HEADING DEGREES TRUE", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE PITCH DEGREES", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE BANK DEGREES", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

                // Velocity data
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "AIRSPEED INDICATED", "Knots", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                simConnect.AddToDataDefinition(DEFINITIONS.FlightData, "VERTICAL SPEED", "Feet per second", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

                simConnect.RegisterDataDefineStruct<FlightData>(DEFINITIONS.FlightData);

                Console.WriteLine("✓ Registered 12 variables with SimConnect (controls + position)");

                // Setup event handlers
                simConnect.OnRecvOpen += Simconnect_OnRecvOpen;
                simConnect.OnRecvQuit += Simconnect_OnRecvQuit;
                simConnect.OnRecvSimobjectData += Simconnect_OnRecvSimobjectData;
                simConnect.OnRecvException += Simconnect_OnRecvException;

                isConnected = true;
                SendResponse(new { status = "connected", message = "SimConnect initialized" });
                Console.WriteLine("SimConnect initialized successfully!");

                // Start message pump
                Thread messageThread = new Thread(MessagePump);
                messageThread.IsBackground = true;
                messageThread.Start();
            }
            catch (Exception ex)
            {
                SendResponse(new { status = "error", message = $"SimConnect init failed: {ex.Message}" });
                throw;
            }
        }

        private static void MessagePump()
        {
            while (isConnected && simConnect != null)
            {
                try
                {
                    simConnect.ReceiveMessage();
                    Thread.Sleep(1);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Message pump error: {ex.Message}");
                    break;
                }
            }
        }

        private static void ListenForCommands()
        {
            byte[] buffer = new byte[4096];

            while (pipeServer != null && pipeServer.IsConnected)
            {
                try
                {
                    int bytesRead = pipeServer.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        ProcessCommand(message);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Pipe read error: {ex.Message}");
                    break;
                }
            }
        }

        private static void ProcessCommand(string message)
        {
            try
            {
                Console.WriteLine($"Received command: {message}");

                var command = JsonConvert.DeserializeObject<dynamic>(message);
                string? action = command?.action?.ToString();

                if (action == null)
                {
                    SendResponse(new { status = "error", message = "No action specified" });
                    return;
                }

                Console.WriteLine($"Processing action: {action}");

                switch (action)
                {
                    case "ping":
                        SendResponse(new { status = "ok", message = "pong" });
                        break;

                    case "read":
                        // Initialize SimConnect if needed
                        if (!isConnected)
                        {
                            Console.WriteLine("Initializing SimConnect...");
                            InitSimConnect();
                        }
                        ReadFlightData();
                        break;

                    case "write":
                        // Initialize SimConnect if needed
                        if (!isConnected)
                        {
                            Console.WriteLine("Initializing SimConnect...");
                            InitSimConnect();
                        }
                        WriteFlightData(command);
                        break;

                    default:
                        SendResponse(new { status = "error", message = $"Unknown action: {action}" });
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Command processing error: {ex.Message}");
                SendResponse(new { status = "error", message = ex.Message });
            }
        }

        private static void ReadFlightData()
        {
            if (simConnect != null && isConnected)
            {
                simConnect.RequestDataOnSimObject(DATA_REQUESTS.REQUEST_1,
                    DEFINITIONS.FlightData,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER,
                    SIMCONNECT_PERIOD.ONCE,
                    SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT,
                    0, 0, 0);
            }
        }

        private static void WriteFlightData(dynamic command)
        {
            if (simConnect != null && isConnected)
            {
                FlightData data = new FlightData
                {
                    // Control inputs
                    aileronPosition = command.data.aileronPosition,
                    elevatorPosition = command.data.elevatorPosition,
                    rudderPosition = command.data.rudderPosition,
                    throttlePosition = command.data.throttlePosition,

                    // Position data (for teleporting slave to master's position)
                    latitude = command.data.latitude,
                    longitude = command.data.longitude,
                    altitude = command.data.altitude,
                    heading = command.data.heading,
                    pitch = command.data.pitch,
                    bank = command.data.bank,

                    // Velocity
                    airspeed = command.data.airspeed,
                    verticalSpeed = command.data.verticalSpeed
                };

                simConnect.SetDataOnSimObject(DEFINITIONS.FlightData,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER,
                    SIMCONNECT_DATA_SET_FLAG.DEFAULT,
                    data);

                SendResponse(new { status = "ok", message = "Data written" });
            }
        }

        private static void SendResponse(object response)
        {
            try
            {
                if (pipeServer != null && pipeServer.IsConnected)
                {
                    string json = JsonConvert.SerializeObject(response);
                    byte[] data = Encoding.UTF8.GetBytes(json);
                    pipeServer.Write(data, 0, data.Length);
                    pipeServer.Flush();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Send response error: {ex.Message}");
            }
        }

        // SimConnect event handlers
        private static void Simconnect_OnRecvOpen(SimConnect sender, SIMCONNECT_RECV_OPEN data)
        {
            Console.WriteLine("SimConnect connection opened");
        }

        private static void Simconnect_OnRecvQuit(SimConnect sender, SIMCONNECT_RECV data)
        {
            Console.WriteLine("MSFS has exited");
            isConnected = false;
        }

        private static void Simconnect_OnRecvSimobjectData(SimConnect sender, SIMCONNECT_RECV_SIMOBJECT_DATA data)
        {
            if (data.dwRequestID == (uint)DATA_REQUESTS.REQUEST_1)
            {
                FlightData flightData = (FlightData)data.dwData[0];
                SendResponse(new
                {
                    status = "data",
                    data = new
                    {
                        aileronPosition = flightData.aileronPosition,
                        elevatorPosition = flightData.elevatorPosition,
                        rudderPosition = flightData.rudderPosition,
                        throttlePosition = flightData.throttlePosition
                    }
                });
            }
        }

        private static void Simconnect_OnRecvException(SimConnect sender, SIMCONNECT_RECV_EXCEPTION data)
        {
            Console.WriteLine($"SimConnect exception: {data.dwException}");
        }

        private static void CleanUp()
        {
            isConnected = false;

            if (simConnect != null)
            {
                simConnect.Dispose();
                simConnect = null;
            }

            if (pipeServer != null)
            {
                pipeServer.Dispose();
                pipeServer = null;
            }
        }
    }
}
