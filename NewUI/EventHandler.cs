using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace 不知道该叫啥
{
    public class EventHandler
    {
        private bool _giveDClassKeycard = false;
        private bool _nightVisionEnabled = false;

        // SCP statistics: [Health, HumeShield]
        internal static Dictionary<RoleTypeId, float[]> ScpStats = new Dictionary<RoleTypeId, float[]>
        {
            [RoleTypeId.Scp173] = new float[] { 10000f, 1500f },
            [RoleTypeId.Scp3114] = new float[] { 5000f, 1000f },
            [RoleTypeId.Scp049] = new float[] { 3000f, 800f },
            [RoleTypeId.Scp096] = new float[] { 3500f, 1000f },
            [RoleTypeId.Scp106] = new float[] { 2500f, 600f },
            [RoleTypeId.Scp939] = new float[] { 3000f, 500f },
            [RoleTypeId.Scp079] = new float[] { 1000f, 0f },
        };

        // SCP-207 intensity per SCP type
        internal static Dictionary<RoleTypeId, byte> Scp207Intensity = new Dictionary<RoleTypeId, byte>
        {
            [RoleTypeId.Scp173] = 4,
            [RoleTypeId.Scp096] = 3,
            [RoleTypeId.Scp106] = 3,
            [RoleTypeId.Scp049] = 3,
            [RoleTypeId.Scp939] = 4,
            [RoleTypeId.Scp3114] = 2,
        };

        private bool _warheadHookRegistered = false;

        // ========================
        // FIX #2 & #3: Night vision now triggers on Warhead.Detonated instead of 15-minute timer
        // ========================
        internal void OnWarheadDetonated()
        {
            if (_nightVisionEnabled) return;
            _nightVisionEnabled = true;

            try
            {
                foreach (var player in Player.List)
                {
                    if (player == null || !player.IsConnected || !player.IsAlive) continue;
                    // Apply to human teams (Team > 0 means non-SCP)
                    if ((int)player.Role.Team > 0)
                    {
                        ApplyNightVisionEffects(player);
                    }
                }
                Log.Info("[不知道该叫啥] 核弹已引爆，已为所有人类施加夜视+雾视效果");
            }
            catch (Exception ex)
            {
                Log.Error("[不知道该叫啥] 核弹夜视效果施加失败: " + ex.Message);
            }
        }

        internal void OnRoundStarted()
        {
            _giveDClassKeycard = true;

            // 10 seconds after round start: stop giving Class-D keycards
            Timing.CallDelayed(10f, () =>
            {
                _giveDClassKeycard = false;
            });

            // FIX #2: REMOVED the 900-second (15 minute) timer that gave night vision
            // Night vision now triggers on Warhead.Detonated event instead
            // Timing.CallDelayed(900f, () => { ... });  <-- REMOVED

            // Register warhead hook if not already done
            if (!_warheadHookRegistered)
            {
                Exiled.Events.Handlers.Warhead.Detonated += OnWarheadDetonated;
                _warheadHookRegistered = true;
            }

            SpawnItemsIn914();
        }

        internal void OnSpawned(SpawnedEventArgs ev)
        {
            if (ev.Player == null || !ev.Player.IsConnected) return;

            Timing.CallDelayed(0.5f, () =>
            {
                try
                {
                    var player = ev.Player;
                    if (player == null || !player.IsConnected) return;

                    if (player.Role.Team == Team.SCPs)
                    {
                        HandleScpSpawn(player);
                    }
                    else
                    {
                        HandleHumanSpawn(player);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("[不知道该叫啥] 处理出生事件失败: " + ex.Message);
                }
            });
        }

        // ========================
        // FIX #1: Only apply SCP-207 if Round is actually started (not in lobby)
        // ========================
        internal void HandleScpSpawn(Player player)
        {
            try
            {
                var roleType = player.Role.Type;

                // Set SCP health/hume shield from stats
                if (ScpStats.TryGetValue(roleType, out float[] stats))
                {
                    player.Health = stats[0];
                    player.MaxHealth = stats[0];
                    player.HumeShield = stats[1];
                    player.MaxHumeShield = stats[1];
                }

                // SCP-079 gets level 4
                if (roleType == RoleTypeId.Scp079)
                {
                    try
                    {
                        if (player.Role is Scp079Role scp079)
                        {
                            scp079.Level = 4;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("[不知道该叫啥] 设置SCP-079等级失败: " + ex.Message);
                    }
                }

                // FIX #1: Only apply SCP-207 effect if Round is started
                // This prevents giving SCP-207 in the lobby
                if (Round.IsStarted && Scp207Intensity.TryGetValue(roleType, out byte intensity))
                {
                    try
                    {
                        player.EnableEffect(EffectType.Scp207, intensity, false);
                        player.ChangeEffectIntensity(EffectType.Scp207, intensity, 0f);
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("[不知道该叫啥] 施加SCP-207效果失败: " + ex.Message);
                    }
                }

                SetScpSpawnPosition(player, roleType);
            }
            catch (Exception ex)
            {
                Log.Error("[不知道该叫啥] HandleScpSpawn 失败: " + ex.Message);
            }
        }

        internal void HandleHumanSpawn(Player player)
        {
            try
            {
                var roleType = player.Role.Type;

                switch (roleType)
                {
                    case RoleTypeId.FacilityGuard:
                        EquipFacilityGuard(player);
                        break;
                    case RoleTypeId.NtfSergeant:
                        EquipNtfSergeant(player);
                        break;
                    case RoleTypeId.NtfPrivate:
                        EquipNtfPrivate(player);
                        break;
                    case RoleTypeId.NtfCaptain:
                        EquipNtfCaptain(player);
                        break;
                    case RoleTypeId.NtfSpecialist:
                        EquipNtfSpecialist(player);
                        break;
                    case RoleTypeId.ClassD:
                        EquipClassD(player);
                        break;
                    case RoleTypeId.Scientist:
                        EquipScientist(player);
                        break;
                    // Tutorial and other roles: no special equipment
                }
            }
            catch (Exception ex)
            {
                Log.Error("[不知道该叫啥] HandleHumanSpawn 失败: " + ex.Message);
            }
        }

        internal void ApplyNightVisionEffects(Player player)
        {
            try
            {
                player.EnableEffect(EffectType.NightVision, 20f, false);
                player.ChangeEffectIntensity(EffectType.NightVision, 20, 0f);

                player.EnableEffect(EffectType.FogControl, 1f, false);
                player.ChangeEffectIntensity(EffectType.FogControl, 1, 0f);
            }
            catch (Exception ex)
            {
                Log.Warn("[不知道该叫啥] 施加夜视/雾视效果失败: " + ex.Message);
            }
        }

        internal void SpawnItemsIn914()
        {
            try
            {
                var room = Room.Get(RoomType.Lcz914);
                if (room == null)
                {
                    Log.Warn("[不知道该叫啥] 914房间未找到!");
                    return;
                }

                var pos = room.Position;
                pos.y += 0.5f;

                // Spawn 5 light armor (ItemType 36 = ArmorLight) and 5 E11 (ItemType 20 = GunE11SR)
                for (int i = 0; i < 5; i++)
                {
                    Item.Create(ItemType.ArmorLight, null).CreatePickup(pos, null, true);
                    Item.Create(ItemType.GunE11SR, null).CreatePickup(pos, null, true);
                }

                Log.Info("[不知道该叫啥] 已在914房间中心刷新5个轻甲+5把E11");
            }
            catch (Exception ex)
            {
                Log.Error("[不知道该叫啥] 914房间刷新失败: " + ex.Message);
            }
        }

        internal void SetScpSpawnPosition(Player player, RoleTypeId role)
        {
            try
            {
                // SCP-173 and SCP-3114 get teleported to LCZ-173 room
                if (role == RoleTypeId.Scp173 || role == RoleTypeId.Scp3114)
                {
                    var lcz173 = Room.Get(RoomType.Lcz173);
                    if (lcz173 != null)
                    {
                        var door = lcz173.Doors.FirstOrDefault();
                        if (door != null)
                        {
                            var doorPos = door.Position;
                            doorPos.y += 0.5f;
                            player.Position = doorPos;
                        }
                        else
                        {
                            Log.Warn("[不知道该叫啥] LCZ-173 门未找到!");
                        }
                    }
                    else
                    {
                        Log.Warn("[不知道该叫啥] LCZ-173 房间未找到!");
                    }
                }
                // SCP-096 gets teleported to EZ Shelter
                else if (role == RoleTypeId.Scp096)
                {
                    var ezShelter = Room.Get((RoomType)29); // EzVent/Shelter
                    if (ezShelter != null)
                    {
                        var pos = ezShelter.Position;
                        pos.y += 0.5f;
                        player.Position = pos;
                    }
                    else
                    {
                        Log.Warn("[不知道该叫啥] EZ避难所(EzVent)房间未找到!");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("[不知道该叫啥] 设置SCP出生位置失败: " + ex.Message);
            }
        }

        // Equipment methods for human roles
        private void EquipFacilityGuard(Player player)
        {
            player.AddItem(ItemType.GunFSP9);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.Medkit);
        }

        private void EquipNtfSergeant(Player player)
        {
            player.AddItem(ItemType.GunCrossvec);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.Medkit);
        }

        private void EquipNtfPrivate(Player player)
        {
            player.AddItem(ItemType.GunCrossvec);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.Medkit);
        }

        private void EquipNtfCaptain(Player player)
        {
            player.AddItem(ItemType.GunLogicer);
            player.AddItem(ItemType.ArmorHeavy);
            player.AddItem(ItemType.Medkit);
        }

        private void EquipNtfSpecialist(Player player)
        {
            player.AddItem(ItemType.GunE11SR);
            player.AddItem(ItemType.ArmorCombat);
            player.AddItem(ItemType.Medkit);
        }

        private void EquipClassD(Player player)
        {
            // Only give keycard during the first 10 seconds of round start
            if (_giveDClassKeycard)
            {
                player.AddItem(ItemType.KeycardJanitor);
            }
        }

        private void EquipScientist(Player player)
        {
            player.AddItem(ItemType.KeycardScientist);
            player.AddItem(ItemType.Medkit);
        }

        // Cleanup: unregister warhead hook
        public void Unregister()
        {
            if (_warheadHookRegistered)
            {
                Exiled.Events.Handlers.Warhead.Detonated -= OnWarheadDetonated;
                _warheadHookRegistered = false;
            }
        }
    }
}
