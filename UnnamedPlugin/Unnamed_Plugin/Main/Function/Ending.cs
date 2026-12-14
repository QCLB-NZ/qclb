using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using Main.UI;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace Main.Function
{
	// Token: 0x02000049 RID: 73
	public static class Ending
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		public static void Register()
		{
			bool registered = Ending._registered;
			if (!registered)
			{
				Ending._registered = true;
				Event detonated = Warhead.Detonated;
				CustomEventHandler customEventHandler;
				if ((customEventHandler = Ending.<>O.<0>__OnWarheadDetonated) == null)
				{
					customEventHandler = (Ending.<>O.<0>__OnWarheadDetonated = new CustomEventHandler(Ending.OnWarheadDetonated));
				}
				Warhead.Detonated = detonated + customEventHandler;
				Event<DiedEventArgs> died = Player.Died;
				CustomEventHandler<DiedEventArgs> customEventHandler2;
				if ((customEventHandler2 = Ending.<>O.<1>__OnPlayerDied) == null)
				{
					customEventHandler2 = (Ending.<>O.<1>__OnPlayerDied = new CustomEventHandler<DiedEventArgs>(Ending.OnPlayerDied));
				}
				Player.Died = died + customEventHandler2;
				Event<RoundEndedEventArgs> roundEnded = Server.RoundEnded;
				CustomEventHandler<RoundEndedEventArgs> customEventHandler3;
				if ((customEventHandler3 = Ending.<>O.<2>__OnRoundEnded) == null)
				{
					customEventHandler3 = (Ending.<>O.<2>__OnRoundEnded = new CustomEventHandler<RoundEndedEventArgs>(Ending.OnRoundEnded));
				}
				Server.RoundEnded = roundEnded + customEventHandler3;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000C09C File Offset: 0x0000A29C
		public static void Unregister()
		{
			bool flag = !Ending._registered;
			if (!flag)
			{
				Ending._registered = false;
				Event detonated = Warhead.Detonated;
				CustomEventHandler customEventHandler;
				if ((customEventHandler = Ending.<>O.<0>__OnWarheadDetonated) == null)
				{
					customEventHandler = (Ending.<>O.<0>__OnWarheadDetonated = new CustomEventHandler(Ending.OnWarheadDetonated));
				}
				Warhead.Detonated = detonated - customEventHandler;
				Event<DiedEventArgs> died = Player.Died;
				CustomEventHandler<DiedEventArgs> customEventHandler2;
				if ((customEventHandler2 = Ending.<>O.<1>__OnPlayerDied) == null)
				{
					customEventHandler2 = (Ending.<>O.<1>__OnPlayerDied = new CustomEventHandler<DiedEventArgs>(Ending.OnPlayerDied));
				}
				Player.Died = died - customEventHandler2;
				Event<RoundEndedEventArgs> roundEnded = Server.RoundEnded;
				CustomEventHandler<RoundEndedEventArgs> customEventHandler3;
				if ((customEventHandler3 = Ending.<>O.<2>__OnRoundEnded) == null)
				{
					customEventHandler3 = (Ending.<>O.<2>__OnRoundEnded = new CustomEventHandler<RoundEndedEventArgs>(Ending.OnRoundEnded));
				}
				Server.RoundEnded = roundEnded - customEventHandler3;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000C144 File Offset: 0x0000A344
		private static void OnWarheadDetonated()
		{
			bool active = Ending._active;
			if (!active)
			{
				Ending._active = true;
				Timing.RunCoroutine(Ending.StartEnding());
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000C16E File Offset: 0x0000A36E
		private static IEnumerator<float> StartEnding()
		{
			yield return Timing.WaitForSeconds(3f);
			Ending.Scores[1] = 0;
			Ending.Scores[2] = 0;
			Ending.Scores[0] = 0;
			Ending.Participants.Clear();
			Round.IsLocked = true;
			float reviveEnd = Time.time + 10f;
			while (Time.time < reviveEnd)
			{
				List<Player> dead = Player.List.Where<Player>((Player p) => !p.IsAlive).ToList<Player>();
				Ending.Shuffle<Player>(dead);
				int half = dead.Count / 2;
				int num;
				for (int i = 0; i < dead.Count; i = num + 1)
				{
					Player p2 = dead[i];
					bool flag = i < half;
					if (flag)
					{
						RoleTypeId mtfRole = Ending.MtfRoles[Random.Range(0, Ending.MtfRoles.Length)];
						p2.Role.Set(mtfRole, 7, -1);
					}
					else
					{
						RoleTypeId chaosRole = Ending.ChaosRoles[Random.Range(0, Ending.ChaosRoles.Length)];
						p2.Role.Set(chaosRole, 7, -1);
					}
					p2.Health = p2.MaxHealth;
					Ending.Participants.Add(p2);
					p2 = null;
					num = i;
				}
				yield return Timing.WaitForSeconds(1f);
				dead = null;
			}
			Round.IsLocked = false;
			Map.Broadcast(new Broadcast("<size=35><color=#ff0000>☢ 核弹已引爆 ☢</color>\n地表大乱斗开始  击杀敌方单位获得分数</size>", 10, true, 0), true);
			Timing.RunCoroutine(Ending.ScoreBroadcastLoop());
			Ending._countdownHandle = Timing.RunCoroutine(Ending.Countdown(180f));
			yield break;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000C176 File Offset: 0x0000A376
		private static IEnumerator<float> ScoreBroadcastLoop()
		{
			while (Ending._active && Round.InProgress)
			{
				int mtf = Ending.Scores[1];
				int chaos = Ending.Scores[2];
				int scp = Ending.Scores[0];
				string msg = string.Format("<size=28><color=#0096ff>MTF: {0}</color>  |  <color=#00a651>混沌: {1}</color>  |  <color=#ff0000>SCP: {2}</color></size>", mtf, chaos, scp);
				foreach (Player p in Ending.ParticipantAlive())
				{
					p.SendMsg(msg, 3.0, true, 5);
					p = null;
				}
				IEnumerator<Player> enumerator = null;
				yield return Timing.WaitForSeconds(3f);
				msg = null;
			}
			yield break;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000C17E File Offset: 0x0000A37E
		private static IEnumerator<float> Countdown(float seconds)
		{
			yield return Timing.WaitForSeconds(seconds);
			bool flag = !Ending._active || !Round.InProgress;
			if (flag)
			{
				Ending._active = false;
				yield break;
			}
			Ending._active = false;
			KeyValuePair<Side, int> winner = Ending.Scores.OrderByDescending<KeyValuePair<Side, int>, int>((KeyValuePair<Side, int> kv) => kv.Value).First<KeyValuePair<Side, int>>();
			Side key = winner.Key;
			if (!true)
			{
			}
			string text;
			switch (key)
			{
			case 0:
				text = "SCP";
				break;
			case 1:
				text = "MTF";
				break;
			case 2:
				text = "混沌分裂者";
				break;
			default:
				text = "未知";
				break;
			}
			if (!true)
			{
			}
			string winnerName = text;
			Map.Broadcast(new Broadcast(string.Format("<size=40>乱斗结束\n胜者: {0}  [{1}分]</size>", winnerName, winner.Value), 10, true, 0), true);
			yield break;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000C190 File Offset: 0x0000A390
		private static void OnPlayerDied(DiedEventArgs ev)
		{
			bool flag = !Ending._active || !Round.InProgress;
			if (!flag)
			{
				bool flag2 = ev.Attacker == null || ev.Attacker == ev.Player;
				if (!flag2)
				{
					bool flag3 = !Ending.Participants.Contains(ev.Attacker) || !Ending.Participants.Contains(ev.Player);
					if (!flag3)
					{
						Side side = ev.Attacker.Role.Side;
						bool flag4 = Ending.Scores.ContainsKey(side);
						if (flag4)
						{
							Dictionary<Side, int> scores = Ending.Scores;
							Side side2 = side;
							scores[side2]++;
						}
						Ending.CheckTeamWipe();
					}
				}
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000C258 File Offset: 0x0000A458
		private static void CheckTeamWipe()
		{
			bool flag = !Ending._active;
			if (!flag)
			{
				bool flag2 = Ending.Participants.Any<Player>((Player p) => p.IsAlive && p.Role.Side == 1);
				bool flag3 = Ending.Participants.Any<Player>((Player p) => p.IsAlive && p.Role.Side == 2);
				bool flag4 = Ending.Participants.Any<Player>((Player p) => p.IsAlive && p.Role.Side == 0);
				bool flag5 = flag2 && !flag3;
				string text;
				if (flag5)
				{
					text = "MTF";
				}
				else
				{
					bool flag6 = flag3 && !flag2;
					if (flag6)
					{
						text = "混沌分裂者";
					}
					else
					{
						bool flag7 = flag4 && !flag2 && !flag3;
						if (!flag7)
						{
							return;
						}
						text = "SCP";
					}
				}
				Ending._active = false;
				bool isRunning = Ending._countdownHandle.IsRunning;
				if (isRunning)
				{
					Timing.KillCoroutines(new CoroutineHandle[] { Ending._countdownHandle });
				}
				Map.Broadcast(new Broadcast("<size=40>乱斗结束\n胜者: " + text + "  [敌方全灭]</size>", 10, true, 0), true);
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000C398 File Offset: 0x0000A598
		private static void OnRoundEnded(RoundEndedEventArgs ev)
		{
			Ending._active = false;
			Ending.Scores[1] = 0;
			Ending.Scores[2] = 0;
			Ending.Scores[0] = 0;
			Ending.Participants.Clear();
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000C3D3 File Offset: 0x0000A5D3
		private static IEnumerable<Player> ParticipantAlive()
		{
			return Ending.Participants.Where<Player>((Player p) => p.IsAlive);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000C400 File Offset: 0x0000A600
		private static void Shuffle<T>(IList<T> list)
		{
			for (int i = list.Count - 1; i > 0; i--)
			{
				int num = Random.Range(0, i + 1);
				int num2 = i;
				int num3 = num;
				T t = list[num];
				T t2 = list[i];
				list[num2] = t;
				list[num3] = t2;
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000C464 File Offset: 0x0000A664
		// Note: this type is marked as 'beforefieldinit'.
		static Ending()
		{
			Dictionary<Side, int> dictionary = new Dictionary<Side, int>();
			dictionary[1] = 0;
			dictionary[2] = 0;
			dictionary[0] = 0;
			Ending.Scores = dictionary;
			Ending.Participants = new HashSet<Player>();
			RoleTypeId[] array = new RoleTypeId[4];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.0ED822AF690DA36350CE6A0B991E8944B0B388DEA03FFE9224B88938E6C7A15A).FieldHandle);
			Ending.MtfRoles = array;
			RoleTypeId[] array2 = new RoleTypeId[4];
			RuntimeHelpers.InitializeArray(array2, fieldof(<PrivateImplementationDetails>.C09A8BCA8603F561EADA7F024040862BD77769D5ACF3867166EA727A0AA4B11E).FieldHandle);
			Ending.ChaosRoles = array2;
			Ending.SurfaceSpawns = new Vector3[]
			{
				new Vector3(0f, 296f, -32f),
				new Vector3(15f, 296f, -32f),
				new Vector3(-15f, 296f, -32f),
				new Vector3(30f, 296f, -32f),
				new Vector3(-30f, 296f, -32f),
				new Vector3(0f, 296f, -50f),
				new Vector3(25f, 296f, -50f),
				new Vector3(-25f, 296f, -50f)
			};
		}

		// Token: 0x040000ED RID: 237
		private static bool _active;

		// Token: 0x040000EE RID: 238
		private static bool _registered;

		// Token: 0x040000EF RID: 239
		private static CoroutineHandle _countdownHandle;

		// Token: 0x040000F0 RID: 240
		private static readonly Dictionary<Side, int> Scores;

		// Token: 0x040000F1 RID: 241
		private static readonly HashSet<Player> Participants;

		// Token: 0x040000F2 RID: 242
		private static readonly RoleTypeId[] MtfRoles;

		// Token: 0x040000F3 RID: 243
		private static readonly RoleTypeId[] ChaosRoles;

		// Token: 0x040000F4 RID: 244
		private static readonly Vector3[] SurfaceSpawns;

		// Token: 0x02000086 RID: 134
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001D5 RID: 469
			public static CustomEventHandler <0>__OnWarheadDetonated;

			// Token: 0x040001D6 RID: 470
			public static CustomEventHandler<DiedEventArgs> <1>__OnPlayerDied;

			// Token: 0x040001D7 RID: 471
			public static CustomEventHandler<RoundEndedEventArgs> <2>__OnRoundEnded;
		}
	}
}
