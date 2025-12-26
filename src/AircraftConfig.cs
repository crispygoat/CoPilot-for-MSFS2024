using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace MSFSCopilot
{
    /// <summary>
    /// Aircraft configuration loaded from YAML files
    /// </summary>
    public class AircraftConfig
    {
        public string Name { get; set; } = "";
        public string SupportLevel { get; set; } = "basic";
        public string Description { get; set; } = "";

        public List<SimVariable> FlightControls { get; set; } = new();
        public List<SimVariable> EngineControls { get; set; } = new();
        public List<SimVariable> FlightSystems { get; set; } = new();
        public List<SimVariable> Electrical { get; set; } = new();
        public List<SimVariable> Lights { get; set; } = new();
        public List<SimVariable> Autopilot { get; set; } = new();
        public List<SimVariable> Radios { get; set; } = new();
        public List<SimVariable> Fuel { get; set; } = new();
        public List<SimVariable> Other { get; set; } = new();

        /// <summary>
        /// Get all variables combined
        /// </summary>
        public List<SimVariable> GetAllVariables()
        {
            var all = new List<SimVariable>();
            all.AddRange(FlightControls);
            all.AddRange(EngineControls);
            all.AddRange(FlightSystems);
            all.AddRange(Electrical);
            all.AddRange(Lights);
            all.AddRange(Autopilot);
            all.AddRange(Radios);
            all.AddRange(Fuel);
            all.AddRange(Other);
            return all;
        }

        /// <summary>
        /// Check if this is full support
        /// </summary>
        public bool IsFullSupport => SupportLevel.ToLower() == "full";

        /// <summary>
        /// Load aircraft configuration from file
        /// </summary>
        public static AircraftConfig Load(string configPath)
        {
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(UnderscoredNamingConvention.Instance)
                .Build();

            var yaml = File.ReadAllText(configPath);
            return deserializer.Deserialize<AircraftConfig>(yaml);
        }

        /// <summary>
        /// Load configuration for specific aircraft or fallback to default
        /// </summary>
        public static AircraftConfig LoadForAircraft(string aircraftTitle)
        {
            // Normalize aircraft name for filename
            string safeFileName = aircraftTitle
                .ToLower()
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("_", "");

            // Try to find matching config
            string configsDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "..", "..", "..", "..", "configs", "aircraft"
            );
            configsDir = Path.GetFullPath(configsDir);

            if (Directory.Exists(configsDir))
            {
                var files = Directory.GetFiles(configsDir, "*.yaml");
                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file).ToLower();
                    if (safeFileName.Contains(fileName) || fileName.Contains(safeFileName))
                    {
                        Console.WriteLine($"✓ Loaded configuration: {file}");
                        return Load(file);
                    }
                }
            }

            // Fallback to default
            string defaultPath = Path.Combine(configsDir, "default.yaml");
            if (File.Exists(defaultPath))
            {
                Console.WriteLine($"⚠ Using default configuration (basic controls only)");
                return Load(defaultPath);
            }

            // Ultimate fallback - create minimal config
            Console.WriteLine("⚠ No configuration found, using minimal defaults");
            return CreateMinimalConfig();
        }

        private static AircraftConfig CreateMinimalConfig()
        {
            return new AircraftConfig
            {
                Name = "Unknown Aircraft",
                SupportLevel = "basic",
                Description = "Minimal flight controls only",
                FlightControls = new List<SimVariable>
                {
                    new SimVariable { Name = "Aileron", Simvar = "AILERON POSITION", Unit = "Position", Type = "FLOAT64" },
                    new SimVariable { Name = "Elevator", Simvar = "ELEVATOR POSITION", Unit = "Position", Type = "FLOAT64" },
                    new SimVariable { Name = "Rudder", Simvar = "RUDDER POSITION", Unit = "Position", Type = "FLOAT64" },
                },
                EngineControls = new List<SimVariable>
                {
                    new SimVariable { Name = "Throttle", Simvar = "GENERAL ENG THROTTLE LEVER POSITION:1", Unit = "Percent", Type = "FLOAT64" },
                }
            };
        }
    }

    /// <summary>
    /// Individual SimConnect variable definition
    /// </summary>
    public class SimVariable
    {
        public string Name { get; set; } = "";
        public string Simvar { get; set; } = "";
        public string Unit { get; set; } = "";
        public string Type { get; set; } = "FLOAT64";
    }
}
