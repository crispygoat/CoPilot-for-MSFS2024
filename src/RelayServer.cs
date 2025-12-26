using WebSocketSharp;
using WebSocketSharp.Server;
using System.Collections.Concurrent;
using Newtonsoft.Json;

namespace MSFSCopilot.Relay
{
    /// <summary>
    /// Cloud relay server that allows internet connections without port forwarding
    /// Deploy this on a cloud server (AWS, Azure, DigitalOcean, etc.)
    /// </summary>
    public class RelayServer
    {
        private WebSocketServer? server;
        private ConcurrentDictionary<string, Session> sessions = new();

        public class Session
        {
            public string SessionCode { get; set; } = "";
            public string? MasterId { get; set; }
            public List<string> SlaveIds { get; set; } = new();
            public DateTime Created { get; set; } = DateTime.Now;
        }

        public void Start(int port = 8080)
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║    MSFS Copilot - Relay Server         ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();

            server = new WebSocketServer($"ws://0.0.0.0:{port}");
            server.AddWebSocketService<RelayService>("/relay", () => new RelayService(sessions));
            server.Start();

            Console.WriteLine($"✓ Relay server started on port {port}");
            Console.WriteLine($"  Public URL: ws://YOUR_SERVER_IP:{port}/relay");
            Console.WriteLine();
            Console.WriteLine("Sessions will be listed here:");
            Console.WriteLine();

            // Monitor sessions
            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(5000);
                    CleanupOldSessions();
                    DisplaySessions();
                }
            });

            Console.WriteLine("Press Enter to stop server...");
            Console.ReadLine();

            server.Stop();
        }

        private void CleanupOldSessions()
        {
            var expired = sessions.Where(s => (DateTime.Now - s.Value.Created).TotalMinutes > 120).ToList();
            foreach (var session in expired)
            {
                sessions.TryRemove(session.Key, out _);
                Console.WriteLine($"Cleaned up expired session: {session.Key}");
            }
        }

        private void DisplaySessions()
        {
            Console.SetCursorPosition(0, 8);
            Console.WriteLine("Active Sessions:".PadRight(60));
            Console.WriteLine("─────────────────────────────────────────".PadRight(60));

            if (sessions.IsEmpty)
            {
                Console.WriteLine("  No active sessions".PadRight(60));
            }
            else
            {
                foreach (var session in sessions)
                {
                    var masterStatus = session.Value.MasterId != null ? "✓ Master" : "○ Waiting";
                    var slaveCount = session.Value.SlaveIds.Count;
                    Console.WriteLine($"  [{session.Key}] {masterStatus} | {slaveCount} slave(s)".PadRight(60));
                }
            }
        }

        public class RelayService : WebSocketBehavior
        {
            private ConcurrentDictionary<string, Session> sessions;
            private string? sessionCode;
            private string? role; // "master" or "slave"

            public RelayService(ConcurrentDictionary<string, Session> sessions)
            {
                this.sessions = sessions;
            }

            protected override void OnOpen()
            {
                Console.WriteLine($"New connection: {ID}");
            }

            protected override void OnMessage(MessageEventArgs e)
            {
                try
                {
                    var message = JsonConvert.DeserializeObject<RelayMessage>(e.Data);

                    if (message == null) return;

                    switch (message.Type)
                    {
                        case "create_session":
                            HandleCreateSession(message);
                            break;

                        case "join_session":
                            HandleJoinSession(message);
                            break;

                        case "flight_data":
                            HandleFlightData(message);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling message: {ex.Message}");
                }
            }

            private void HandleCreateSession(RelayMessage message)
            {
                sessionCode = GenerateSessionCode();
                role = "master";

                var session = new Session
                {
                    SessionCode = sessionCode,
                    MasterId = ID
                };

                sessions[sessionCode] = session;

                Send(JsonConvert.SerializeObject(new
                {
                    type = "session_created",
                    session_code = sessionCode
                }));

                Console.WriteLine($"✓ Session created: {sessionCode} by {ID}");
            }

            private void HandleJoinSession(RelayMessage message)
            {
                sessionCode = message.SessionCode;
                role = "slave";

                if (sessions.TryGetValue(sessionCode, out var session))
                {
                    session.SlaveIds.Add(ID);

                    Send(JsonConvert.SerializeObject(new
                    {
                        type = "session_joined",
                        success = true
                    }));

                    Console.WriteLine($"✓ Slave {ID} joined session: {sessionCode}");
                }
                else
                {
                    Send(JsonConvert.SerializeObject(new
                    {
                        type = "session_joined",
                        success = false,
                        error = "Session not found"
                    }));
                }
            }

            private void HandleFlightData(RelayMessage message)
            {
                if (sessionCode == null || !sessions.TryGetValue(sessionCode, out var session))
                    return;

                // Master sends to all slaves
                if (role == "master")
                {
                    foreach (var slaveId in session.SlaveIds)
                    {
                        Sessions.SendTo(JsonConvert.SerializeObject(new
                        {
                            type = "flight_data",
                            data = message.Data
                        }), slaveId);
                    }
                }
            }

            protected override void OnClose(CloseEventArgs e)
            {
                Console.WriteLine($"Connection closed: {ID}");

                if (sessionCode != null && sessions.TryGetValue(sessionCode, out var session))
                {
                    if (role == "master" && session.MasterId == ID)
                    {
                        // Master disconnected, remove session
                        sessions.TryRemove(sessionCode, out _);
                        Console.WriteLine($"Session {sessionCode} closed (master left)");
                    }
                    else if (role == "slave")
                    {
                        session.SlaveIds.Remove(ID);
                    }
                }
            }

            private string GenerateSessionCode()
            {
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // No confusing chars
                var random = new Random();
                return new string(Enumerable.Range(0, 6)
                    .Select(_ => chars[random.Next(chars.Length)])
                    .ToArray());
            }
        }

        public class RelayMessage
        {
            public string Type { get; set; } = "";
            public string? SessionCode { get; set; }
            public object? Data { get; set; }
        }

        // Commented out - conflicts with main Program.cs
        // Uncomment if you want to run RelayServer standalone
        /*
        static void Main(string[] args)
        {
            var server = new RelayServer();
            server.Start(8080);
        }
        */
    }
}
