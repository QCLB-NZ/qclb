using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using LabApi.Features.Wrappers;
using Main.Function;
using Main.Object.Enchant;
using ProjectMER.Features.Objects;
using UnityEngine;

namespace Main.Object
{
	// Token: 0x0200001C RID: 28
	public static class ObjectManager
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x00005F97 File Offset: 0x00004197
		private static void OnRoundStarted()
		{
			float num = 1f;
			Action action;
			if ((action = ObjectManager.<>O.<0>__InitializeRoundObjects) == null)
			{
				action = (ObjectManager.<>O.<0>__InitializeRoundObjects = new Action(ObjectManager.InitializeRoundObjects));
			}
			DelayedTaskManager.AddTask(num, action);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005FC0 File Offset: 0x000041C0
		private static void InitializeRoundObjects()
		{
			try
			{
				ObjectManager.EnchantingTables.Add(EnchantingTable.Create("地表附魔台1", new Vector3(58.321f, 290.688f, -35.055f), Quaternion.Euler(0f, 180f, 0f), null, 3f, null));
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("初始化回合对象时出错: {0}", ex));
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000603C File Offset: 0x0000423C
		public static void Cleanup()
		{
			ObjectManager.ClimObjects.Clear();
			ObjectManager.WorkStations.Clear();
			ObjectManager._cameraToyAdminTower = null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000605B File Offset: 0x0000425B
		private static void Reset()
		{
			ObjectManager.Cleanup();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006064 File Offset: 0x00004264
		public static void Register()
		{
			Event roundStarted = Server.RoundStarted;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = ObjectManager.<>O.<1>__OnRoundStarted) == null)
			{
				customEventHandler = (ObjectManager.<>O.<1>__OnRoundStarted = new CustomEventHandler(ObjectManager.OnRoundStarted));
			}
			Server.RoundStarted = roundStarted + customEventHandler;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler2;
			if ((customEventHandler2 = ObjectManager.<>O.<2>__Reset) == null)
			{
				customEventHandler2 = (ObjectManager.<>O.<2>__Reset = new CustomEventHandler(ObjectManager.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers + customEventHandler2;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000060C8 File Offset: 0x000042C8
		public static void Unregister()
		{
			Event roundStarted = Server.RoundStarted;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = ObjectManager.<>O.<1>__OnRoundStarted) == null)
			{
				customEventHandler = (ObjectManager.<>O.<1>__OnRoundStarted = new CustomEventHandler(ObjectManager.OnRoundStarted));
			}
			Server.RoundStarted = roundStarted - customEventHandler;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler2;
			if ((customEventHandler2 = ObjectManager.<>O.<2>__Reset) == null)
			{
				customEventHandler2 = (ObjectManager.<>O.<2>__Reset = new CustomEventHandler(ObjectManager.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler2;
		}

		// Token: 0x04000045 RID: 69
		private static readonly List<SchematicObject> ClimObjects = new List<SchematicObject>();

		// Token: 0x04000046 RID: 70
		private static CameraToy _cameraToyAdminTower;

		// Token: 0x04000047 RID: 71
		private static readonly List<GameObject> WorkStations = new List<GameObject>();

		// Token: 0x04000048 RID: 72
		private static readonly List<EnchantingTable> EnchantingTables = new List<EnchantingTable>();

		// Token: 0x0200007A RID: 122
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001AF RID: 431
			public static Action <0>__InitializeRoundObjects;

			// Token: 0x040001B0 RID: 432
			public static CustomEventHandler <1>__OnRoundStarted;

			// Token: 0x040001B1 RID: 433
			public static CustomEventHandler <2>__Reset;
		}
	}
}
