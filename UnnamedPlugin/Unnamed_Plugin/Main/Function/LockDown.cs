using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using LabApi.Events;
using LabApi.Events.Handlers;
using MEC;
using UnityEngine;

namespace Main.Function
{
	// Token: 0x0200004B RID: 75
	public class LockDown
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000C8FC File Offset: 0x0000AAFC
		public static bool IsInProgress
		{
			get
			{
				return LockDown._inProgress;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000C903 File Offset: 0x0000AB03
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000C90A File Offset: 0x0000AB0A
		public static bool NeedTrigger { get; set; } = MainPlugin.PluginConfig.IsLockDown;

		// Token: 0x060001FC RID: 508 RVA: 0x0000C914 File Offset: 0x0000AB14
		public static void StartLockDown()
		{
			bool flag = !LockDown.NeedTrigger;
			if (!flag)
			{
				bool isRunning = LockDown._lockDownCoroutine.IsRunning;
				if (isRunning)
				{
					Timing.KillCoroutines(new CoroutineHandle[] { LockDown._lockDownCoroutine });
				}
				LockDown._lockDownCoroutine = Timing.RunCoroutine(LockDown.MapLockDownProcess());
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000C965 File Offset: 0x0000AB65
		private static IEnumerator<float> MapLockDownProcess()
		{
			LockDown._inProgress = true;
			float startTime = Time.time - LockDown._countDown;
			while (LockDown._inProgress)
			{
				LockDown._countDown = Time.time - startTime;
				float hczRemaining = LockDown._hczLockDownTime - LockDown._countDown;
				float ezRemaining = LockDown._ezLockDownTime - LockDown._countDown;
				float nukeRemaining = LockDown._nukeStartTime - LockDown._countDown;
				bool flag = hczRemaining > 0f && !LockDown._isHczLockDown;
				if (flag)
				{
					bool flag2 = hczRemaining <= 30f;
					if (flag2)
					{
						LockDown.BroadcastCountdownToZone(hczRemaining, 2, "重收容区域");
					}
					else
					{
						bool flag3 = hczRemaining <= 61f && !LockDown._hczAnnounced1Min;
						if (flag3)
						{
							LockDown._hczAnnounced1Min = true;
							LockDown.BroadcastCountdownToZone(hczRemaining, 0, "重收容区域");
						}
						else
						{
							bool flag4 = hczRemaining <= 301f && !LockDown._hczAnnounced5Min;
							if (flag4)
							{
								LockDown._hczAnnounced5Min = true;
								LockDown.BroadcastCountdownToZone(hczRemaining, 0, "重收容区域");
							}
						}
					}
				}
				bool flag5 = ezRemaining > 0f && !LockDown._isEzLockDown;
				if (flag5)
				{
					bool flag6 = ezRemaining <= 30f;
					if (flag6)
					{
						LockDown.BroadcastCountdownToZone(ezRemaining, 4, "入口区");
					}
					else
					{
						bool flag7 = ezRemaining <= 61f && !LockDown._ezAnnounced1Min;
						if (flag7)
						{
							LockDown._ezAnnounced1Min = true;
							LockDown.BroadcastCountdownToZone(ezRemaining, 0, "入口区");
						}
						else
						{
							bool flag8 = ezRemaining <= 301f && !LockDown._ezAnnounced5Min;
							if (flag8)
							{
								LockDown._ezAnnounced5Min = true;
								LockDown.BroadcastCountdownToZone(ezRemaining, 0, "入口区");
							}
						}
					}
				}
				bool flag9 = LockDown._countDown >= LockDown._hczLockDownTime;
				if (flag9)
				{
					bool flag10 = !LockDown._isHczLockDown;
					if (flag10)
					{
						Map.IsDecontaminationEnabled = false;
						foreach (Door door in Door.List.Where<Door>((Door x) => x.Zone == 1))
						{
							door.IsOpen = false;
							door.Lock(16);
							door = null;
						}
						IEnumerator<Door> enumerator = null;
						LockDown._checkCoroutine = Timing.RunCoroutine(LockDown.CheckPlayerIn());
						foreach (Door door2 in Door.List.Where<Door>((Door x) => x.Zone == 2))
						{
							door2.IsOpen = false;
							door2.Lock(16);
							door2 = null;
						}
						IEnumerator<Door> enumerator2 = null;
						foreach (Player player in Player.List.Where<Player>((Player x) => x.Zone == 2))
						{
							player.EnableEffect(10, 0f, false);
							player = null;
						}
						IEnumerator<Player> enumerator3 = null;
						LockDown._isHczLockDown = true;
					}
				}
				bool flag11 = LockDown._countDown >= LockDown._ezLockDownTime;
				if (flag11)
				{
					bool flag12 = !LockDown._isEzLockDown;
					if (flag12)
					{
						foreach (Door door3 in Door.List.Where<Door>((Door x) => x.Zone == 4))
						{
							door3.IsOpen = false;
							door3.Lock(16);
							door3 = null;
						}
						IEnumerator<Door> enumerator4 = null;
						foreach (Player player2 in Player.List.Where<Player>((Player x) => x.Zone == 4))
						{
							player2.EnableEffect(10, 0f, false);
							player2 = null;
						}
						IEnumerator<Player> enumerator5 = null;
						LockDown._isEzLockDown = true;
					}
				}
				bool flag13 = LockDown._countDown >= LockDown._nukeStartTime - 90f;
				if (flag13)
				{
					bool flag14 = nukeRemaining > 0f;
					if (flag14)
					{
						Map.Broadcast(new Broadcast("<size=30><color=red>/././—— O.M.E.G.A.核弹爆炸倒计时：" + string.Format("<color=#8300ff>{0}</color>", Math.Max(Math.Round((double)nukeRemaining), 0.0)) + " 秒——/././</color></size>", 2, true, 0), true);
					}
					bool flag15 = !LockDown._isNukeStarted;
					if (flag15)
					{
						Warhead.IsLocked = false;
						Warhead.Start(true, false, null);
						Warhead.DetonationTimer = 90f;
						LockDown._isNukeStarted = true;
					}
				}
				bool flag16 = LockDown._countDown >= LockDown._nukeStartTime;
				if (flag16)
				{
					foreach (Player player3 in Player.List)
					{
						player3.Kill(2, "");
						player3 = null;
					}
					IEnumerator<Player> enumerator6 = null;
					LockDown._inProgress = false;
				}
				yield return Timing.WaitForSeconds(1f);
			}
			LockDown._countDown = 0f;
			LockDown._inProgress = false;
			yield break;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000C96D File Offset: 0x0000AB6D
		private static IEnumerator<float> CheckPlayerIn()
		{
			while (LockDown._inProgress)
			{
				foreach (Player player in Player.List.Where<Player>((Player x) => x.Zone == 1))
				{
					player.Kill("被强酸性气体腐蚀待尽", "");
					player = null;
				}
				IEnumerator<Player> enumerator = null;
				yield return Timing.WaitForSeconds(1f);
			}
			yield break;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000C978 File Offset: 0x0000AB78
		private static void BroadcastCountdownToZone(float remaining, ZoneType zone, string zoneName)
		{
			List<Player> list = ((zone == null) ? Player.List.ToList<Player>() : Player.List.Where<Player>((Player x) => x.IsAlive && x.Zone == zone).ToList<Player>());
			bool flag = !list.Any<Player>();
			if (!flag)
			{
				int num = (int)(remaining / 60f);
				int num2 = (int)(remaining % 60f);
				string text = ((num > 0) ? string.Format("{0}分{1}秒", num, num2) : string.Format("{0}秒", num2));
				foreach (Player player in list)
				{
					player.Broadcast(10, string.Concat(new string[] { "<size=40><color=red>⚠ ", zoneName, "将在 <color=#ffaa00>", text, "</color> 后封锁！请立即撤离！⚠</color></size>" }), 0, true);
				}
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000CA90 File Offset: 0x0000AC90
		private static void OnZoneChanged(ZoneChangedEventArgs ev)
		{
			bool flag = ev.NewZone == 2 && LockDown._isHczLockDown;
			if (flag)
			{
				ev.Player.EnableEffect(10, 1, 0f, false);
			}
			bool flag2 = ev.NewZone == 4 && LockDown._isEzLockDown;
			if (flag2)
			{
				ev.Player.EnableEffect(10, 1, 0f, false);
			}
			bool flag3 = (ev.NewZone == 2 && LockDown._isHczLockDown) || (ev.NewZone == 4 && LockDown._isEzLockDown) || ev.NewZone == 1;
			bool flag4 = !flag3;
			if (flag4)
			{
				ev.Player.DisableEffect(10);
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000CB3C File Offset: 0x0000AD3C
		private static void Clear()
		{
			Timing.KillCoroutines(new CoroutineHandle[] { LockDown._lockDownCoroutine });
			Timing.KillCoroutines(new CoroutineHandle[] { LockDown._checkCoroutine });
			LockDown._lockDownCoroutine = default(CoroutineHandle);
			LockDown._checkCoroutine = default(CoroutineHandle);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000CB90 File Offset: 0x0000AD90
		private static void Reset()
		{
			LockDown.Clear();
			LockDown._countDown = 0f;
			LockDown._inProgress = false;
			LockDown.NeedTrigger = true;
			LockDown._isHczLockDown = false;
			LockDown._isEzLockDown = false;
			LockDown._hczAnnounced5Min = false;
			LockDown._hczAnnounced1Min = false;
			LockDown._ezAnnounced5Min = false;
			LockDown._ezAnnounced1Min = false;
			LockDown._isNukeStarted = false;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		public static void Register()
		{
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = LockDown.<>O.<0>__Reset) == null)
			{
				customEventHandler = (LockDown.<>O.<0>__Reset = new CustomEventHandler(LockDown.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers + customEventHandler;
			LabEventHandler labEventHandler;
			if ((labEventHandler = LockDown.<>O.<1>__StartLockDown) == null)
			{
				labEventHandler = (LockDown.<>O.<1>__StartLockDown = new LabEventHandler(LockDown.StartLockDown));
			}
			ServerEvents.LczDecontaminationStarted += labEventHandler;
			Event<ZoneChangedEventArgs> zoneChanged = Player.ZoneChanged;
			CustomEventHandler<ZoneChangedEventArgs> customEventHandler2;
			if ((customEventHandler2 = LockDown.<>O.<2>__OnZoneChanged) == null)
			{
				customEventHandler2 = (LockDown.<>O.<2>__OnZoneChanged = new CustomEventHandler<ZoneChangedEventArgs>(LockDown.OnZoneChanged));
			}
			Player.ZoneChanged = zoneChanged + customEventHandler2;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public static void Unregister()
		{
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = LockDown.<>O.<0>__Reset) == null)
			{
				customEventHandler = (LockDown.<>O.<0>__Reset = new CustomEventHandler(LockDown.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler;
			LabEventHandler labEventHandler;
			if ((labEventHandler = LockDown.<>O.<1>__StartLockDown) == null)
			{
				labEventHandler = (LockDown.<>O.<1>__StartLockDown = new LabEventHandler(LockDown.StartLockDown));
			}
			ServerEvents.LczDecontaminationStarted -= labEventHandler;
			Event<ZoneChangedEventArgs> zoneChanged = Player.ZoneChanged;
			CustomEventHandler<ZoneChangedEventArgs> customEventHandler2;
			if ((customEventHandler2 = LockDown.<>O.<2>__OnZoneChanged) == null)
			{
				customEventHandler2 = (LockDown.<>O.<2>__OnZoneChanged = new CustomEventHandler<ZoneChangedEventArgs>(LockDown.OnZoneChanged));
			}
			Player.ZoneChanged = zoneChanged - customEventHandler2;
		}

		// Token: 0x040000F6 RID: 246
		private static float _hczLockDownTime = MainPlugin.PluginConfig.HCZLockDownTime;

		// Token: 0x040000F7 RID: 247
		private static bool _isHczLockDown = false;

		// Token: 0x040000F8 RID: 248
		private static float _ezLockDownTime = MainPlugin.PluginConfig.EZLockDownTime;

		// Token: 0x040000F9 RID: 249
		private static bool _isEzLockDown = false;

		// Token: 0x040000FA RID: 250
		private static float _nukeStartTime = MainPlugin.PluginConfig.NukeStartTime;

		// Token: 0x040000FB RID: 251
		private static float _countDown = 0f;

		// Token: 0x040000FC RID: 252
		private static bool _inProgress = false;

		// Token: 0x040000FD RID: 253
		private static CoroutineHandle _lockDownCoroutine;

		// Token: 0x040000FE RID: 254
		private static CoroutineHandle _checkCoroutine;

		// Token: 0x040000FF RID: 255
		private static bool _hczAnnounced5Min = false;

		// Token: 0x04000100 RID: 256
		private static bool _hczAnnounced1Min = false;

		// Token: 0x04000101 RID: 257
		private static bool _ezAnnounced5Min = false;

		// Token: 0x04000102 RID: 258
		private static bool _ezAnnounced1Min = false;

		// Token: 0x04000103 RID: 259
		private static bool _isNukeStarted = false;

		// Token: 0x0200008C RID: 140
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001FA RID: 506
			public static CustomEventHandler <0>__Reset;

			// Token: 0x040001FB RID: 507
			public static LabEventHandler <1>__StartLockDown;

			// Token: 0x040001FC RID: 508
			public static CustomEventHandler<ZoneChangedEventArgs> <2>__OnZoneChanged;
		}
	}
}
