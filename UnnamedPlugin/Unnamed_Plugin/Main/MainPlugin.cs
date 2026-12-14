using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using HarmonyLib;
using Main.Exp.Assignment;
using Main.Function;
using Main.Items;
using Main.Object;
using Main.Object.Enchant;
using Main.UI;
using Main.UI.Data;
using Main.UI.Type;

namespace Main
{
	// Token: 0x02000008 RID: 8
	public class MainPlugin : Plugin<Config>
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000024DC File Offset: 0x000006DC
		public override string Author
		{
			get
			{
				return "Abyss";
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000024E3 File Offset: 0x000006E3
		public override string Name
		{
			get
			{
				return "Unnamed Plugin";
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000024EA File Offset: 0x000006EA
		public override Version Version
		{
			get
			{
				return new Version(1, 0, 0);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000024F4 File Offset: 0x000006F4
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000024FB File Offset: 0x000006FB
		private static Harmony Harmony { get; set; }

		// Token: 0x06000036 RID: 54 RVA: 0x00002504 File Offset: 0x00000704
		public override void OnEnabled()
		{
			base.OnEnabled();
			MainPlugin.PluginConfig = base.Config;
			MainPlugin.RegisterEvents();
			MainPlugin.Harmony = new Harmony("audio" + DateTime.Now.ToString(CultureInfo.InvariantCulture));
			MainPlugin.Harmony.PatchAll();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000255C File Offset: 0x0000075C
		public override void OnDisabled()
		{
			base.OnDisabled();
			MainPlugin.UnregisterEvents();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000256C File Offset: 0x0000076C
		private static void RegisterEvents()
		{
			InfAmmo.Register();
			Scp207DamageChange.Register();
			Scp500SaveEffect.Register();
			RemoveConflictScp207_Scp1853.Register();
			PinkCandy.Register();
			LobbyWaiting.Register();
			Application.Register();
			DelayedTaskManager.Register();
			CustomItemManager.Register();
			PlayerDataManager.Register();
			Ui.Register();
			LockDown.Register();
			Ending.Register();
			Event<InteractingElevatorEventArgs> interactingElevator = Player.InteractingElevator;
			CustomEventHandler<InteractingElevatorEventArgs> customEventHandler;
			if ((customEventHandler = MainPlugin.<>O.<0>__OnElevatorInteract) == null)
			{
				customEventHandler = (MainPlugin.<>O.<0>__OnElevatorInteract = new CustomEventHandler<InteractingElevatorEventArgs>(PlayerUI.OnElevatorInteract));
			}
			Player.InteractingElevator = interactingElevator + customEventHandler;
			ObjectManager.Register();
			EnchantingTable.Register();
			RespawnConfig.Register();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002608 File Offset: 0x00000808
		private static void UnregisterEvents()
		{
			InfAmmo.Unregister();
			Scp207DamageChange.Unregister();
			Scp500SaveEffect.Unregister();
			RemoveConflictScp207_Scp1853.Unregister();
			PinkCandy.Unregister();
			LobbyWaiting.Unregister();
			Application.Unregister();
			DelayedTaskManager.Unregister();
			CustomItemManager.Unregister();
			PlayerDataManager.Unregister();
			Ui.Unregister();
			LockDown.Unregister();
			Ending.Unregister();
			Event<InteractingElevatorEventArgs> interactingElevator = Player.InteractingElevator;
			CustomEventHandler<InteractingElevatorEventArgs> customEventHandler;
			if ((customEventHandler = MainPlugin.<>O.<0>__OnElevatorInteract) == null)
			{
				customEventHandler = (MainPlugin.<>O.<0>__OnElevatorInteract = new CustomEventHandler<InteractingElevatorEventArgs>(PlayerUI.OnElevatorInteract));
			}
			Player.InteractingElevator = interactingElevator - customEventHandler;
			ObjectManager.Unregister();
			EnchantingTable.Unregister();
			RespawnConfig.Unregister();
		}

		// Token: 0x04000016 RID: 22
		public static Config PluginConfig;

		// Token: 0x02000058 RID: 88
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000120 RID: 288
			public static CustomEventHandler<InteractingElevatorEventArgs> <0>__OnElevatorInteract;
		}
	}
}
