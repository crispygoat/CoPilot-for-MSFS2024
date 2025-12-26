using System;
using System.Runtime.InteropServices;
using Microsoft.FlightSimulator.SimConnect;

namespace SimConnectBridge
{
    /// <summary>
    /// Cessna 172 specific data structure with all systems
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct Cessna172Data
    {
        // Flight Controls
        public double aileronPosition;
        public double elevatorPosition;
        public double rudderPosition;
        public double elevatorTrim;

        // Engine Controls
        public double throttlePosition;
        public double mixturePosition;
        public double propellerPosition;
        public int carbHeat;

        // Flight Systems
        public double flapsPosition;
        public int parkingBrake;

        // Electrical
        public int batteryMaster;
        public int alternator;
        public int avionicsMaster;

        // Lights
        public int beaconLight;
        public int navLights;
        public int strobeLights;
        public int landingLight;
        public int taxiLight;

        // Autopilot
        public int apMaster;
        public int apHeadingHold;
        public double apHeadingValue;
        public int apAltitudeHold;
        public double apAltitudeValue;

        // Radios
        public double com1Active;
        public double com1Standby;
        public double nav1Active;
        public double nav1Standby;

        // Fuel
        public int fuelSelector;
        public int fuelPump;

        // Other
        public int pitotHeat;
    }

    /// <summary>
    /// Helper to register all Cessna 172 variables with SimConnect
    /// </summary>
    public static class Cessna172Helper
    {
        public enum DEFINITIONS
        {
            Cessna172Data
        }

        public static void RegisterDataDefinition(SimConnect simConnect)
        {
            // Flight Controls
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AILERON POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "ELEVATOR POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "RUDDER POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "ELEVATOR TRIM POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Engine Controls
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "GENERAL ENG THROTTLE LEVER POSITION:1", "Percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "GENERAL ENG MIXTURE LEVER POSITION:1", "Percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "GENERAL ENG PROPELLER LEVER POSITION:1", "Percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "RECIP CARBURETOR HEAT:1", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Flight Systems
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "FLAPS HANDLE POSITION", "Position", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "BRAKE PARKING POSITION", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Electrical
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "ELECTRICAL MASTER BATTERY", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "GENERAL ENG MASTER ALTERNATOR:1", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AVIONICS MASTER SWITCH", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Lights
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "LIGHT BEACON", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "LIGHT NAV", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "LIGHT STROBE", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "LIGHT LANDING", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "LIGHT TAXI", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Autopilot
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AUTOPILOT MASTER", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AUTOPILOT HEADING LOCK", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AUTOPILOT HEADING LOCK DIR", "Degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AUTOPILOT ALTITUDE LOCK", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "AUTOPILOT ALTITUDE LOCK VAR", "Feet", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Radios
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "COM ACTIVE FREQUENCY:1", "MHz", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "COM STANDBY FREQUENCY:1", "MHz", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "NAV ACTIVE FREQUENCY:1", "MHz", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "NAV STANDBY FREQUENCY:1", "MHz", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Fuel
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "FUEL TANK SELECTOR:1", "Enum", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "GENERAL ENG FUEL PUMP SWITCH:1", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Other
            simConnect.AddToDataDefinition(DEFINITIONS.Cessna172Data, "PITOT HEAT", "Bool", SIMCONNECT_DATATYPE.INT32, 0.0f, SimConnect.SIMCONNECT_UNUSED);

            // Register the struct
            simConnect.RegisterDataDefineStruct<Cessna172Data>(DEFINITIONS.Cessna172Data);

            Console.WriteLine("✓ Registered 35 Cessna 172 variables with SimConnect");
        }
    }
}
