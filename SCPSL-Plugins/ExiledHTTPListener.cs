using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Exiled.API.Features;
using Exiled.API.Enums;
using Exiled.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExiledHTTPListener
{
    public class PluginConfig
    {
        public int Port { get; set; } = 8888;
        public string ApiKey { get; set; } = "change-me-to-a-random-string";
        public bool BindLocalOnly { get; set; } = false;
    }

    public class ApiRequest
    {
        [JsonProperty("command")]
        public string Command { get; set; } = "";
    }

    public class ApiResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result", NullValueHandling = NullValueHandling.Ignore)]
        public string? Result { get; set; }

        [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
        public string? Error { get; set; }
    }

    public class Plugin : Plugin<PluginConfig>
    {
        public override string Name => "ExiledHTTPListener";
        public override string Author => "Claude";
        public override Version Version => new Version(1, 0, 0);
        public override PluginPriority Priority => PluginPriority.Default;

        private HttpListenerThread? _listener;
        private static Plugin? _instance;

        public static Plugin Instance => _instance!;

        public override void OnEnabled()
        {
            _instance = this;
            _listener = new HttpListenerThread(Config.Port, Config.ApiKey, Config.BindLocalOnly);
            _listener.Start();
            Log.Info($"[HTTPListener] Started on port {Config.Port} (LocalOnly={Config.BindLocalOnly})");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            _listener?.Stop();
            _listener = null;
            _instance = null;
            Log.Info("[HTTPListener] Stopped");
            base.OnDisabled();
        }
    }

    public class HttpListenerThread
    {
        private readonly int _port;
        private readonly string _apiKey;
        private readonly bool _localOnly;
        private TcpListener? _tcpListener;
        private Thread? _thread;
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
            _thread = new Thread(ListenLoop)
            {
                Name = "ExiledHTTPListener",
                IsBackground = true
            };
            _thread.Start();
        }

        public void Stop()
        {
            _running = false;
            try { _tcpListener?.Stop(); } catch { }
            _thread?.Join(3000);
        }

        private void ListenLoop()
        {
            var addr = _localOnly ? IPAddress.Loopback : IPAddress.Any;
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

                    ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[HTTPListener] Fatal error: {ex}");
            }
            finally
            {
                try { _tcpListener?.Stop(); } catch { }
            }
        }

        private void HandleClient(TcpClient client)
        {
            using (client)
            {
                client.ReceiveTimeout = 5000;
                client.SendTimeout = 5000;
                try
                {
                    var stream = client.GetStream();
                    var request = ReadHttpRequest(stream);
                    if (request == null)
                    {
                        SendResponse(stream, 400, new ApiResponse { Success = false, Error = "Bad request" });
                        return;
                    }

                    var (method, path, headers, body) = request.Value;

                    if (method != "POST" || path != "/api/execute")
                    {
                        SendResponse(stream, 404, new ApiResponse { Success = false, Error = "Not found. Use POST /api/execute" });
                        return;
                    }

                    var apiKey = headers.GetValueOrDefault("x-api-key", "");
                    if (apiKey != _apiKey)
                    {
                        SendResponse(stream, 401, new ApiResponse { Success = false, Error = "Invalid API key" });
                        return;
                    }

                    ApiRequest? req;
                    try
                    {
                        req = JsonConvert.DeserializeObject<ApiRequest>(body);
                    }
                    catch
                    {
                        SendResponse(stream, 400, new ApiResponse { Success = false, Error = "Invalid JSON body" });
                        return;
                    }

                    if (req == null || string.IsNullOrWhiteSpace(req.Command))
                    {
                        SendResponse(stream, 400, new ApiResponse { Success = false, Error = "Missing 'command' field" });
                        return;
                    }

                    var result = CommandExecutor.Execute(req.Command.Trim());
                    SendResponse(stream, 200, result);
                }
                catch (Exception ex)
                {
                    Log.Error($"[HTTPListener] Client handler error: {ex}");
                }
            }
        }

        private (string method, string path, Dictionary<string, string> headers, string body)? ReadHttpRequest(NetworkStream stream)
        {
            var buffer = new byte[8192];
            var sb = new StringBuilder();
            int totalRead = 0;

            while (totalRead < 65536)
            {
                int read;
                try
                {
                    read = stream.Read(buffer, 0, buffer.Length);
                }
                catch
                {
                    return null;
                }
                if (read == 0) break;

                sb.Append(Encoding.ASCII.GetString(buffer, 0, read));
                totalRead += read;

                var text = sb.ToString();
                var headerEnd = text.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                if (headerEnd < 0) continue;

                var headerSection = text.Substring(0, headerEnd);
                var lines = headerSection.Split(new[] { "\r\n" }, StringSplitOptions.None);
                if (lines.Length == 0) return null;

                var requestLine = lines[0].Split(' ');
                if (requestLine.Length < 2) return null;
                var method = requestLine[0].ToUpperInvariant();
                var path = requestLine[1];

                var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 1; i < lines.Length; i++)
                {
                    var colonIdx = lines[i].IndexOf(':');
                    if (colonIdx > 0)
                    {
                        var key = lines[i].Substring(0, colonIdx).Trim();
                        var value = lines[i].Substring(colonIdx + 1).Trim();
                        headers[key] = value;
                    }
                }

                var contentLength = 0;
                if (headers.TryGetValue("Content-Length", out var clStr))
                    int.TryParse(clStr, out contentLength);

                var bodyStart = headerEnd + 4;
                var body = text.Substring(bodyStart);

                while (body.Length < contentLength && totalRead < 65536)
                {
                    try { read = stream.Read(buffer, 0, Math.Min(buffer.Length, contentLength - body.Length)); }
                    catch { return null; }
                    if (read == 0) break;
                    body += Encoding.UTF8.GetString(buffer, 0, read);
                    totalRead += read;
                }

                return (method, path, headers, body);
            }
            return null;
        }

        private void SendResponse(NetworkStream stream, int statusCode, ApiResponse response)
        {
            var json = JsonConvert.SerializeObject(response);
            var statusText = statusCode switch
            {
                200 => "OK",
                400 => "Bad Request",
                401 => "Unauthorized",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Unknown"
            };
            var resp = $"HTTP/1.1 {statusCode} {statusText}\r\nContent-Type: application/json; charset=utf-8\r\nContent-Length: {Encoding.UTF8.GetByteCount(json)}\r\nConnection: close\r\n\r\n{json}";
            var bytes = Encoding.UTF8.GetBytes(resp);
            try { stream.Write(bytes, 0, bytes.Length); } catch { }
        }
    }

    public static class CommandExecutor
    {
        private static readonly Regex SteamId64Regex = new Regex(@"^\d{17}$", RegexOptions.Compiled);

        public static ApiResponse Execute(string rawCommand)
        {
            try
            {
                var parts = rawCommand.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                    return new ApiResponse { Success = false, Error = "Empty command" };

                var cmd = parts[0].ToLowerInvariant();
                var args = parts.Skip(1).ToArray();

                switch (cmd)
                {
                    case "serverinfo": return HandleServerInfo();
                    case "players": return HandlePlayers();
                    case "whitelist": return HandleWhitelist(args);
                    case "ban": return HandleBan(args);
                    case "unban": return HandleUnban(args);
                    case "bans": return HandleBans();
                    case "kick": return HandleKick(args);
                    default:
                        return new ApiResponse { Success = false, Error = $"Unknown command: {cmd}" };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = $"Command error: {ex.Message}" };
            }
        }

        private static ApiResponse HandleServerInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Server Name: {Server.Name}");
            sb.AppendLine($"Players: {Server.PlayerCount}/{Server.MaxPlayers}");
            sb.AppendLine($"TPS: {Server.Tps:F1}");
            sb.AppendLine($"Friendly Fire: {(Server.FriendlyFire ? "ON" : "OFF")}");
            sb.AppendLine($"Round Started: {Round.IsStarted}");
            if (Round.IsStarted)
            {
                var elapsed = Round.ElapsedTime;
                sb.AppendLine($"Round Time: {elapsed.Minutes:D2}:{elapsed.Seconds:D2}");
            }
            var ip = Server.IpAddress;
            var port = Server.Port;
            sb.AppendLine($"Address: {ip}:{port}");
            var ver = GameCore.Version.VersionString;
            sb.AppendLine($"Game Version: {ver}");
            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        private static ApiResponse HandlePlayers()
        {
            var players = Player.List.Where(p => p.IsConnected).ToList();
            if (players.Count == 0)
                return new ApiResponse { Success = true, Result = "No players online." };

            var sb = new StringBuilder();
            sb.AppendLine($"Online Players: {players.Count}/{Server.MaxPlayers}");
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                var name = p.Nickname;
                var uid = p.UserId ?? "unknown";
                var id = p.Id;
                var role = p.Role?.Type.ToString() ?? "Unknown";
                var isOverwatch = p.IsOverwatchEnabled ? " [OW]" : "";
                var isMuted = p.IsMuted ? " [MUTED]" : "";
                var isIntercom = p.IsIntercomMuted ? " [IC-MUTED]" : "";
                sb.AppendLine($"{i + 1}. [{id}] {name} | {uid} | {role}{isOverwatch}{isMuted}{isIntercom}");
            }
            return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
        }

        private static ApiResponse HandleWhitelist(string[] args)
        {
            if (args.Length == 0)
            {
                try
                {
                    var wl = Server.WhiteList;
                    var sb = new StringBuilder();
                    sb.AppendLine($"Whitelist Enabled: {Server.WhiteListEnabled}");
                    sb.AppendLine($"Entries: {wl.Count}");
                    foreach (var entry in wl)
                    {
                        sb.AppendLine($"  {entry}");
                    }
                    return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = $"Failed to read whitelist: {ex.Message}" };
                }
            }

            var action = args[0].ToLowerInvariant();
            if (action == "add")
            {
                if (args.Length < 2)
                    return new ApiResponse { Success = false, Error = "Usage: whitelist add <steamid64>" };
                var steamid = args[1];
                if (!SteamId64Regex.IsMatch(steamid))
                    return new ApiResponse { Success = false, Error = $"Invalid SteamID64: {steamid}" };

                try
                {
                    Server.WhiteList.Add(steamid);
                    return new ApiResponse { Success = true, Result = $"Added {steamid} to whitelist." };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = $"Failed: {ex.Message}" };
                }
            }

            if (action == "remove")
            {
                if (args.Length < 2)
                    return new ApiResponse { Success = false, Error = "Usage: whitelist remove <steamid64>" };
                var steamid = args[1];
                if (!SteamId64Regex.IsMatch(steamid))
                    return new ApiResponse { Success = false, Error = $"Invalid SteamID64: {steamid}" };

                try
                {
                    if (Server.WhiteList.Remove(steamid))
                        return new ApiResponse { Success = true, Result = $"Removed {steamid} from whitelist." };
                    return new ApiResponse { Success = false, Error = $"{steamid} not found in whitelist." };
                }
                catch (Exception ex)
                {
                    return new ApiResponse { Success = false, Error = $"Failed: {ex.Message}" };
                }
            }

            return new ApiResponse { Success = false, Error = $"Unknown whitelist action: {action}. Use: list, add, remove" };
        }

        private static ApiResponse HandleBan(string[] args)
        {
            if (args.Length < 3)
                return new ApiResponse { Success = false, Error = "Usage: ban <steamid64|playerid|name> <duration> <reason>" };

            var targetStr = args[0];
            var durationStr = args[1];
            var reason = string.Join(" ", args.Skip(2));

            var duration = ParseDuration(durationStr);
            if (duration < 0)
                return new ApiResponse { Success = false, Error = $"Invalid duration: {durationStr}. Use: 30m, 1h, 7d, 1w, permanent (or 0)" };

            Player? target = FindPlayer(targetStr);
            if (target == null)
                return new ApiResponse { Success = false, Error = $"Player not found: {targetStr}" };

            try
            {
                target.Ban(duration, reason);
                var durText = duration == 0 ? "permanent" : durationStr;
                return new ApiResponse { Success = true, Result = $"Banned {target.Nickname} ({target.UserId}) for {durText}. Reason: {reason}" };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = $"Ban failed: {ex.Message}" };
            }
        }

        private static ApiResponse HandleUnban(string[] args)
        {
            if (args.Length < 1)
                return new ApiResponse { Success = false, Error = "Usage: unban <steamid64>" };

            var steamid = args[0];
            if (!SteamId64Regex.IsMatch(steamid))
                return new ApiResponse { Success = false, Error = $"Invalid SteamID64: {steamid}" };

            try
            {
                if (BanHandler.RemoveBan(steamid, BanHandler.BanType.UserId))
                    return new ApiResponse { Success = true, Result = $"Unbanned {steamid}." };
                return new ApiResponse { Success = false, Error = $"No active ban found for {steamid}." };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = $"Unban failed: {ex.Message}" };
            }
        }

        private static ApiResponse HandleBans()
        {
            try
            {
                var bans = BanHandler.GetBans(BanHandler.BanType.UserId);
                var sb = new StringBuilder();
                sb.AppendLine($"Total Bans: {bans.Count}");
                foreach (var ban in bans)
                {
                    var expiry = ban.GetEndDate();
                    var expiryStr = expiry.Year > 2100 ? "Permanent" : expiry.ToString("yyyy-MM-dd HH:mm");
                    var issuer = ban.Issuer ?? "Unknown";
                    sb.AppendLine($"  {ban.Id} | {ban.UserId} | Issuer: {issuer} | Expires: {expiryStr} | Reason: {ban.Reason}");
                }
                if (bans.Count == 0)
                    sb.AppendLine("  No active bans.");
                return new ApiResponse { Success = true, Result = sb.ToString().TrimEnd() };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = $"Failed to get bans: {ex.Message}" };
            }
        }

        private static ApiResponse HandleKick(string[] args)
        {
            if (args.Length < 2)
                return new ApiResponse { Success = false, Error = "Usage: kick <steamid64|playerid|name> <reason>" };

            var targetStr = args[0];
            var reason = string.Join(" ", args.Skip(1));

            Player? target = FindPlayer(targetStr);
            if (target == null)
                return new ApiResponse { Success = false, Error = $"Player not found: {targetStr}" };

            try
            {
                target.Kick(reason);
                return new ApiResponse { Success = true, Result = $"Kicked {target.Nickname} ({target.UserId}). Reason: {reason}" };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Error = $"Kick failed: {ex.Message}" };
            }
        }

        private static Player? FindPlayer(string query)
        {
            if (SteamId64Regex.IsMatch(query))
                return Player.Get(query);
            if (int.TryParse(query, out int pid))
                return Player.Get(pid);
            return Player.Get(query);
        }

        private static long ParseDuration(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return -1;
            input = input.Trim().ToLowerInvariant();
            if (input == "permanent" || input == "0" || input == "perm") return 0;
            var match = Regex.Match(input, @"^(\d+)\s*(m|min|minutes?|h|hour|hours?|d|day|days?|w|week|weeks?)$");
            if (!match.Success) return -1;
            var num = long.Parse(match.Groups[1].Value);
            var unit = match.Groups[2].Value;
            return unit switch
            {
                "m" or "min" or "minutes" or "minute" => num * 60,
                "h" or "hour" or "hours" => num * 3600,
                "d" or "day" or "days" => num * 86400,
                "w" or "week" or "weeks" => num * 604800,
                _ => -1
            };
        }
    }
}
