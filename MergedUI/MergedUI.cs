using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace MergedUI
{
    public class MergedUIPlugin : Plugin<MergedUIConfig>
    {
        public override string Name => "MergedUI";
        public override string Author => "Merged";
        public override Version Version => new(1, 0, 0);
        public static MergedUIPlugin Instance { get; private set; }
        private CoroutineHandle _loop;

        public override void OnEnabled()
        {
            Instance = this;
            _loop = Timing.RunCoroutine(UpdateLoop());
            Log.Info("[MergedUI] Loaded");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            if (_loop.IsRunning) Timing.KillCoroutines(_loop);
            Instance = null;
            base.OnDisabled();
        }

        IEnumerator<float> UpdateLoop()
        {
            while (true)
            {
                foreach (var p in Player.List)
                {
                    if (p == null || !p.IsConnected) continue;
                    try { ShowUI(p); } catch { }
                }
                yield return Timing.WaitForSeconds(0.5f);
            }
        }

        void ShowUI(Player p)
        {
            var cfg = Config;
            var sb = new System.Text.StringBuilder();

            // Voffset header (like Unnamed does)
            sb.Append("<voffset=8em><size=70%><line-height=100%>");

            // Top spacing
            for (int i = 0; i < 20; i++) sb.Append("\n");

            // Top info - round time
            var t = Round.ElapsedTime;
            sb.AppendFormat("<size={0}><color=#FFFFFF>{1:D2}:{2:D2}</color></size>\n",
                cfg.TopInfoFontSize, (int)t.TotalMinutes, t.Seconds);

            // Weapon display
            if (p.IsAlive && p.CurrentItem != null)
            {
                sb.AppendFormat("<size={0}><color=#FFCC00>武器: {1}</color></size>\n",
                    cfg.WeaponFontSize, p.CurrentItem.Type);
            }

            // Dead / Respawn
            if (!p.IsAlive)
            {
                sb.AppendFormat("<size={0}><color=#FF4444>已死亡</color></size>\n", cfg.DeadFontSize);
                sb.AppendFormat("<size={0}><color=#FFAA00>等待重生...</color></size>\n", cfg.RespawnFontSize);
            }

            // Faction counts
            if (cfg.ShowFactionCount)
            {
                int mtf = Player.List.Count(x => x.IsAlive && x.Role.Team == Team.FoundationForces);
                int chaos = Player.List.Count(x => x.IsAlive && x.Role.Team == Team.ChaosInsurgency);
                int scp = Player.List.Count(x => x.IsAlive && x.Role.Team == Team.SCPs);
                int cd = Player.List.Count(x => x.IsAlive && x.Role.Team == Team.ClassD);
                int sci = Player.List.Count(x => x.IsAlive && x.Role.Team == Team.Scientists);
                sb.AppendFormat("<size={0}>", cfg.FactionFontSize);
                sb.AppendFormat("<color=#00a8ff>MTF:{0}</color> ", mtf);
                sb.AppendFormat("<color=#00ff00>CI:{1}</color> ", chaos);
                sb.AppendFormat("<color=#ff0000>SCP:{2}</color> ", scp);
                sb.AppendFormat("<color=#ff9a00>CD:{3}</color> ", cd);
                sb.AppendFormat("<color=#f1c40f>SCI:{4}</color>", sci);
                sb.Append("</size>\n");
            }

            // 914 info
            if (cfg.Show914Info)
            {
                var r = Room.Get(RoomType.Lcz914);
                if (r != null && Vector3.Distance(p.Position, r.Position) < 15f)
                {
                    sb.AppendFormat("<size={0}><color=#44AAFF>[SCP-914 附近]</color></size>\n", cfg.H914FontSize);
                }
            }

            // Elevator info
            if (cfg.ShowElevatorInfo)
            {
                foreach (var rt in new[] { RoomType.EzShelter, RoomType.Lcz173, RoomType.Hcz096 })
                {
                    var r = Room.Get(rt);
                    if (r != null && Vector3.Distance(p.Position, r.Position) < 12f)
                    {
                        sb.AppendFormat("<size={0}><color=#44FF44>电梯: {1}</color></size>\n", cfg.ElevatorFontSize, rt);
                        break;
                    }
                }
            }

            // Footer - UID / RoundId / Level (like Unnamed does)
            sb.AppendFormat("\n<size=22>Round Time: {0:D2}:{1:D2}</size>", (int)t.TotalMinutes, t.Seconds);

            sb.Append("</voffset></size>");

            p.ShowHint(sb.ToString(), 1.5f);
        }
    }

    public class MergedUIConfig : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; }
        public float TopInfoX { get; set; }
        public float TopInfoY { get; set; }
        public int TopInfoFontSize { get; set; } = 18;
        public float WeaponX { get; set; }
        public float WeaponY { get; set; }
        public int WeaponFontSize { get; set; } = 20;
        public float DeadX { get; set; }
        public float DeadY { get; set; }
        public int DeadFontSize { get; set; } = 18;
        public float RespawnX { get; set; }
        public float RespawnY { get; set; }
        public int RespawnFontSize { get; set; } = 18;
        public bool ShowFactionCount { get; set; } = true;
        public float FactionX { get; set; }
        public float FactionY { get; set; }
        public int FactionFontSize { get; set; } = 30;
        public bool Show914Info { get; set; } = true;
        public float H914X { get; set; }
        public float H914Y { get; set; }
        public int H914FontSize { get; set; } = 20;
        public bool ShowElevatorInfo { get; set; } = true;
        public float ElevatorX { get; set; }
        public float ElevatorY { get; set; }
        public int ElevatorFontSize { get; set; } = 20;
    }
}
