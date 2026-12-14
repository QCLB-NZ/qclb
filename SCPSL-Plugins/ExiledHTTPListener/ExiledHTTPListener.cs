using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.IO;
using Exiled.API.Features;
using Exiled.API.Enums;
using Exiled.API.Interfaces;
using Exiled.Events;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Newtonsoft.Json;

namespace ExiledHTTPListener
{
    public class PluginConfig : IConfig
    {
        public bool IsEnabled { get; set; }
        public bool Debug { get; set; }
        public int Port { get; set; }
        public string ApiKey { get; set; }
        public bool BindLocalOnly { get; set; }
        public string DatabaseType { get; set; }
        public string DatabasePath { get; set; }

        public PluginConfig()
        {
            IsEnabled = true;
            Debug = false;
            Port = 8888;
            ApiKey = "change-me-to-a-random-string";
            BindLocalOnly = false;
            DatabaseType = "json";
            DatabasePath = "";
        }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class ApiRequest
    {
        [JsonProperty("command")]
        public string Command = "";
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class ApiResponse
    {
        [JsonProperty("success")]
        public bool Success;

        [JsonProperty("result", NullValueHandling = NullValueHandling.Ignore)]
        public string Result;

        [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
        public string Error;
    }

    // === Database Models ===

    [JsonObject(MemberSerialization.OptOut)]
    public class PlayerRecord
    {
        [JsonProperty("steamid")]
        public string SteamID64;

        [JsonProperty("name")]
        public string LastKnownName;

        [JsonProperty("first_seen")]
        public long FirstSeen;

        [JsonProperty("last_seen")]
        public long LastSeen;

        [JsonProperty("badge_text")]
        public string BadgeText;

        [JsonProperty("badge_color")]
        public string BadgeColor;

        [JsonProperty("total_joins")]
        public int TotalJoins;
    }

    [JsonObject(MemberSerialization.OptOut)]
    public class BanRecord
    {
        [JsonProperty("id")]
        public string Id;

        [JsonProperty("steamid")]
        public string SteamID64;

        [JsonProperty("name")]
        public string PlayerName;

        [JsonProperty("reason")]
        public string Reason;

        [JsonProperty("duration")]
        public long DurationSeconds;

        [JsonProperty("issued_by")]
        public string IssuedBy;

        [JsonProperty("issued_at")]
        public long IssuedAt;

        [JsonProperty("expires_at")]
        public long ExpiresAt;

        [JsonProperty("active")]
        public bool IsActive;

        [JsonProperty("unbanned_at")]
        public long UnbannedAt;

        [JsonProperty("unbanned_by")]
        public string UnbannedBy;
    }

    [JsonObject(MemberSerialization.OptOut)]
    public class DatabaseStore
    {
        [JsonProperty("players")]
        public Dictionary<string, PlayerRecord> Players;

        [JsonProperty("bans")]
        public List<BanRecord> Bans;

        public DatabaseStore()
        {
            Players = new Dictionary<string, PlayerRecord>();
            Bans = new List<BanRecord>();
        }
    }

    // === Database Interface ===

    public interface IDatabaseProvider
    {
        PlayerRecord GetPlayer(string steamId64);
        void SavePlayer(PlayerRecord record);
        List<PlayerRecord> GetAllPlayers();

        void SaveBan(BanRecord ban);
        void DeactivateBan(string steamId64, string unbannedBy);
        List<BanRecord> GetAllBans();
        List<BanRecord> GetBansForPlayer(string steamId64);
        BanRecord GetActiveBanForPlayer(string steamId64);

        void Initialize();
        void Shutdown();
    }

    // === JSON Database Provider ===

    public class JsonDatabaseProvider : IDatabaseProvider
    {
        private readonly string _filePath;
        private readonly object _lock = new object();
        private DatabaseStore _store;
        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public JsonDatabaseProvider(string filePath)
        {
            _filePath = filePath;
        }

        public static long GetUnixTime()
        {
            return (long)(DateTime.UtcNow - UnixEpoch).TotalSeconds;
        }

        public static string FormatTimestamp(long ts)
        {
            if (ts <= 0) return "N/A";
            DateTime dt = UnixEpoch.AddSeconds(ts).ToLocalTime();
            return dt.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public void Initialize()
        {
            lock (_lock)
            {
                if (File.Exists(_filePath))
                {
                    try
                    {
                        string json = File.ReadAllText(_filePath, Encoding.UTF8);
                        _store = JsonConvert.DeserializeObject<DatabaseStore>(json);
                        if (_store == null)
                            _store = new DatabaseStore();
                        if (_store.Players == null)
                            _store.Players = new Dictionary<string, PlayerRecord>();
                        if (_store.Bans == null)
                            _store.Bans = new List<BanRecord>();
                        Log.Info(string.Format("[HTTPListener] DB loaded: {0} players, {1} bans",
                            _store.Players.Count, _store.Bans.Count));
                    }
                    catch (Exception ex)
                    {
                        Log.Error(string.Format("[HTTPListener] DB corrupt, backing up: {0}", ex.Message));
                        try
                        {
                            string corruptPath = _filePath + ".corrupted." + GetUnixTime().ToString();
                            File.Move(_filePath, corruptPath);
                            Log.Info(string.Format("[HTTPListener] Corrupt DB saved as: {0}", corruptPath));
                        }
                        catch (Exception ex2)
                        {
                            Log.Error(string.Format("[HTTPListener] Failed to backup corrupt DB: {0}", ex2.Message));
                        }
                        _store = new DatabaseStore();
                        SaveLocked();
                        Log.Info("[HTTPListener] New empty DB created after corruption recovery");
                    }
                }
                else
                {
                    _store = new DatabaseStore();
                    SaveLocked();
                    Log.Info("[HTTPListener] DB created (empty)");
                }
            }
        }

        public void Shutdown()
        {
            lock (_lock)
            {
                SaveLocked();
            }
            Log.Info("[HTTPListener] DB saved on shutdown");
        }

        public PlayerRecord GetPlayer(string steamId64)
        {
            lock (_lock)
            {
                PlayerRecord rec;
                if (_store.Players.TryGetValue(steamId64, out rec))
                    return rec;
                return null;
            }
        }

        public void SavePlayer(PlayerRecord record)
        {
            lock (_lock)
            {
                _store.Players[record.SteamID64] = record;
                SaveLocked();
            }
        }

        public List<PlayerRecord> GetAllPlayers()
        {
            lock (_lock)
            {
                return _store.Players.Values.ToList();
            }
        }

        public void SaveBan(BanRecord ban)
        {
            lock (_lock)
            {
                _store.Bans.Add(ban);
                SaveLocked();
            }
        }

        public void DeactivateBan(string steamId64, string unbannedBy)
        {
            lock (_lock)
            {
                long now = GetUnixTime();
                for (int i = _store.Bans.Count - 1; i >= 0; i--)
                {
                    BanRecord b = _store.Bans[i];
                    if (b.SteamID64 == steamId64 && b.IsActive)
                    {
                        b.IsActive = false;
                        b.UnbannedAt = now;
                        b.UnbannedBy = unbannedBy ?? "Unknown";
                    }
                }
                SaveLocked();
            }
        }

        public List<BanRecord> GetAllBans()
        {
            lock (_lock)
            {
                return new List<BanRecord>(_store.Bans);
            }
        }

        public List<BanRecord> GetBansForPlayer(string steamId64)
        {
            lock (_lock)
            {
                List<BanRecord> result = new List<BanRecord>();
                foreach (BanRecord b in _store.Bans)
                {
                    if (b.SteamID64 == steamId64)
                        result.Add(b);
                }
                return result;
            }
        }

        public BanRecord GetActiveBanForPlayer(string steamId64)
        {
            lock (_lock)
            {
                long now = GetUnixTime();
                for (int i = _store.Bans.Count - 1; i >= 0; i--)
                {
                    BanRecord b = _store.Bans[i];
                    if (b.SteamID64 == steamId64 && b.IsActive)
                    {
                        if (b.ExpiresAt == 0 || b.ExpiresAt > now)
                            return b;
                    }
                }
                return null;
            }
        }

        private void SaveLocked()
        {
            string json = JsonConvert.SerializeObject(_store, Formatting.Indented);
            string tmpPath = _filePath + ".tmp";
            File.WriteAllText(tmpPath, json, Encoding.UTF8);
            if (File.Exists(_filePath))
                File.Delete(_filePath);
            File.Move(tmpPath, _filePath);
        }
    }

    // === Plugin ===

    public class Plugin : Plugin<PluginConfig>
    {
        public override string Name { get { return "ExiledHTTPListener"; } }
        public override string Author { get { return "Claude"; } }
        public override Version Version { get { return new Version(1, 1, 0); } }
        public override PluginPriority Priority { get { return PluginPriority.Default; } }

        private HttpListenerThread _listener;
        private static Plugin _instance;
        private IDatabaseProvider _database;

        public static Plugin Instance { get { return _instance; } }
        public IDatabaseProvider Database { get { return _database; } }

        public override void OnEnabled()
        {
            _instance = this;

            // Initialize database
            string dbPath = Config.DatabasePath;
            if (string.IsNullOrWhiteSpace(dbPath))
            {
                string pluginsDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "EXILED", "Plugins");
                dbPath = Path.Combine(pluginsDir, "exiled_http_db.json");
            }

            string dbType = Config.DatabaseType;
            if (string.IsNullOrWhiteSpace(dbType))
                dbType = "json";

            if (dbType == "json")
                _database = new JsonDatabaseProvider(dbPath);
            else
            {
                Log.Warn(string.Format("[HTTPListener] Unknown database_type '{0}', falling back to json", dbType));
                _database = new JsonDatabaseProvider(dbPath);
            }

            _database.Initialize();
            CommandExecutor.Database = _database;

            // Register EXILED event handlers
            Exiled.Events.Handlers.Player.Verified += new CustomEventHandler<VerifiedEventArgs>(OnPlayerVerified);
            Exiled.Events.Handlers.Player.Left += new CustomEventHandler<LeftEventArgs>(OnPlayerLeft);
            Exiled.Events.Handlers.Player.Died += new CustomEventHandler<DiedEventArgs>(OnPlayerDied);

            // Start HTTP listener
            _listener = new HttpListenerThread(Config.Port, Config.ApiKey, Config.BindLocalOnly);
            _listener.Start();
            Log.Info(string.Format("[HTTPListener] Started on port {0} (LocalOnly={1}, DB={2})",
                Config.Port, Config.BindLocalOnly, dbType));
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            // Unregister event handlers
            Exiled.Events.Handlers.Player.Verified -= new CustomEventHandler<VerifiedEventArgs>(OnPlayerVerified);
            Exiled.Events.Handlers.Player.Left -= new CustomEventHandler<LeftEventArgs>(OnPlayerLeft);
            Exiled.Events.Handlers.Player.Died -= new CustomEventHandler<DiedEventArgs>(OnPlayerDied);

            if (_listener != null)
                _listener.Stop();
            _listener = null;

            if (_database != null)
            {
                _database.Shutdown();
                _database = null;
            }
            CommandExecutor.Database = null;
            _instance = null;
            Log.Info("[HTTPListener] Stopped");
            base.OnDisabled();
        }

        private void OnPlayerVerified(VerifiedEventArgs ev)
        {
            try
            {
                Player player = ev.Player;
                if (player == null) { Log.Debug("[HTTPListener] Verified: player null"); return; }
                string steamid = CommandExecutor.NormalizeSteamId(player.UserId);
                if (string.IsNullOrEmpty(steamid)) { Log.Debug("[HTTPListener] Verified: steamid empty"); return; }

                Log.Debug(string.Format("[HTTPListener] Verified: {0} ({1})", player.Nickname, steamid));

                PlayerRecord record = _database.GetPlayer(steamid);
                bool isNew = (record == null);
                if (isNew)
                {
                    record = new PlayerRecord();
                    record.SteamID64 = steamid;
                    record.FirstSeen = JsonDatabaseProvider.GetUnixTime();
                }

                record.LastKnownName = player.Nickname;
                if (string.IsNullOrEmpty(record.LastKnownName))
                    record.LastKnownName = steamid;
                record.LastSeen = JsonDatabaseProvider.GetUnixTime();
                record.TotalJoins = record.TotalJoins + 1;

                _database.SavePlayer(record);

                // Apply stored badge immediately — game already applied
                // config_remoteadmin badge BEFORE Verified event, no delay needed
                if (!string.IsNullOrEmpty(record.BadgeText))
                {
                    string badgeText = record.BadgeText;
                    string badgeColor = record.BadgeColor;
                    // Validate color
                    HashSet<string> validColors = new HashSet<string>(new string[] {
                        "pink", "red", "brown", "silver", "green", "crimson", "cyan", "aqua",
                        "blue", "deep_purple", "deep_purple_green", "light_green", "orange",
                        "yellow", "gold", "army_green", "magenta", "light_blue_magenta",
                        "rainbow", "default", "none"
                    });
                    Dictionary<string, string> colorAliases = new Dictionary<string, string> {
                        { "golden", "gold" }, { "grey", "silver" }, { "gray", "silver" },
                        { "white", "silver" }, { "black", "default" }, { "purple", "magenta" },
                        { "violet", "magenta" }, { "teal", "cyan" }, { "lime", "light_green" },
                        { "dark_green", "green" }, { "dark_blue", "blue" }, { "light_blue", "aqua" },
                        { "dark_red", "red" }, { "light_red", "pink" }, { "light_purple", "magenta" }
                    };
                    string bcLower = (badgeColor ?? "").ToLowerInvariant();
                    if (string.IsNullOrEmpty(bcLower) || (!validColors.Contains(bcLower) && !colorAliases.ContainsKey(bcLower)))
                        badgeColor = "default";
                    else if (colorAliases.ContainsKey(bcLower))
                        badgeColor = colorAliases[bcLower];

                    // Apply badge TEXT only (game locks color to role)
                    player.ReferenceHub.serverRoles.Network_myText = badgeText;
                    Log.Info(string.Format("[HTTPListener] Applied badge for {0}: {1}",
                        steamid, badgeText));
                }

                // Check for active ban (defense in depth)
                BanRecord activeBan = _database.GetActiveBanForPlayer(steamid);
                if (activeBan != null)
                {
                    Log.Info(string.Format("[HTTPListener] WARNING: Player {0} has active ban #{1} in DB",
                        steamid, activeBan.Id.Substring(0, 8)));
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] OnPlayerVerified error: {0}", ex));
            }
        }

        private void OnPlayerLeft(LeftEventArgs ev)
        {
            try
            {
                Player player = ev.Player;
                if (player == null) return;
                string steamid = CommandExecutor.NormalizeSteamId(player.UserId);
                if (string.IsNullOrEmpty(steamid)) return;

                PlayerRecord record = _database.GetPlayer(steamid);
                if (record == null)
                {
                    record = new PlayerRecord();
                    record.SteamID64 = steamid;
                    record.FirstSeen = JsonDatabaseProvider.GetUnixTime();
                    record.TotalJoins = 1;
                }

                record.LastKnownName = player.Nickname;
                if (string.IsNullOrEmpty(record.LastKnownName))
                    record.LastKnownName = steamid;
                record.LastSeen = JsonDatabaseProvider.GetUnixTime();

                _database.SavePlayer(record);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] OnPlayerLeft error: {0}", ex));
            }
        }

        private void OnPlayerDied(DiedEventArgs ev)
        {
            try
            {
                if (ev.Player == null || ev.Attacker == null) return;

                Player victim = ev.Player;
                Player killer = ev.Attacker;

                CommandExecutor.DeathLogEntry entry = new CommandExecutor.DeathLogEntry();
                entry.Timestamp = JsonDatabaseProvider.GetUnixTime();
                entry.VictimName = victim.Nickname ?? "Unknown";
                entry.VictimSteamID = CommandExecutor.NormalizeSteamId(victim.UserId ?? "Unknown");
                entry.KillerName = killer.Nickname ?? "Unknown";
                entry.KillerSteamID = CommandExecutor.NormalizeSteamId(killer.UserId ?? "Unknown");
                entry.DamageType = ev.DamageHandler.Type.ToString();
                entry.Role = (victim.Role != null) ? victim.Role.Type.ToString() : "Unknown";

                lock (CommandExecutor._recentDeaths)
                {
                    CommandExecutor._recentDeaths.Add(entry);
                    while (CommandExecutor._recentDeaths.Count > CommandExecutor.MaxDeathLogEntries)
                        CommandExecutor._recentDeaths.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] OnPlayerDied error: {0}", ex));
            }
        }
    }

    // === HTTP Listener ===

    public class HttpListenerThread
    {
        private readonly int _port;
        private readonly string _apiKey;
        private readonly bool _localOnly;
        private TcpListener _tcpListener;
        private Thread _thread;
        private volatile bool _running;

        public HttpListenerThread(int port, string apiKey, bool localOnly)
        {
            _port = port;
            _apiKey = apiKey;
            _localOnly = localOnly;
        }

        public void Start()
        {
            _running = true;
            _thread = new Thread(ListenLoop);
            _thread.Name = "ExiledHTTPListener";
            _thread.IsBackground = true;
            _thread.Start();
        }

        public void Stop()
        {
            _running = false;
            try
            {
                if (_tcpListener != null)
                    _tcpListener.Stop();
            }
            catch { }
            if (_thread != null)
                _thread.Join(3000);
        }

        private void ListenLoop()
        {
            IPAddress addr = _localOnly ? IPAddress.Loopback : IPAddress.Any;
            _tcpListener = new TcpListener(addr, _port);
            _tcpListener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            try
            {
                _tcpListener.Start();
                while (_running)
                {
                    TcpClient client;
                    try
                    {
                        client = _tcpListener.AcceptTcpClient();
                    }
                    catch (SocketException)
                    {
                        if (!_running) break;
                        continue;
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }

                    HandleClient(client);
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] Fatal error: {0}", ex));
            }
            finally
            {
                try
                {
                    if (_tcpListener != null)
                        _tcpListener.Stop();
                }
                catch { }
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = null;
            try
            {
                Log.Info("[HTTPListener] Client connected");
                client.ReceiveTimeout = 5000;
                client.SendTimeout = 5000;
                stream = client.GetStream();

                Log.Info("[HTTPListener] Reading request...");
                HttpRequestData requestData = ReadHttpRequest(stream);
                if (requestData == null)
                {
                    Log.Info("[HTTPListener] Bad request (null)");
                    SendResponse(stream, 400, new ApiResponse { Success = false, Error = "Bad request" });
                    return;
                }
                Log.Info(string.Format("[HTTPListener] Got {0} {1}", requestData.Method, requestData.Path));

                if (requestData.Method != "POST" || requestData.Path != "/api/execute")
                {
                    Log.Info("[HTTPListener] Wrong method/path");
                    SendResponse(stream, 404, new ApiResponse { Success = false, Error = "Not found. Use POST /api/execute" });
                    return;
                }

                string apiKey;
                if (!requestData.Headers.TryGetValue("x-api-key", out apiKey))
                    apiKey = "";

                if (apiKey != _apiKey)
                {
                    Log.Info("[HTTPListener] Invalid API key");
                    SendResponse(stream, 401, new ApiResponse { Success = false, Error = "Invalid API key" });
                    return;
                }

                ApiRequest req;
                try
                {
                    req = JsonConvert.DeserializeObject<ApiRequest>(requestData.Body);
                }
                catch
                {
                    Log.Info("[HTTPListener] Invalid JSON");
                    SendResponse(stream, 400, new ApiResponse { Success = false, Error = "Invalid JSON body" });
                    return;
                }

                if (req == null || string.IsNullOrWhiteSpace(req.Command))
                {
                    Log.Info("[HTTPListener] Missing command");
                    SendResponse(stream, 400, new ApiResponse { Success = false, Error = "Missing 'command' field" });
                    return;
                }

                Log.Info(string.Format("[HTTPListener] Executing: {0}", req.Command));
                ApiResponse result;
                try
                {
                    result = CommandExecutor.Execute(req.Command.Trim());
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("[HTTPListener] Execute error: {0}", ex));
                    result = new ApiResponse { Success = false, Error = string.Format("Command execution failed: {0}", ex.Message) };
                }
                Log.Info(string.Format("[HTTPListener] Sending response (success={0})", result.Success));
                SendResponse(stream, 200, result);
                Log.Info("[HTTPListener] Response sent");
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] Client handler error: {0}", ex));
                try
                {
                    if (stream != null)
                        SendResponse(stream, 500, new ApiResponse { Success = false, Error = "Internal server error" });
                }
                catch { }
            }
            finally
            {
                try { client.Close(); } catch { }
            }
        }

        private class HttpRequestData
        {
            public string Method;
            public string Path;
            public Dictionary<string, string> Headers;
            public string Body;
        }

        private HttpRequestData ReadHttpRequest(NetworkStream stream)
        {
            byte[] buffer = new byte[8192];
            StringBuilder sb = new StringBuilder();
            int totalRead = 0;

            while (totalRead < 65536)
            {
                int read;
                try
                {
                    read = stream.Read(buffer, 0, buffer.Length);
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("[HTTPListener] Read error: {0}", ex.Message));
                    return null;
                }
                if (read == 0) break;
                Log.Info(string.Format("[HTTPListener] Read {0} bytes (total={1})", read, totalRead + read));

                sb.Append(Encoding.ASCII.GetString(buffer, 0, read));
                totalRead += read;

                string text = sb.ToString();
                int headerEnd = text.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                if (headerEnd < 0) continue;

                string headerSection = text.Substring(0, headerEnd);
                string[] lines = headerSection.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                if (lines.Length == 0) return null;

                string[] requestLine = lines[0].Split(' ');
                if (requestLine.Length < 2) return null;

                string method = requestLine[0].ToUpperInvariant();
                string path = requestLine[1];

                Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 1; i < lines.Length; i++)
                {
                    int colonIdx = lines[i].IndexOf(':');
                    if (colonIdx > 0)
                    {
                        string key = lines[i].Substring(0, colonIdx).Trim();
                        string value = lines[i].Substring(colonIdx + 1).Trim();
                        headers[key] = value;
                    }
                }

                int contentLength = 0;
                string clStr;
                if (headers.TryGetValue("Content-Length", out clStr))
                    int.TryParse(clStr, out contentLength);

                int bodyStart = headerEnd + 4;
                string body = text.Substring(bodyStart);

                while (body.Length < contentLength && totalRead < 65536)
                {
                    try
                    {
                        int toRead = Math.Min(buffer.Length, contentLength - body.Length);
                        read = stream.Read(buffer, 0, toRead);
                    }
                    catch
                    {
                        return null;
                    }
                    if (read == 0) break;
                    body += Encoding.UTF8.GetString(buffer, 0, read);
                    totalRead += read;
                }

                HttpRequestData result = new HttpRequestData();
                result.Method = method;
                result.Path = path;
                result.Headers = headers;
                result.Body = body;
                return result;
            }
            return null;
        }

