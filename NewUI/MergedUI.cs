using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using HSMHint = HintServiceMeow.Core.Models.Hints.Hint;
using HintServiceMeow.Core.Utilities;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace MergedUI;

public class MergedUIPlugin : Plugin<MergedUIConfig>
{
    public override string Name => "MergedUI";
    public override string Author => "Merged";
    public override Version Version => new(1, 0, 0);

    public static MergedUIPlugin Instance { get; private set; }
    internal Dictionary<Player, PlayerUI> PlayerUIs = new();
    private CoroutineHandle _globalLoop;

    public override void OnEnabled()
    {
        Instance = this;
        Exiled.Events.Handlers.Player.Verified += OnVerified;
        Exiled.Events.Handlers.Player.Destroying += OnDestroying;
        Exiled.Events.Handlers.Player.Died += OnDied;
        Exiled.Events.Handlers.Player.ChangingRole += OnChangingRole;
        Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
        Exiled.Events.Handlers.Server.RoundEnded += OnRoundEnded;
        _globalLoop = Timing.RunCoroutine(GlobalUpdate());
        Log.Info("[MergedUI] Loaded");
        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        Exiled.Events.Handlers.Player.Verified -= OnVerified;
        Exiled.Events.Handlers.Player.Destroying -= OnDestroying;
        Exiled.Events.Handlers.Player.Died -= OnDied;
        Exiled.Events.Handlers.Player.ChangingRole -= OnChangingRole;
        Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
        Exiled.Events.Handlers.Server.RoundEnded -= OnRoundEnded;
        if (_globalLoop.IsRunning) Timing.KillCoroutines(_globalLoop);
        foreach (var kv in PlayerUIs) kv.Value.Destroy();
        PlayerUIs.Clear();
        Instance = null;
        base.OnDisabled();
    }

    private void OnVerified(VerifiedEventArgs ev)
    {
        if (ev.Player == null) return;
        var ui = new PlayerUI(ev.Player, Config);
        PlayerUIs[ev.Player] = ui;
        ui.Init();
    }

    private void OnDestroying(DestroyingEventArgs ev)
    {
        if (ev.Player == null || !PlayerUIs.TryGetValue(ev.Player, out var ui)) return;
        ui.Destroy();
        PlayerUIs.Remove(ev.Player);
    }

    private void OnDied(DiedEventArgs ev) => UpdateDeadUI();
    private void OnChangingRole(ChangingRoleEventArgs ev) => Timing.CallDelayed(0.5f, () => UpdateDeadUI());
    private void OnRoundStarted() { foreach (var kv in PlayerUIs) kv.Value.Init(); }
    private void OnRoundEnded(RoundEndedEventArgs _) { foreach (var kv in PlayerUIs) kv.Value.Destroy(); }

    private void UpdateDeadUI()
    {
        foreach (var kv in PlayerUIs) kv.Value.UpdateDead();
    }

    private IEnumerator<float> GlobalUpdate()
    {
        while (true)
        {
            foreach (var kv in PlayerUIs)
            {
                try { kv.Value.UpdateAll(); }
                catch (Exception ex) { Log.Error($"[MergedUI] Update error: {ex.Message}"); }
            }
            yield return Timing.WaitForSeconds(0.5f);
        }
    }
}

public class PlayerUI
{
    private Player _player;
    private MergedUIConfig _config;
    private PlayerDisplay _display;

    private HSMHint_topHint;
    private HSMHint_weaponHint;
    private HSMHint_deadHint;
    private HSMHint_respawnHint;
    private HSMHint_factionHint;
    private HSMHint_h914Hint;
    private HSMHint_elevatorHint;

    public PlayerUI(Player player, MergedUIConfig config)
    {
        _player = player;
        _config = config;
        _display = PlayerDisplay.Get(player.ReferenceHub);
    }

    public void Init()
    {
        Destroy();

        // Top info hint
        _topHint = new Hint
        {
            XCoordinate = _config.TopInfoX,
            YCoordinate = _config.TopInfoY,
            FontSize = _config.TopInfoFontSize,
            YCoordinateAlign = HintServiceMeow.Core.Enum.HintVerticalAlign.Top,
        };

        // Weapon hint
        _weaponHint = new Hint
        {
            XCoordinate = _config.WeaponX,
            YCoordinate = _config.WeaponY,
            FontSize = _config.WeaponFontSize,
        };

        // Dead hint
        _deadHint = new Hint
        {
            XCoordinate = _config.DeadX,
            YCoordinate = _config.DeadY,
            FontSize = _config.DeadFontSize,
            Hide = true,
        };

        // Respawn hint
        _respawnHint = new Hint
        {
            XCoordinate = _config.RespawnX,
            YCoordinate = _config.RespawnY,
            FontSize = _config.RespawnFontSize,
            Hide = true,
        };

        // Faction count hint
        _factionHint = new Hint
        {
            XCoordinate = _config.FactionX,
            YCoordinate = _config.FactionY,
            FontSize = _config.FactionFontSize,
        };

        // 914 info hint
        _h914Hint = new Hint
        {
            XCoordinate = _config.H914X,
            YCoordinate = _config.H914Y,
            FontSize = _config.H914FontSize,
            Hide = true,
        };

        // Elevator hint
        _elevatorHint = new Hint
        {
            XCoordinate = _config.ElevatorX,
            YCoordinate = _config.ElevatorY,
            FontSize = _config.ElevatorFontSize,
            Hide = true,
        };

        if (_display != null)
        {
            _display.AddHint(_topHint);
            _display.AddHint(_weaponHint);
            _display.AddHint(_deadHint);
            _display.AddHint(_respawnHint);
            if (_config.ShowFactionCount) _display.AddHint(_factionHint);
            if (_config.Show914Info) _display.AddHint(_h914Hint);
            if (_config.ShowElevatorInfo) _display.AddHint(_elevatorHint);
        }
    }

