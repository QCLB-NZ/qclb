namespace RoleAutoSetup
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Exiled.API.Features;
    using PlayerRoles;

    public class EventHandlers
    {
        // NewUI 反射 — pbc → UI
        private static Assembly _newUI;
        private static Type _entityBuilderType, _positionEnumType, _uiUtilityType;

        public EventHandlers() { }
        public void Unregister() { }

        static void InitUI()
        {
            if (_newUI != null) return;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (asm.GetName().Name == "NewUI")
                {
                    _newUI = asm;
                    _entityBuilderType = asm.GetType("Avarta.UI.Entities.Entity+Builder");
                    _positionEnumType = asm.GetType("Avarta.UI.Enum.PositionEnum");
                    _uiUtilityType = asm.GetType("Avarta.UI.UiUtility");
                    break;
                }
            }
        }

        static void ShowRoleUI(Player p, string msg, float dur)
        {
            InitUI();
            if (_entityBuilderType == null) return;
            try
            {
                var b = Activator.CreateInstance(_entityBuilderType);
                var pi = Enum.ToObject(_positionEnumType, 1); // PlayerInfo
                _entityBuilderType.GetMethod("SetOwner").Invoke(b, new object[] { p });
                _entityBuilderType.GetMethod("SetPosition").Invoke(b, new object[] { pi });
                _entityBuilderType.GetMethod("SetText").Invoke(b, new object[] { msg });
                _entityBuilderType.GetMethod("IsTimer").Invoke(b, new object[] { true });
                _entityBuilderType.GetMethod("SetEndTime").Invoke(b, new object[] { dur });
                var e = _entityBuilderType.GetMethod("Build").Invoke(b, null);
                _uiUtilityType.GetMethod("Add").Invoke(null, new object[] { p, e });
            }
            catch { }
        }

        public static TeamSetup FindSetup(int id)
        {
            foreach (TeamSetup s in Main.Instance.Config.GetSetupList())
                if (s.Id == id) return s;
            return null;
        }

        public static void RunTeamSetup(TeamSetup setup, string targetRole)
        {
            List<Player> pool;
            if (!string.IsNullOrEmpty(targetRole))
            {
                string lower = targetRole.ToLower();
                pool = Player.List.Where(delegate(Player p)
                {
                    if (!p.IsConnected) return false;
                    return p.Role.Type.ToString().ToLower().Contains(lower);
                }).ToList();
                if (pool.Count < setup.TeamSize)
                {
                    var rest = Player.List.Where(delegate(Player p)
                    { return p.IsConnected && !pool.Contains(p); }).ToList();
                    while (pool.Count < setup.TeamSize && rest.Count > 0)
                    {
                        int ri = UnityEngine.Random.Range(0, rest.Count);
                        pool.Add(rest[ri]); rest.RemoveAt(ri);
                    }
                }
            }
            else
                pool = Player.List.Where(delegate(Player p) { return p.IsConnected; }).ToList();

            if (pool.Count == 0) return;
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                var t = pool[i]; pool[i] = pool[j]; pool[j] = t;
            }

            int count = pool.Count < setup.TeamSize ? pool.Count : setup.TeamSize;
            int cmdCount = setup.CommanderCount < count ? setup.CommanderCount : count;
            Log.Info("[RoleAutoSetup] " + setup.NameZh + " x" + count);

            for (int i = 0; i < count; i++)
            {
                Player player = pool[i];
                bool isCommander = (i < cmdCount);
                var cmds = isCommander ? setup.CommanderCommands : setup.MemberCommands;

                float yOff = 0f;
                foreach (string cmd in cmds)
                {
                    string c = cmd.Replace("{id}", player.Id.ToString()).Trim();
                    string[] parts = c.Split(' ');
                    string action = parts[0];

                    if (action == "pbc")
                    {
                        // pbc {id} <duration> <message> → 取第3段为秒数，第4段为完整消息
                        string[] pParts = c.Split(new char[] { ' ' }, 4);
                        if (pParts.Length >= 4)
                        {
                            int dur; int.TryParse(pParts[2], out dur); if (dur <= 0) dur = 10;
                            player.Broadcast((ushort)dur, pParts[3]);
                            ShowRoleUI(player, pParts[3], (float)dur);
                        }
                        continue;
                    }

                    if (action == "hp" && parts.Length >= 3) { float v; float.TryParse(parts[2], out v); player.Health = v; continue; }
                    if (action == "maxhp" && parts.Length >= 3) { float v; float.TryParse(parts[2], out v); player.MaxHealth = v; continue; }
                    if (action == "forceclass" && parts.Length >= 3)
                    {
                        RoleTypeId r; if (Enum.TryParse(parts[1], out r))
                            player.Role.Set(r, Exiled.API.Enums.SpawnReason.ForceClass, RoleSpawnFlags.None);
                        continue;
                    }
                    if (action == "give" && parts.Length >= 2)
                    {
                        ItemType it; int ii;
                        if (Enum.TryParse(parts[1], out it)) player.AddItem(it);
                        else if (int.TryParse(parts[1], out ii)) player.AddItem((ItemType)ii);
                        continue;
                    }
                    if (action == "setname")
                    {
                        int si = c.IndexOf(' '); if (si > 0) player.DisplayNickname = c.Substring(si + 1);
                        continue;
                    }
                    if (action == "disarm") { player.ClearInventory(); continue; }

                    // 控制台命令
                    if (action == "pfx" || action == "enchant" || action == "ahp" || action == "hs"
                        || action == "ckeycard" || action == "free" || action == "forceequip"
                        || action == "changeside" || action == "doortp" || action == "skin"
                        || action == "nametag" || action == "headtextset" || action == "hds")
                    { try { Server.ExecuteCommand(c); } catch { } continue; }

                    Log.Warn("[RoleAutoSetup] Unknown: " + action);
                }
            }
        }
    }
}