        private void SendResponse(NetworkStream stream, int statusCode, ApiResponse response)
        {
            string json = JsonConvert.SerializeObject(response);
            string statusText;
            switch (statusCode)
            {
                case 200: statusText = "OK"; break;
                case 400: statusText = "Bad Request"; break;
                case 401: statusText = "Unauthorized"; break;
                case 404: statusText = "Not Found"; break;
                case 500: statusText = "Internal Server Error"; break;
                default: statusText = "Unknown"; break;
            }
            string resp = string.Format("HTTP/1.1 {0} {1}\r\nContent-Type: application/json; charset=utf-8\r\nContent-Length: {2}\r\nConnection: close\r\n\r\n{3}",
                statusCode, statusText, Encoding.UTF8.GetByteCount(json), json);
            byte[] bytes = Encoding.UTF8.GetBytes(resp);
            try { stream.Write(bytes, 0, bytes.Length); } catch { }
        }
    }

    // === Command Executor ===

    public static class CommandExecutor
    {
        public static IDatabaseProvider Database;
        private static readonly Regex SteamId64Regex = new Regex(@"^\d{17}$", RegexOptions.Compiled);

        // Strip @auth suffix from UserId (e.g. "7656119XXXXXXXXXX@steam" → "7656119XXXXXXXXXX")
        public static string NormalizeSteamId(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return userId;
            int at = userId.IndexOf('@');
            return (at > 0) ? userId.Substring(0, at) : userId;
        }

        // Death log: recent 50 death entries
        public static readonly List<DeathLogEntry> _recentDeaths = new List<DeathLogEntry>();
        public static readonly int MaxDeathLogEntries = 50;

        public class DeathLogEntry
        {
            public long Timestamp;
            public string VictimName;
            public string VictimSteamID;
            public string KillerName;
            public string KillerSteamID;
            public string DamageType;
            public string Role;
        }

        public static ApiResponse Execute(string rawCommand)
        {
            try
            {
                string[] parts = rawCommand.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                    return new ApiResponse { Success = false, Error = "Empty command" };

                string cmd = parts[0].ToLowerInvariant();
                string[] args = parts.Skip(1).ToArray();

                switch (cmd)
                {
                    case "serverinfo": return HandleServerInfo();
                    case "players": return HandlePlayers();
                    case "admins": return HandleAdmins();
                    case "log": return HandleLog(args);
                    case "restart": return HandleRestart();
                    case "badge": return HandleBadge(args);
                    case "bc": return HandleBc(args);
                    case "promote": return HandlePromote(args);
                    case "demote": return HandleDemote(args);
                    case "whitelist": return HandleWhitelist(args);
                    case "ban": return HandleBan(args);
                    case "unban": return HandleUnban(args);
                    case "bans":
                        if (args.Length == 1 && SteamId64Regex.IsMatch(args[0]))
                            return HandlePlayerBans(args[0]);
                        return HandleBans();
                    case "kick": return HandleKick(args);
                    case "playerinfo": return HandlePlayerInfo(args);
                    case "cassie": return HandleCassie(args);
                    case "deathlog": return HandleDeathLog();
                    case "reserved": return HandleReserved(args);
                    default:
                        return new ApiResponse { Success = false, Error = string.Format("Unknown command: {0}", cmd) };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("Command error: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandleServerInfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("服务器名称: {0}", Server.Name));
            sb.AppendLine(string.Format("玩家数: {0}/{1}", Server.PlayerCount, Server.MaxPlayerCount));
            sb.AppendLine(string.Format("TPS: {0:F1}", Server.Tps));
            sb.AppendLine(string.Format("友军伤害: {0}", Server.FriendlyFire ? "开启" : "关闭"));
            sb.AppendLine(string.Format("回合状态: {0}", Round.IsStarted));
            if (Round.IsStarted)
            {
                TimeSpan elapsed = Round.ElapsedTime;
                sb.AppendLine(string.Format("回合时间: {0:D2}:{1:D2}", elapsed.Minutes, elapsed.Seconds));
            }
            var ip = Server.IpAddress;
            var port = Server.Port;
            sb.AppendLine(string.Format("地址: {0}:{1}", ip, port));
            string ver = GameCore.Version.VersionString;
            sb.AppendLine(string.Format("游戏版本: {0}", ver));
            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        private static ApiResponse HandlePlayers()
        {
            List<Player> players = Player.List.Where(delegate(Player p) { return p.IsConnected; }).ToList();
            if (players.Count == 0)
                return new ApiResponse { Success = true, Result = "当前无人在线" };

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("在线玩家: {0}/{1}", players.Count, Server.MaxPlayerCount));
            for (int i = 0; i < players.Count; i++)
            {
                Player p = players[i];
                string name = p.Nickname;
                string uid = p.UserId ?? "unknown";
                int id = p.Id;
                string role = (p.Role != null) ? p.Role.Type.ToString() : "Unknown";
                string isOverwatch = p.IsOverwatchEnabled ? " [OW]" : "";
                string isMuted = p.IsMuted ? " [MUTED]" : "";
                string isIntercom = p.IsIntercomMuted ? " [IC-MUTED]" : "";
                sb.AppendLine(string.Format("{0}. [{1}] {2} | {3} | {4}{5}{6}{7}",
                    i + 1, id, name, uid, role, isOverwatch, isMuted, isIntercom));
            }
            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        private static string GetConfigPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SCP Secret Laboratory", "config", Server.Port.ToString(), "config_remoteadmin.txt");
        }

        private static ApiResponse HandleRestart()
        {
            try
            {
                Round.Restart();
                return new ApiResponse { Success = true, Result = "回合重启中..." };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("重启失败: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandleBadge(string[] args)
        {
            if (args.Length < 2)
                return new ApiResponse { Success = false, Error = "Usage: badge <steamid64> <badge_text|none> [color]" };

            string steamid = args[0];
            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

            string badgeText = args[1];
            string rawColor = args.Length > 2 ? args[2].ToLowerInvariant() : "default";

            // Validate color — SCP:SL only accepts these exact values
            HashSet<string> validColors = new HashSet<string>(new string[] {
                "pink", "red", "brown", "silver", "green", "crimson", "cyan", "aqua",
                "blue", "deep_purple", "deep_purple_green", "light_green", "orange",
                "yellow", "gold", "army_green", "magenta", "light_blue_magenta",
                "rainbow", "default", "none"
            });

            // Fuzzy aliases for common mistakes
            Dictionary<string, string> colorAliases = new Dictionary<string, string> {
                { "golden", "gold" }, { "grey", "silver" }, { "gray", "silver" },
                { "white", "silver" }, { "black", "default" }, { "purple", "magenta" },
                { "violet", "magenta" }, { "teal", "cyan" }, { "lime", "light_green" },
                { "dark_green", "green" }, { "dark_blue", "blue" }, { "light_blue", "aqua" },
                { "dark_red", "red" }, { "light_red", "pink" }, { "light_purple", "magenta" }
            };

            string color;
            if (validColors.Contains(rawColor))
                color = rawColor;
            else if (colorAliases.ContainsKey(rawColor))
                color = colorAliases[rawColor];
            else
                color = "default";

            bool isClear = (badgeText.ToLowerInvariant() == "none" || badgeText.ToLowerInvariant() == "clear");

            if (Database == null)
                return new ApiResponse { Success = false, Error = "Database not initialized." };

            // Get or create DB record
            PlayerRecord record = Database.GetPlayer(steamid);
            if (record == null)
            {
                record = new PlayerRecord();
                record.SteamID64 = steamid;
                record.FirstSeen = JsonDatabaseProvider.GetUnixTime();
                record.LastSeen = record.FirstSeen;
            }

            if (isClear)
            {
                record.BadgeText = null;
                record.BadgeColor = null;
            }
            else
            {
                record.BadgeText = badgeText;
                record.BadgeColor = color;
            }

            Database.SavePlayer(record);

            // Apply immediately (game badge was applied at join, long before this HTTP command)
            Player target = Player.Get(steamid);
            bool isOnline = (target != null);
            if (isOnline)
            {
                // Set badge TEXT only (color comes from player's role)
                target.ReferenceHub.serverRoles.Network_myText = isClear ? "" : badgeText;
            }

            string onlineNote = isOnline
                ? "已应用并存入数据库"
                : "已存入数据库,上线时生效";
            if (isClear)
                return new ApiResponse { Success = true, Result = string.Format("已清除 {0}. {1}", steamid, onlineNote) };
            else
                return new ApiResponse { Success = true, Result = string.Format("已设置 {0} to '{1}', color: {2}. {3}",
                    steamid, badgeText, color, onlineNote) };
        }

        private static ApiResponse HandleBc(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "Usage: bc <message> [duration_seconds]" };

            string message;
            ushort duration = 5;

            if (args.Length >= 2)
            {
                int lastIdx = args.Length - 1;
                int parsed;
                if (int.TryParse(args[lastIdx], out parsed) && parsed > 0 && parsed <= 60)
                {
                    duration = (ushort)parsed;
                    message = string.Join(" ", args, 0, args.Length - 1);
                }
                else
                {
                    message = string.Join(" ", args);
                }
            }
            else
            {
                message = args[0];
            }

            try
            {
                foreach (Player p in Player.List)
                {
                    if (p.IsConnected)
                        p.Broadcast(duration, message);
                }
                return new ApiResponse { Success = true, Result = string.Format("公告已发送({0}s): {1}", duration, message) };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("公告发送失败: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandlePromote(string[] args)
        {
            if (args.Length < 2)
                return new ApiResponse { Success = false, Error = "用法: promote <steamid64> <role>" };

            string steamid = args[0];
            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

            string role = args[1].ToLowerInvariant();
            string[] validRoles = { "owner", "admin", "moderator" };
            bool valid = false;
            foreach (string r in validRoles)
            {
                if (r == role)
                {
                    valid = true;
                    break;
                }
            }
            if (!valid)
                return new ApiResponse { Success = false, Error = "无效角色。可用: owner, admin, moderator" };

            string configPath = GetConfigPath();
            if (!File.Exists(configPath))
                return new ApiResponse { Success = false, Error = "配置文件不存在" };

            try
            {
                string[] lines = File.ReadAllLines(configPath, Encoding.UTF8);
                bool inMembers = false;
                bool alreadyExists = false;
                string existingPrefix = steamid + "@steam";

                for (int i = 0; i < lines.Length; i++)
                {
                    string trimmed = lines[i].Trim();
                    if (trimmed == "Members:")
                    {
                        inMembers = true;
                        continue;
                    }
                    if (inMembers && !trimmed.StartsWith("-") && !trimmed.StartsWith("#") && trimmed.Length > 0 && trimmed != "Roles:" && trimmed != "Permissions:" && !trimmed.Contains(":"))
                        break;
                    if (inMembers && trimmed.StartsWith("-"))
                    {
                        if (trimmed.Contains(existingPrefix + ":") || trimmed.Contains(existingPrefix + " "))
                        {
                            alreadyExists = true;
                            lines[i] = string.Format(" - {0}@steam: {1}", steamid, role);
                            break;
                        }
                    }
                }

                if (!alreadyExists)
                {
                    List<string> newLines = new List<string>();
                    bool inserted = false;
                    foreach (string line in lines)
                    {
                        newLines.Add(line);
                        if (!inserted && line.Trim() == "Members:")
                        {
                            newLines.Add(string.Format(" - {0}@steam: {1}", steamid, role));
                            inserted = true;
                        }
                    }
                    File.WriteAllLines(configPath, newLines, Encoding.UTF8);
                }
                else
                {
                    File.WriteAllLines(configPath, lines, Encoding.UTF8);
                }

                string action = alreadyExists ? "updated to" : "promoted to";
                return new ApiResponse { Success = true, Result = string.Format("{0} {1} {2}. Restart or 'rr' to apply.", steamid, action, role) };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("上权失败: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandleDemote(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "用法: demote <steamid64>" };

            string steamid = args[0];
            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

            string configPath = GetConfigPath();
            if (!File.Exists(configPath))
                return new ApiResponse { Success = false, Error = "配置文件不存在" };

            try
            {
                string[] lines = File.ReadAllLines(configPath, Encoding.UTF8);
                string targetPrefix = steamid + "@steam";
                bool removed = false;
                List<string> newLines = new List<string>();

                foreach (string line in lines)
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("-") && trimmed.Contains(targetPrefix + ":") || trimmed.StartsWith("-") && trimmed.Contains(targetPrefix + " "))
                    {
                        removed = true;
                        continue;
                    }
                    newLines.Add(line);
                }

                if (!removed)
                    return new ApiResponse { Success = false, Error = string.Format("{0} not found in admin list.", steamid) };

                File.WriteAllLines(configPath, newLines, Encoding.UTF8);
                return new ApiResponse { Success = true, Result = string.Format("{0} demoted. Restart or 'rr' to apply.", steamid) };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("下权失败: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandleLog(string[] args)
        {
            try
            {
                int count = 10;
                if (args.Length > 0)
                    int.TryParse(args[0], out count);
                if (count <= 0) count = 10;
                if (count > 50) count = 50;

                string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "SCP Secret Laboratory", "ServerLogs", Server.Port.ToString());

                if (!Directory.Exists(logDir))
                    return new ApiResponse { Success = false, Error = "日志目录不存在" };

                var files = Directory.GetFiles(logDir, "Round *.txt");
                if (files.Length == 0)
                    return new ApiResponse { Success = true, Result = "暂无回合日志" };

                string latestFile = files.OrderByDescending(delegate(string f) { return f; }).First();

                string[] allLines = File.ReadAllLines(latestFile, Encoding.UTF8);
                List<string> raLines = new List<string>();
                for (int i = allLines.Length - 1; i >= 0; i--)
                {
                    string line = allLines[i];
                    if (line.Contains("Remote Admin") || line.Contains("Permissions"))
                    {
                        raLines.Add(line);
                        if (raLines.Count >= count) break;
                    }
                }
                raLines.Reverse();

                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format("=== 管理日志({0} entries) ===", raLines.Count));
                foreach (string entry in raLines)
                    sb.AppendLine(entry);
                return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("Log query failed: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandleAdmins()
        {
            try
            {
                List<Player> online = Player.List.Where(delegate(Player p) { return p.IsConnected; }).ToList();
                List<Player> admins = new List<Player>();
                foreach (Player p in online)
                {
                    try
                    {
                        if (p.RemoteAdminAccess)
                            admins.Add(p);
                    }
                    catch { }
                }

                if (admins.Count == 0)
                    return new ApiResponse { Success = true, Result = "当前无管理员在线" };

                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format("[管理员列表 - {0} online]", admins.Count));
                sb.AppendLine("---");
                foreach (Player p in admins)
                {
                    string name = p.Nickname ?? "unknown";
                    int id = p.Id;
                    string group = "";
                    byte kickPower = 0;
                    try
                    {
                        var ug = p.Group;
                        if (ug != null)
                        {
                            group = ug.BadgeText ?? "unknown";
                            kickPower = ug.KickPower;
                        }
                    }
                    catch { }
                    sb.AppendLine(string.Format("ID:{0} | {1} | Permission: {2} | KickPower: {3}", id, name, group, kickPower));
                }
                return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("Admins query failed: {0}", ex.Message) };
            }
        }

        private static ApiResponse HandleWhitelist(string[] args)
        {
            if (args.Length == 0)
            {
                try
                {
                    var wl = Server.WhitelistedPlayers;
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(string.Format("白名单条目: {0}", wl.Count));
                    foreach (string entry in wl)
                    {
                        sb.AppendLine(string.Format("  {0}", entry));
                    }
                    return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = string.Format("读白名单失败: {0}", ex.Message) };
                }
            }

            string action = args[0].ToLowerInvariant();
            if (action == "add")
            {
                if (args.Length < 2)
                    return new ApiResponse { Success = false, Error = "Usage: whitelist add <steamid64>" };
                string steamid = args[1];
                if (!SteamId64Regex.IsMatch(steamid))
                    return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

                try
                {
                    Server.WhitelistedPlayers.Add(steamid);
                    return new ApiResponse { Success = true, Result = string.Format("已添加 {0} to whitelist.", steamid) };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = string.Format("Failed: {0}", ex.Message) };
                }
            }

            if (action == "remove")
            {
                if (args.Length < 2)
                    return new ApiResponse { Success = false, Error = "Usage: whitelist remove <steamid64>" };
                string steamid = args[1];
                if (!SteamId64Regex.IsMatch(steamid))
                    return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

                try
                {
                    if (Server.WhitelistedPlayers.Remove(steamid))
                        return new ApiResponse { Success = true, Result = string.Format("已移除 {0} from whitelist.", steamid) };
                    return new ApiResponse { Success = false, Error = string.Format("{0} not found in whitelist.", steamid) };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = string.Format("Failed: {0}", ex.Message) };
                }
            }

            return new ApiResponse { Success = false, Error = string.Format("未知白名单操作: {0}. Use: list, add, remove", action) };
        }

        private static ApiResponse HandleBan(string[] args)
        {
            if (args.Length < 3)
                return new ApiResponse { Success = false, Error = "Usage: ban <steamid64|playerid|name> <duration> <reason>" };

            string targetStr = args[0];
            string durationStr = args[1];
            string reason = string.Join(" ", args, 2, args.Length - 2);

            long duration = ParseDuration(durationStr);
            if (duration < 0)
                return new ApiResponse { Success = false, Error = string.Format("Invalid duration: {0}. Use: 30m, 1h, 7d, 1w, permanent", durationStr) };

            if (Database == null)
                return new ApiResponse { Success = false, Error = "Database not initialized." };

            // Resolve target
            string steamid = null;
            string playerName = targetStr;
            Player target = FindPlayer(targetStr);

            if (target != null)
            {
                steamid = CommandExecutor.NormalizeSteamId(target.UserId);
                playerName = target.Nickname;
            }
            else if (SteamId64Regex.IsMatch(targetStr))
            {
                steamid = targetStr;
                PlayerRecord rec = Database.GetPlayer(steamid);
                if (rec != null && !string.IsNullOrEmpty(rec.LastKnownName))
                    playerName = rec.LastKnownName;
            }
            else
            {
                return new ApiResponse { Success = false, Error = string.Format("Player not found: {0}. Use SteamID64 for offline bans.", targetStr) };
            }

            if (string.IsNullOrEmpty(steamid))
                return new ApiResponse { Success = false, Error = "Could not resolve SteamID64." };

            // Apply game-side ban if online
            bool onlineBanned = false;
            if (target != null)
            {
                try
                {
                    target.Ban((int)duration, reason, null);
                    onlineBanned = true;
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("[HTTPListener] Game ban failed: {0}", ex.Message));
                }
            }

            // Always record in DB
            long now = JsonDatabaseProvider.GetUnixTime();
            BanRecord ban = new BanRecord();
            ban.Id = Guid.NewGuid().ToString("N");
            ban.SteamID64 = steamid;
            ban.PlayerName = playerName;
            ban.Reason = reason;
            ban.DurationSeconds = duration;
            ban.IssuedBy = "HTTP API";
            ban.IssuedAt = now;
            ban.ExpiresAt = (duration == 0) ? 0 : (now + duration);
            ban.IsActive = true;
            ban.UnbannedAt = 0;
            ban.UnbannedBy = null;

            Database.SaveBan(ban);

            string durText = duration == 0 ? "permanent" : durationStr;
            string status;
            if (onlineBanned)
                status = string.Format("已游戏封禁并入库。封禁编号: #{0}", ban.Id.Substring(0, 8));
            else
                status = string.Format("已入库(玩家离线)。封禁编号: #{0}", ban.Id.Substring(0, 8));

            return new ApiResponse { Success = true, Result = string.Format("{0} ({1}) banned for {2}. Reason: {3}. {4}",
                playerName, steamid, durText, reason, status) };
        }

        private static ApiResponse HandleUnban(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "Usage: unban <steamid64>" };

            string steamid = args[0];
            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

            // Game-side unban
            try
            {
                BanHandler.RemoveBan(steamid, BanHandler.BanType.UserId);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] Game unban failed: {0}", ex.Message));
            }

            // DB-side unban
            if (Database != null)
                Database.DeactivateBan(steamid, "HTTP API");

            return new ApiResponse { Success = true, Result = string.Format("已解封 {0}. Game ban removed and DB record deactivated.", steamid) };
        }

        private static ApiResponse HandleBans()
        {
            if (Database == null)
            {
                // Fallback to game BanHandler
                try
                {
                    var gameBans = BanHandler.GetBans(BanHandler.BanType.UserId);
                    StringBuilder sb2 = new StringBuilder();
                    sb2.AppendLine(string.Format("游戏封禁总数: {0}", gameBans.Count));
                    foreach (var gb in gameBans)
                    {
                        string expiryStr;
                        long expiryTicks = Convert.ToInt64(gb.Expires);
                        if (expiryTicks <= 0)
                            expiryStr = "Permanent";
                        else
                        {
                            DateTime expiryDate = new DateTime(expiryTicks);
                            expiryStr = expiryDate.ToString("yyyy-MM-dd HH:mm");
                        }
                        string issuer = gb.Issuer;
                        if (string.IsNullOrEmpty(issuer))
                            issuer = "Unknown";
                        sb2.AppendLine(string.Format("  封禁#{0} | Issuer: {1} | Expires: {2} | Reason: {3}",
                            gb.Id, issuer, expiryStr, gb.Reason));
                    }
                    if (gameBans.Count == 0)
                        sb2.AppendLine("  无生效封禁");
                    return new ApiResponse { Success = true, Result = sb2.ToString().TrimEnd() };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = string.Format("Failed to get bans: {0}", ex.Message) };
                }
            }

            List<BanRecord> allBans = Database.GetAllBans();
            long now = JsonDatabaseProvider.GetUnixTime();

            List<BanRecord> active = new List<BanRecord>();
            List<BanRecord> inactive = new List<BanRecord>();
            foreach (BanRecord b in allBans)
            {
                bool isActive = b.IsActive && (b.ExpiresAt == 0 || b.ExpiresAt > now);
                if (isActive)
                    active.Add(b);
                else
                    inactive.Add(b);
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("=== 封禁列表 ==="));
            sb.AppendLine(string.Format("生效: {0} | Inactive: {1} | Total records: {2}",
                active.Count, inactive.Count, allBans.Count));

            if (active.Count > 0)
            {
                sb.AppendLine("--- 生效封禁 ---");
                foreach (BanRecord b in active)
                {
                    string expiry;
                    if (b.ExpiresAt == 0)
                        expiry = "Permanent";
                    else
                    {
                        long remaining = b.ExpiresAt - now;
                        expiry = JsonDatabaseProvider.FormatTimestamp(b.ExpiresAt);
                        if (remaining > 0)
                            expiry = expiry + string.Format(" ({0}s left)", remaining);
                    }
                    sb.AppendLine(string.Format("  #{0} | {1} ({2}) | Expires: {3} | Reason: {4}",
                        b.Id.Substring(0, 8), b.PlayerName, b.SteamID64, expiry, b.Reason));
                }
            }
            else
            {
                sb.AppendLine("  无生效封禁");
            }

            // Also show game BanHandler for reference
            try
            {
                var gameBans = BanHandler.GetBans(BanHandler.BanType.UserId);
                sb.AppendLine(string.Format("--- 游戏封禁Handler: {0} entries ---", gameBans.Count));
                foreach (var gb in gameBans)
                {
                    string expiryStr;
                    long expiryTicks = Convert.ToInt64(gb.Expires);
                    if (expiryTicks <= 0)
                        expiryStr = "Permanent";
                    else
                    {
                        DateTime expiryDate = new DateTime(expiryTicks);
                        expiryStr = expiryDate.ToString("yyyy-MM-dd HH:mm");
                    }
                    string issuer = gb.Issuer;
                    if (string.IsNullOrEmpty(issuer))
                        issuer = "Unknown";
                    sb.AppendLine(string.Format("  封禁#{0} | Issuer: {1} | Expires: {2} | Reason: {3}",
                        gb.Id, issuer, expiryStr, gb.Reason));
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine(string.Format("  游戏封禁查询失败: {0}", ex.Message));
            }

            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        private static ApiResponse HandlePlayerBans(string steamid)
        {
            if (Database == null)
                return new ApiResponse { Success = false, Error = "Database not initialized." };

            List<BanRecord> history = Database.GetBansForPlayer(steamid);
            BanRecord activeBan = Database.GetActiveBanForPlayer(steamid);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("=== 封禁历史 {0} ===", steamid));
            sb.AppendLine(string.Format("共计: {0} | Active: {1}", history.Count, activeBan != null ? 1 : 0));

            foreach (BanRecord b in history)
            {
                string status = b.IsActive ? "ACTIVE" : "INACTIVE";
                string expiry;
                if (b.ExpiresAt == 0)
                    expiry = "Permanent";
                else
                    expiry = JsonDatabaseProvider.FormatTimestamp(b.ExpiresAt);
                sb.AppendLine(string.Format("  #{0} [{1}] {2} | Issued: {3} | Expires: {4} | Reason: {5}",
                    b.Id.Substring(0, 8), status, b.PlayerName,
                    JsonDatabaseProvider.FormatTimestamp(b.IssuedAt), expiry, b.Reason));
            }

            if (history.Count == 0)
                sb.AppendLine("  No ban history.");

            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        private static ApiResponse HandleKick(string[] args)
        {
            if (args.Length < 2)
                return new ApiResponse { Success = false, Error = "Usage: kick <steamid64|playerid|name> <reason>" };

            string targetStr = args[0];
            string reason = string.Join(" ", args, 1, args.Length - 1);

            Player target = FindPlayer(targetStr);
            if (target == null)
                return new ApiResponse { Success = false, Error = string.Format("Player not found: {0}", targetStr) };

            try
            {
                target.Kick(reason);
                return new ApiResponse { Success = true, Result = string.Format("已踢出 {0} ({1}). Reason: {2}",
                    target.Nickname, target.UserId, reason) };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("踢出失败: {0}", ex.Message) };
            }
        }

        // === New: playerinfo command ===

        private static ApiResponse HandlePlayerInfo(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "Usage: playerinfo <steamid64>" };

            string steamid = args[0];
            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

            if (Database == null)
                return new ApiResponse { Success = false, Error = "Database not initialized." };

            PlayerRecord record = Database.GetPlayer(steamid);
            Player online = Player.Get(steamid);
            bool isOnline = (online != null);

            if (record == null && !isOnline)
                return new ApiResponse { Success = true, Result = string.Format("未找到记录: {0}. Player has never joined this server.", steamid) };

            List<BanRecord> banHistory = Database.GetBansForPlayer(steamid);
            BanRecord activeBan = Database.GetActiveBanForPlayer(steamid);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("=== 玩家档案: {0} ===", steamid));
            sb.AppendLine(string.Format("状态: {0}", isOnline ? "在线" : "离线"));

            if (record != null)
            {
                sb.AppendLine(string.Format("最近名称: {0}", record.LastKnownName ?? "N/A"));
                sb.AppendLine(string.Format("首次上线: {0}", JsonDatabaseProvider.FormatTimestamp(record.FirstSeen)));
                sb.AppendLine(string.Format("最后上线: {0}", JsonDatabaseProvider.FormatTimestamp(record.LastSeen)));
                sb.AppendLine(string.Format("进服次数: {0}", record.TotalJoins));

                if (!string.IsNullOrEmpty(record.BadgeText))
                    sb.AppendLine(string.Format("存储称号: {0} (color: {1})", record.BadgeText, record.BadgeColor ?? "default"));
                else
                    sb.AppendLine("存储称号: 无");
            }

            if (isOnline)
            {
                sb.AppendLine(string.Format("玩家ID: {0}", online.Id));
                string role = (online.Role != null) ? online.Role.Type.ToString() : "Unknown";
                sb.AppendLine(string.Format("当前角色: {0}", role));
                if (!string.IsNullOrEmpty(online.RankName))
                    sb.AppendLine(string.Format("当前称号: {0} (color: {1})", online.RankName, online.RankColor ?? "default"));
                // Permission group
                string group = GetPlayerGroup(steamid);
                if (!string.IsNullOrEmpty(group))
                    sb.AppendLine(string.Format("权限组: {0}", group));
                else
                    sb.AppendLine("权限组: 无");
            }
            else
            {
                // Offline — still check config_remoteadmin.txt for group
                string group = GetPlayerGroup(steamid);
                if (!string.IsNullOrEmpty(group))
                    sb.AppendLine(string.Format("权限组: {0}", group));
            }

            // Ban info
            if (activeBan != null)
            {
                sb.AppendLine("--- 生效封禁 ---");
                sb.AppendLine(string.Format("  封禁编号: #{0}", activeBan.Id.Substring(0, 8)));
                sb.AppendLine(string.Format("  原因: {0}", activeBan.Reason ?? "N/A"));
                string expiry;
                if (activeBan.ExpiresAt == 0)
                    expiry = "Permanent";
                else
                {
                    long remaining = activeBan.ExpiresAt - JsonDatabaseProvider.GetUnixTime();
                    if (remaining > 0)
                        expiry = JsonDatabaseProvider.FormatTimestamp(activeBan.ExpiresAt) + string.Format(" ({0}s remaining)", remaining);
                    else
                        expiry = JsonDatabaseProvider.FormatTimestamp(activeBan.ExpiresAt) + " (EXPIRED)";
                }
                sb.AppendLine(string.Format("  过期时间: {0}", expiry));
                sb.AppendLine(string.Format("  签发: {0} by {1}", JsonDatabaseProvider.FormatTimestamp(activeBan.IssuedAt), activeBan.IssuedBy ?? "N/A"));
            }

            sb.AppendLine(string.Format("封禁历史: {0} total ({1} active)",
                banHistory.Count, activeBan != null ? 1 : 0));

            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        // === cassie command ===

        private static ApiResponse HandleCassie(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "Usage: cassie <message>" };

            string message = string.Join(" ", args);
            try
            {
                Exiled.API.Features.Cassie.Message(message, false, true, false);
                return new ApiResponse { Success = true, Result = string.Format("CASSIE广播: {0}", message) };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("CASSIE失败: {0}", ex.Message) };
            }
        }

        // === deathlog command ===

        private static ApiResponse HandleDeathLog()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== 最近死亡(50条) ===");

            List<DeathLogEntry> entries;
            lock (_recentDeaths)
            {
                entries = new List<DeathLogEntry>(_recentDeaths);
            }

            if (entries.Count == 0)
            {
                sb.AppendLine("  暂无死亡记录");
            }
            else
            {
                for (int i = entries.Count - 1; i >= 0; i--)
                {
                    DeathLogEntry e = entries[i];
                    sb.AppendLine(string.Format("  [{0}] {1} ({2}) killed by {3} ({4}) - {5} (as {6})",
                        JsonDatabaseProvider.FormatTimestamp(e.Timestamp),
                        e.VictimName, e.VictimSteamID,
                        e.KillerName, e.KillerSteamID,
                        e.DamageType, e.Role));
                }
            }

            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        // === reserved command ===
        // Reserved slots: stored as SteamID64 list in a simple file alongside the DB
        private static readonly HashSet<string> _reservedSlots = new HashSet<string>();
        private static readonly string _reservedFile = "";
        private static readonly object _reservedLock = new object();

        static CommandExecutor()
        {
            string reservedPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EXILED", "Plugins", "exiled_http_reserved.json");
            _reservedFile = reservedPath;
            try
            {
                if (File.Exists(_reservedFile))
                {
                    string json = File.ReadAllText(_reservedFile, Encoding.UTF8);
                    List<string> list = JsonConvert.DeserializeObject<List<string>>(json);
                    if (list != null)
                    {
                        lock (_reservedLock)
                        {
                            foreach (string sid in list)
                                _reservedSlots.Add(sid);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] Failed to load reserved slots: {0}", ex.Message));
            }
        }

        private static void SaveReservedSlots()
        {
            try
            {
                List<string> list;
                lock (_reservedLock)
                {
                    list = new List<string>(_reservedSlots);
                }
                string json = JsonConvert.SerializeObject(list, Formatting.Indented);
                File.WriteAllText(_reservedFile, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] Failed to save reserved slots: {0}", ex.Message));
            }
        }

        public static bool IsReservedSlot(string steamid)
        {
            lock (_reservedLock)
            {
                return _reservedSlots.Contains(steamid);
            }
        }

        private static ApiResponse HandleReserved(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "Usage: reserved <add|remove|list> [steamid64]" };

            string action = args[0].ToLowerInvariant();

            if (action == "list")
            {
                try
                {
                    string[] list;
                    lock (_reservedLock)
                    {
                        list = new string[_reservedSlots.Count];
                        _reservedSlots.CopyTo(list);
                    }
                    if (list.Length == 0)
                        return new ApiResponse { Success = true, Result = "无保留位" };
                    return new ApiResponse { Success = true, Result = string.Format("=== 保留位({0}) ===\r\n  {1}",
                        list.Length, string.Join("\r\n  ", list)) };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = string.Format("Failed to list reserved slots: {0}", ex.Message) };
                }
            }

            if (args.Length < 2)
                return new ApiResponse { Success = false, Error = "Usage: reserved <add|remove|list> [steamid64]" };

            string steamid = args[1];

            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = string.Format("Invalid SteamID64: {0}", steamid) };

            if (action != "add" && action != "remove")
                return new ApiResponse { Success = false, Error = "Action must be 'add', 'remove', or 'list'" };

            try
            {
                if (action == "add")
                {
                    lock (_reservedLock)
                    {
                        _reservedSlots.Add(steamid);
                    }
                    SaveReservedSlots();
                    return new ApiResponse { Success = true, Result = string.Format("已添加 {0} to reserved slots. Player can join when server is full.", steamid) };
                }
                else
                {
                    bool removed;
                    lock (_reservedLock)
                    {
                        removed = _reservedSlots.Remove(steamid);
                    }
                    SaveReservedSlots();
                    if (removed)
                        return new ApiResponse { Success = true, Result = string.Format("已移除 {0} from reserved slots.", steamid) };
                    else
                        return new ApiResponse { Success = true, Result = string.Format("{0} was not in reserved slots.", steamid) };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = string.Format("保留位操作失败: {0}", ex.Message) };
            }
        }

        // === Helpers ===

        private static string GetPlayerGroup(string steamid)
        {
            try
            {
                string configPath = GetConfigPath();
                if (!File.Exists(configPath))
                    return null;

                string[] lines = File.ReadAllLines(configPath, Encoding.UTF8);
                bool inMembers = false;
                string target = steamid + "@steam";

                foreach (string line in lines)
                {
                    string trimmed = line.Trim();

                    if (trimmed == "Members:")
                    {
                        inMembers = true;
                        continue;
                    }

                    // Exit Members section when we hit another top-level section
                    if (inMembers && !trimmed.StartsWith("-") && !trimmed.StartsWith("#") && trimmed.Length > 0 &&
                        !trimmed.StartsWith(steamid) && trimmed.Contains(":"))
                    {
                        break;
                    }

                    if (inMembers && trimmed.StartsWith("-"))
                    {
                        // Format: "- 7656119XXXXXXXXXX@steam: owner"
                        if (trimmed.Contains(target + ":"))
                        {
                            int colonIdx = trimmed.LastIndexOf(':');
                            if (colonIdx > 0 && colonIdx < trimmed.Length - 1)
                            {
                                string group = trimmed.Substring(colonIdx + 1).Trim();
                                return group;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[HTTPListener] GetPlayerGroup error: {0}", ex.Message));
            }
            return null;
        }

        private static Player FindPlayer(string query)
        {
            if (SteamId64Regex.IsMatch(query))
                return Player.Get(query);
            int pid;
            if (int.TryParse(query, out pid))
                return Player.Get(pid);
            return Player.Get(query);
        }

        private static long ParseDuration(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return -1;
            input = input.Trim().ToLowerInvariant();
            if (input == "permanent" || input == "0" || input == "perm") return 0;
            Match match = Regex.Match(input, @"^(\d+)\s*(m|min|minutes?|h|hour|hours?|d|day|days?|w|week|weeks?)$");
            if (!match.Success) return -1;
            long num = long.Parse(match.Groups[1].Value);
            string unit = match.Groups[2].Value;
            switch (unit)
            {
                case "m":
                case "min":
                case "minute":
                case "minutes":
                    return num * 60;
                case "h":
                case "hour":
                case "hours":
                    return num * 3600;
                case "d":
                case "day":
                case "days":
                    return num * 86400;
                case "w":
                case "week":
                case "weeks":
                    return num * 604800;
                default:
                    return -1;
            }
        }
    }
}
