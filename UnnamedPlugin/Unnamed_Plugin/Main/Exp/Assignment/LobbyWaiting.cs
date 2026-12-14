using System;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using GameCore;
using Main.Function;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using UnityEngine;

namespace Main.Exp.Assignment
{
	// Token: 0x02000056 RID: 86
	public class LobbyWaiting
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000ECD5 File Offset: 0x0000CED5
		private static bool IsLobby
		{
			get
			{
				return !Round.IsStarted && !RoundSummary.singleton.IsRoundEnded;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		private static void OnLobbyHurting(HurtingEventArgs ev)
		{
			bool isLobby = Round.IsLobby;
			if (isLobby)
			{
				ev.Amount = 0f;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000ED14 File Offset: 0x0000CF14
		private static void WaitingPlayers()
		{
			Log.Info("正在生成大厅等待区域");
			DelayedTaskManager.AddTask(1f, delegate
			{
				LobbyWaiting._obj = ObjectSpawner.SpawnSchematic("ClassLobby", new Vector3(32.148f, 290.689f, -43.337f), Quaternion.identity, Vector3.one);
			});
			try
			{
				GameObject.Find("StartRound").transform.localScale = Vector3.zero;
			}
			catch
			{
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000ED8C File Offset: 0x0000CF8C
		private static void OnPlayerJoinedServer(VerifiedEventArgs ev)
		{
			bool flag = LobbyWaiting.IsLobby && (global::GameCore.RoundStart.singleton.NetworkTimer > 1 || global::GameCore.RoundStart.singleton.NetworkTimer == -2);
			if (flag)
			{
				Action <>9__2;
				Action <>9__1;
				DelayedTaskManager.AddTask(0.5f, delegate
				{
					ev.Player.Role.Set(14, 7);
					float num = 0.5f;
					Action action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate
						{
							ev.Player.Teleport(new Vector3(58.002f, 273.931f, -83.46f));
							float num2 = 1f;
							Action action2;
							if ((action2 = <>9__2) == null)
							{
								action2 = (<>9__2 = delegate
								{
									bool flag2 = Vector3.Distance(ev.Player.Position, new Vector3(58.002f, 273.931f, -83.46f)) >= 10f;
									if (flag2)
									{
										ev.Player.Teleport(new Vector3(58.002f, 273.931f, -83.46f));
									}
								});
							}
							DelayedTaskManager.AddTask(num2, action2);
						});
					}
					DelayedTaskManager.AddTask(num, action);
				});
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000EDEC File Offset: 0x0000CFEC
		private static void OnSpawnRagDolls(SpawningRagdollEventArgs ev)
		{
			bool isLobby = LobbyWaiting.IsLobby;
			if (isLobby)
			{
				ev.IsAllowed = false;
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000EE0B File Offset: 0x0000D00B
		private static void RoundStart()
		{
			Round.IsLocked = true;
			DelayedTaskManager.AddTask(2f, delegate
			{
				AssignPlayer.Start();
				Log.Info("系统分配已启动");
				LobbyWaiting._obj.Destroy();
			});
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000EE40 File Offset: 0x0000D040
		public static void Register()
		{
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = LobbyWaiting.<>O.<0>__WaitingPlayers) == null)
			{
				customEventHandler = (LobbyWaiting.<>O.<0>__WaitingPlayers = new CustomEventHandler(LobbyWaiting.WaitingPlayers));
			}
			Server.WaitingForPlayers = waitingForPlayers + customEventHandler;
			Event<VerifiedEventArgs> verified = Player.Verified;
			CustomEventHandler<VerifiedEventArgs> customEventHandler2;
			if ((customEventHandler2 = LobbyWaiting.<>O.<1>__OnPlayerJoinedServer) == null)
			{
				customEventHandler2 = (LobbyWaiting.<>O.<1>__OnPlayerJoinedServer = new CustomEventHandler<VerifiedEventArgs>(LobbyWaiting.OnPlayerJoinedServer));
			}
			Player.Verified = verified + customEventHandler2;
			Event roundStarted = Server.RoundStarted;
			CustomEventHandler customEventHandler3;
			if ((customEventHandler3 = LobbyWaiting.<>O.<2>__RoundStart) == null)
			{
				customEventHandler3 = (LobbyWaiting.<>O.<2>__RoundStart = new CustomEventHandler(LobbyWaiting.RoundStart));
			}
			Server.RoundStarted = roundStarted + customEventHandler3;
			Event<SpawningRagdollEventArgs> spawningRagdoll = Player.SpawningRagdoll;
			CustomEventHandler<SpawningRagdollEventArgs> customEventHandler4;
			if ((customEventHandler4 = LobbyWaiting.<>O.<3>__OnSpawnRagDolls) == null)
			{
				customEventHandler4 = (LobbyWaiting.<>O.<3>__OnSpawnRagDolls = new CustomEventHandler<SpawningRagdollEventArgs>(LobbyWaiting.OnSpawnRagDolls));
			}
			Player.SpawningRagdoll = spawningRagdoll + customEventHandler4;
			Event<HurtingEventArgs> hurting = Player.Hurting;
			CustomEventHandler<HurtingEventArgs> customEventHandler5;
			if ((customEventHandler5 = LobbyWaiting.<>O.<4>__OnLobbyHurting) == null)
			{
				customEventHandler5 = (LobbyWaiting.<>O.<4>__OnLobbyHurting = new CustomEventHandler<HurtingEventArgs>(LobbyWaiting.OnLobbyHurting));
			}
			Player.Hurting = hurting + customEventHandler5;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000EF28 File Offset: 0x0000D128
		public static void Unregister()
		{
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = LobbyWaiting.<>O.<0>__WaitingPlayers) == null)
			{
				customEventHandler = (LobbyWaiting.<>O.<0>__WaitingPlayers = new CustomEventHandler(LobbyWaiting.WaitingPlayers));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler;
			Event<VerifiedEventArgs> verified = Player.Verified;
			CustomEventHandler<VerifiedEventArgs> customEventHandler2;
			if ((customEventHandler2 = LobbyWaiting.<>O.<1>__OnPlayerJoinedServer) == null)
			{
				customEventHandler2 = (LobbyWaiting.<>O.<1>__OnPlayerJoinedServer = new CustomEventHandler<VerifiedEventArgs>(LobbyWaiting.OnPlayerJoinedServer));
			}
			Player.Verified = verified - customEventHandler2;
			Event roundStarted = Server.RoundStarted;
			CustomEventHandler customEventHandler3;
			if ((customEventHandler3 = LobbyWaiting.<>O.<2>__RoundStart) == null)
			{
				customEventHandler3 = (LobbyWaiting.<>O.<2>__RoundStart = new CustomEventHandler(LobbyWaiting.RoundStart));
			}
			Server.RoundStarted = roundStarted - customEventHandler3;
			Event<SpawningRagdollEventArgs> spawningRagdoll = Player.SpawningRagdoll;
			CustomEventHandler<SpawningRagdollEventArgs> customEventHandler4;
			if ((customEventHandler4 = LobbyWaiting.<>O.<3>__OnSpawnRagDolls) == null)
			{
				customEventHandler4 = (LobbyWaiting.<>O.<3>__OnSpawnRagDolls = new CustomEventHandler<SpawningRagdollEventArgs>(LobbyWaiting.OnSpawnRagDolls));
			}
			Player.SpawningRagdoll = spawningRagdoll - customEventHandler4;
			Event<HurtingEventArgs> hurting = Player.Hurting;
			CustomEventHandler<HurtingEventArgs> customEventHandler5;
			if ((customEventHandler5 = LobbyWaiting.<>O.<4>__OnLobbyHurting) == null)
			{
				customEventHandler5 = (LobbyWaiting.<>O.<4>__OnLobbyHurting = new CustomEventHandler<HurtingEventArgs>(LobbyWaiting.OnLobbyHurting));
			}
			Player.Hurting = hurting - customEventHandler5;
		}

		// Token: 0x0400011B RID: 283
		private static SchematicObject _obj;

		// Token: 0x0400011C RID: 284
		private static readonly Config config = MainPlugin.PluginConfig;

		// Token: 0x020000A5 RID: 165
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000249 RID: 585
			public static CustomEventHandler <0>__WaitingPlayers;

			// Token: 0x0400024A RID: 586
			public static CustomEventHandler<VerifiedEventArgs> <1>__OnPlayerJoinedServer;

			// Token: 0x0400024B RID: 587
			public static CustomEventHandler <2>__RoundStart;

			// Token: 0x0400024C RID: 588
			public static CustomEventHandler<SpawningRagdollEventArgs> <3>__OnSpawnRagDolls;

			// Token: 0x0400024D RID: 589
			public static CustomEventHandler<HurtingEventArgs> <4>__OnLobbyHurting;
		}
	}
}
