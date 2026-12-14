using System.Collections.Generic;
using System.Threading.Tasks;
using Avarta.UI.Net;
using Avarta.UI;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;

namespace Avarta.UI.Data
{
    public static class PlayerDataManager
    {

        private static readonly Dictionary<string, string> UidCache = new();

        private static readonly Dictionary<string, int> LevelCache = new();

        private static string _roundId = "000000";

        public static string GetUid(string steamId)
            => UidCache.TryGetValue(steamId, out var uid) ? uid : "-----";

        public static int GetLevel(string steamId)
            => LevelCache.TryGetValue(steamId, out var lv) ? lv : 0;

        public static string RoundId => _roundId;

        private static bool _registered;

        public static void Register()
        {
            if (_registered) return;
            _registered = true;
            Exiled.Events.Handlers.Player.Verified += OnVerified;
            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
        }

        public static void Unregister()
        {
            if (!_registered) return;
            _registered = false;
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
        }

        private static void OnVerified(VerifiedEventArgs ev)
        {
            Timing.RunCoroutine(LoadPlayerData(ev.Player));
        }

        private static IEnumerator<float> LoadPlayerData(Player player)
        {
            var sid = player.UserId;

            var pd = Task.Run(() => ApiClient.Get<PlayerDataDto>($"api/playerdata/{sid}")).Result;
            if (pd == null || string.IsNullOrEmpty(pd.uid))
            {

                yield return Timing.WaitForOneFrame;
                var list = Task.Run(() => ApiClient.Get<List<PlayerDataDto>>("api/playerdata")).Result;
                int maxUid = 0;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        if (int.TryParse(item.uid, out var n) && n > maxUid)
                            maxUid = n;
                    }
                }
                var newUid = (maxUid + 1).ToString("D5");
                Task.Run(() => ApiClient.Post("api/playerdata",
                    new { steamid = sid, uid = newUid })).Wait();
                lock (UidCache) { UidCache[sid] = newUid; }
            }
            else
            {
                lock (UidCache) { UidCache[sid] = pd.uid; }
            }

            yield return Timing.WaitForOneFrame;
            var expData = Task.Run(() => ApiClient.Get<ExpDto>($"api/exp/{sid}")).Result;
            int level = 0;
            if (expData != null)
            {
                level = expData.exp / 500;
                lock (LevelCache) { LevelCache[sid] = level; }
            }

            player.DisplayNickname = $"[Lv.{level}]{player.Nickname}";

            yield return Timing.WaitForOneFrame;
            var permData = Task.Run(() => ApiClient.Get<PermissionDto>($"api/permission/{sid}/{Config.ServerTag}")).Result;
            if (permData != null && !string.IsNullOrEmpty(permData.group))
            {
                try
                {
                    if (Exiled.Permissions.Extensions.Permissions.Groups.TryGetValue(permData.group, out var grp))
                    {
                        if (!grp.Members.Contains(sid))
                        {
                            grp.Members.Add(sid);
                            Exiled.Permissions.Extensions.Permissions.Save();
                        }
                    }
                }
                catch { }
            }
        }

        private static void OnRoundStarted()
        {
            Timing.RunCoroutine(FetchRoundId());
        }

        private static readonly System.Random _rng = new();
        private const string IdChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        private static string GenRoundId()
        {
            var buf = new char[6];
            lock (_rng) { for (int i = 0; i < 6; i++) buf[i] = IdChars[_rng.Next(IdChars.Length)]; }
            return new string(buf);
        }

        private static IEnumerator<float> FetchRoundId()
        {
            yield return Timing.WaitForSeconds(1f);
            var list = Task.Run(() => ApiClient.Get<List<RoundIdDto>>("api/roundid")).Result;
            var existing = new HashSet<string>();
            if (list != null)
                foreach (var item in list)
                    existing.Add(item.roundid);

            string newId;
            do { newId = GenRoundId(); }
            while (existing.Contains(newId));

            Task.Run(() => ApiClient.Post("api/roundid",
                new { roundid = newId })).Wait();
            _roundId = newId;
        }

        private class PlayerDataDto { public string steamid; public string uid; }
        private class ExpDto { public int exp; }
        private class RoundIdDto { public string roundid; }
        private class PermissionDto { public string group; }
    }
}
