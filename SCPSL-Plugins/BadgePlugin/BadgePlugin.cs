using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Newtonsoft.Json;

namespace BadgePlugin
{
    public class PluginConfig : IConfig
    {
        public bool IsEnabled { get; set; }
        public bool Debug { get; set; }

        public PluginConfig()
        {
            IsEnabled = true;
            Debug = false;
        }
    }

    // Matches ExiledHTTPListener's PlayerRecord JSON schema
    [JsonObject(MemberSerialization.OptOut)]
    public class DbPlayer
    {
        [JsonProperty("steamid")]
        public string SteamID;

        [JsonProperty("name")]
        public string Name;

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

    // Matches ExiledHTTPListener's BanRecord JSON schema (read-only, never modified by BadgePlugin)
    [JsonObject(MemberSerialization.OptOut)]
    public class DbBan
    {
        [JsonProperty("id")]
        public string Id;

        [JsonProperty("steamid")]
        public string SteamID;

        [JsonProperty("name")]
        public string Name;

        [JsonProperty("reason")]
        public string Reason;

        [JsonProperty("duration")]
        public long Duration;

        [JsonProperty("issued_by")]
        public string IssuedBy;

        [JsonProperty("issued_at")]
        public long IssuedAt;

        [JsonProperty("expires_at")]
        public long ExpiresAt;

        [JsonProperty("active")]
        public bool Active;

        [JsonProperty("unbanned_at")]
        public long UnbannedAt;

        [JsonProperty("unbanned_by")]
        public string UnbannedBy;
    }

    [JsonObject(MemberSerialization.OptOut)]
    public class SharedDB
    {
        [JsonProperty("players")]
        public Dictionary<string, DbPlayer> Players = new Dictionary<string, DbPlayer>();

        [JsonProperty("bans")]
        public List<DbBan> Bans = new List<DbBan>();
    }

    public class BadgePlugin : Plugin<PluginConfig>
    {
        public static BadgePlugin Instance;
        private SharedDB _db;
        private string _filePath;
        private readonly object _lock = new object();

        public override string Name { get { return "BadgePlugin"; } }
        public override string Author { get { return "Claude"; } }
        public override Version Version { get { return new Version(1, 1, 0); } }

        public override void OnEnabled()
        {
            Instance = this;

            string pluginsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EXILED", "Plugins");
            // Same DB as ExiledHTTPListener
            _filePath = Path.Combine(pluginsDir, "exiled_http_db.json");

            LoadDB();

            Exiled.Events.Handlers.Player.Verified += new CustomEventHandler<VerifiedEventArgs>(OnPlayerVerified);

            int badgeCount = 0;
            foreach (var p in _db.Players.Values)
                if (!string.IsNullOrEmpty(p.BadgeText)) badgeCount++;

            Log.Info(string.Format("[BadgePlugin] Loaded {0} badges from {1}",
                badgeCount, _filePath));

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.Verified -= new CustomEventHandler<VerifiedEventArgs>(OnPlayerVerified);

            SaveDB();

            Instance = null;
            _db = null;

            base.OnDisabled();
        }

        private void LoadDB()
        {
            lock (_lock)
            {
                try
                {
                    if (File.Exists(_filePath))
                    {
                        string json = File.ReadAllText(_filePath, Encoding.UTF8);
                        _db = JsonConvert.DeserializeObject<SharedDB>(json) ?? new SharedDB();
                    }
                    else
                    {
                        _db = new SharedDB();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("[BadgePlugin] Failed to load DB: {0}", ex.Message));
                    string backup = _filePath + ".corrupted." + DateTime.UtcNow.Ticks;
                    try { File.Move(_filePath, backup); } catch {}
                    _db = new SharedDB();
                }
            }
        }

        private void SaveDB()
        {
            lock (_lock)
            {
                try
                {
                    string json = JsonConvert.SerializeObject(_db, Formatting.Indented);
                    string tmpPath = _filePath + ".tmp";
                    File.WriteAllText(tmpPath, json, Encoding.UTF8);
                    if (File.Exists(_filePath))
                        File.Delete(_filePath);
                    File.Move(tmpPath, _filePath);
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("[BadgePlugin] Failed to save DB: {0}", ex.Message));
                }
            }
        }

        // ---- Public API ----

        public bool SetBadge(string steamId64, string text, string color)
        {
            lock (_lock)
            {
                if (!_db.Players.ContainsKey(steamId64))
                {
                    _db.Players[steamId64] = new DbPlayer
                    {
                        SteamID = steamId64,
                        FirstSeen = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                        LastSeen = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    };
                }
                _db.Players[steamId64].BadgeText = text;
                _db.Players[steamId64].BadgeColor = color;
            }
            SaveDB();
            return true;
        }

        public bool ClearBadge(string steamId64)
        {
            lock (_lock)
            {
                if (_db.Players.ContainsKey(steamId64))
                {
                    _db.Players[steamId64].BadgeText = null;
                    _db.Players[steamId64].BadgeColor = null;
                    SaveDB();
                    return true;
                }
                return false;
            }
        }

        public string GetBadgeText(string steamId64)
        {
            lock (_lock)
            {
                if (_db.Players.ContainsKey(steamId64))
                    return _db.Players[steamId64].BadgeText;
                return null;
            }
        }

        public string GetBadgeColor(string steamId64)
        {
            lock (_lock)
            {
                if (_db.Players.ContainsKey(steamId64))
                    return _db.Players[steamId64].BadgeColor;
                return null;
            }
        }

        public int GetBadgeCount()
        {
            int count = 0;
            lock (_lock)
            {
                foreach (var p in _db.Players.Values)
                    if (!string.IsNullOrEmpty(p.BadgeText))
                        count++;
            }
            return count;
        }

        // ---- Event handlers ----

        private void OnPlayerVerified(VerifiedEventArgs ev)
        {
            try
            {
                Player player = ev.Player;
                if (player == null) { Log.Debug("[BadgePlugin] Verified: player null"); return; }
                string steamid = player.UserId;
                if (string.IsNullOrEmpty(steamid)) { Log.Debug("[BadgePlugin] Verified: steamid empty"); return; }

                // Strip @auth suffix
                int at = steamid.IndexOf('@');
                if (at > 0) steamid = steamid.Substring(0, at);

                Log.Debug(string.Format("[BadgePlugin] Verified: {0} ({1})", player.Nickname, steamid));

                DbPlayer record;
                lock (_lock)
                {
                    if (!_db.Players.TryGetValue(steamid, out record))
                    {
                        Log.Debug(string.Format("[BadgePlugin] Verified: {0} not in DB", steamid));
                        return;
                    }
                }

                if (record == null || string.IsNullOrEmpty(record.BadgeText))
                {
                    Log.Debug(string.Format("[BadgePlugin] Verified: {0} has no badge text", steamid));
                    return;
                }

                // Apply badge TEXT only (game locks badge color to role in config_remoteadmin.txt)
                string bt = record.BadgeText;
                player.ReferenceHub.serverRoles.Network_myText = bt;
                Log.Info(string.Format("[BadgePlugin] Applied badge '{0}' to {1} ({2})",
                    bt, player.Nickname, steamid));
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("[BadgePlugin] OnPlayerVerified error: {0}", ex));
            }
        }
    }
}