    public void UpdateAll()
    {
        if (_player == null || !_player.IsConnected || _display == null) return;

        // Top info - server name / round time
        if (_topHint != null)
        {
            var roundTime = Round.ElapsedTime;
            var timeStr = $"{(int)roundTime.TotalMinutes:D2}:{roundTime.Seconds:D2}";
            _topHint.Text = $"<size=18>{timeStr}</size>";
        }

        // Weapon display
        if (_weaponHint != null && _player.IsAlive && _player.CurrentItem != null)
        {
            var item = _player.CurrentItem;
            _weaponHint.Text = $"<color=#FFCC00>{item.Type}</color>";
            _weaponHint.Hide = false;
        }
        else if (_weaponHint != null)
        {
            _weaponHint.Hide = true;
        }

        // Faction count
        if (_factionHint != null && !_factionHint.Hide && _config.ShowFactionCount)
        {
            var mtf = Player.List.Count(p => p.IsAlive && p.Role.Team == Team.FoundationForces);
            var chaos = Player.List.Count(p => p.IsAlive && p.Role.Team == Team.ChaosInsurgency);
            var scp = Player.List.Count(p => p.IsAlive && p.Role.Team == Team.SCPs);
            var classD = Player.List.Count(p => p.IsAlive && p.Role.Team == Team.ClassD);
            var sci = Player.List.Count(p => p.IsAlive && p.Role.Team == Team.Scientists);
            _factionHint.Text = $"<color=#00a8ff>MTF:{mtf}</color> <color=#00ff00>CI:{chaos}</color> <color=#ff0000>SCP:{scp}</color> <color=#ff9a00>CD:{classD}</color> <color=#f1c40f>SCI:{sci}</color>";
        }

        // 914 info
        if (_h914Hint != null && _config.Show914Info)
        {
            var room = Room.Get(RoomType.Lcz914);
            if (room != null && Vector3.Distance(_player.Position, room.Position) < 15f)
            {
                _h914Hint.Text = "<color=#44AAFF>[914]</color> 附近有SCP-914";
                _h914Hint.Hide = false;
            }
            else
            {
                _h914Hint.Hide = true;
            }
        }

        // Elevator info
        if (_elevatorHint != null && _config.ShowElevatorInfo)
        {
            var elevators = new[] { RoomType.EzShelter, RoomType.Lcz173, RoomType.Hcz096 };
            var nearElev = false;
            foreach (var rt in elevators)
            {
                var r = Room.Get(rt);
                if (r != null && Vector3.Distance(_player.Position, r.Position) < 12f)
                {
                    _elevatorHint.Text = $"<color=#44FF44>电梯: {rt}</color>";
                    _elevatorHint.Hide = false;
                    nearElev = true;
                    break;
                }
            }
            if (!nearElev) _elevatorHint.Hide = true;
        }
    }

    public void UpdateDead()
    {
        if (_deadHint == null || _respawnHint == null) return;

        if (!_player.IsAlive)
        {
            _deadHint.Text = "<color=#FF4444>你已死亡</color>";
            _deadHint.Hide = false;

            var remaining = RoundStart.RoundLength - Round.ElapsedTime;
            if (remaining.TotalSeconds > 0)
            {
                _respawnHint.Text = $"<color=#FFAA00>重生: {(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}</color>";
                _respawnHint.Hide = false;
            }
        }
        else
        {
            _deadHint.Hide = true;
            _respawnHint.Hide = true;
        }
    }

    public void Destroy()
    {
        if (_display != null)
        {
            if (_topHint != null) { _topHint.Hide = true; }
            if (_weaponHint != null) { _weaponHint.Hide = true; }
            if (_deadHint != null) { _deadHint.Hide = true; }
            if (_respawnHint != null) { _respawnHint.Hide = true; }
            if (_factionHint != null) { _factionHint.Hide = true; }
            if (_h914Hint != null) { _h914Hint.Hide = true; }
            if (_elevatorHint != null) { _elevatorHint.Hide = true; }
        }
    }
}

public class MergedUIConfig : IConfig
{
    public bool IsEnabled { get; set; } = true;
    public bool Debug { get; set; } = false;

    // Position settings (match 积分插件 defaults)
    public float TopInfoX { get; set; } = 0f;
    public float TopInfoY { get; set; } = 1050f;
    public int TopInfoFontSize { get; set; } = 18;

    public float WeaponX { get; set; } = 400f;
    public float WeaponY { get; set; } = 200f;
    public int WeaponFontSize { get; set; } = 20;

    public float DeadX { get; set; } = -400f;
    public float DeadY { get; set; } = 500f;
    public int DeadFontSize { get; set; } = 18;

    public float RespawnX { get; set; } = 600f;
    public float RespawnY { get; set; } = 800f;
    public int RespawnFontSize { get; set; } = 18;

    public bool ShowFactionCount { get; set; } = true;
    public float FactionX { get; set; } = 800f;
    public float FactionY { get; set; } = 900f;
    public int FactionFontSize { get; set; } = 30;

    public bool Show914Info { get; set; } = true;
    public float H914X { get; set; } = 0f;
    public float H914Y { get; set; } = 80f;
    public int H914FontSize { get; set; } = 20;

    public bool ShowElevatorInfo { get; set; } = true;
    public float ElevatorX { get; set; } = 0f;
    public float ElevatorY { get; set; } = 800f;
    public int ElevatorFontSize { get; set; } = 20;
}
