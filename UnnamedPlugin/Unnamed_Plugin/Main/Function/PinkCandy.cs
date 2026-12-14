using System;
using System.Runtime.CompilerServices;
using Exiled.Events.EventArgs.Scp330;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using UnityEngine;

namespace Main.Function
{
	// Token: 0x0200004D RID: 77
	public class PinkCandy
	{
		// Token: 0x0600020E RID: 526 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		private static void OnPlayerInteractingScp330(InteractingScp330EventArgs ev)
		{
			int num = Random.Range(0, 100);
			bool flag = (float)num > PinkCandy.Chance;
			if (!flag)
			{
				ev.Candy = 7;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000CED0 File Offset: 0x0000B0D0
		public static void Register()
		{
			bool flag = !PinkCandy.IsEnabled;
			if (!flag)
			{
				Event<InteractingScp330EventArgs> interactingScp = Scp330.InteractingScp330;
				CustomEventHandler<InteractingScp330EventArgs> customEventHandler;
				if ((customEventHandler = PinkCandy.<>O.<0>__OnPlayerInteractingScp330) == null)
				{
					customEventHandler = (PinkCandy.<>O.<0>__OnPlayerInteractingScp330 = new CustomEventHandler<InteractingScp330EventArgs>(PinkCandy.OnPlayerInteractingScp330));
				}
				Scp330.InteractingScp330 = interactingScp + customEventHandler;
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000CF17 File Offset: 0x0000B117
		public static void Unregister()
		{
			Event<InteractingScp330EventArgs> interactingScp = Scp330.InteractingScp330;
			CustomEventHandler<InteractingScp330EventArgs> customEventHandler;
			if ((customEventHandler = PinkCandy.<>O.<0>__OnPlayerInteractingScp330) == null)
			{
				customEventHandler = (PinkCandy.<>O.<0>__OnPlayerInteractingScp330 = new CustomEventHandler<InteractingScp330EventArgs>(PinkCandy.OnPlayerInteractingScp330));
			}
			Scp330.InteractingScp330 = interactingScp - customEventHandler;
		}

		// Token: 0x04000105 RID: 261
		private static readonly bool IsEnabled = MainPlugin.PluginConfig.IsEnablePinkCandy;

		// Token: 0x04000106 RID: 262
		private static readonly float Chance = MainPlugin.PluginConfig.PickUpPinkCandyChance;

		// Token: 0x02000092 RID: 146
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000220 RID: 544
			public static CustomEventHandler<InteractingScp330EventArgs> <0>__OnPlayerInteractingScp330;
		}
	}
}
