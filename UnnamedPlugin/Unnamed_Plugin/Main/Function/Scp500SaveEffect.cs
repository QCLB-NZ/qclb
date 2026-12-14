using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomPlayerEffects;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;

namespace Main.Function
{
	// Token: 0x02000051 RID: 81
	public class Scp500SaveEffect
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0000D1B8 File Offset: 0x0000B3B8
		private static void OnPlayerUsingScp500(UsingItemEventArgs ev)
		{
			bool flag = ev.Item.Type != 17;
			if (!flag)
			{
				List<Effect> list = new List<Effect>();
				foreach (StatusEffectBase statusEffectBase in ev.Player.ActiveEffects)
				{
					bool flag2 = !EffectTypeExtension.IsPositive(EffectTypeExtension.GetEffectType(statusEffectBase));
					if (!flag2)
					{
						list.Add(new Effect(EffectTypeExtension.GetEffectType(statusEffectBase), statusEffectBase.Duration, statusEffectBase.Intensity, false, true));
					}
				}
				Scp500SaveEffect.SavedEffects.TryAdd(ev.Player, list);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000D274 File Offset: 0x0000B474
		private static void OnPlayerUsedItem(UsedItemEventArgs ev)
		{
			IEnumerable<Effect> enumerable;
			bool flag = ev.Item.Type != 17 || !Scp500SaveEffect.SavedEffects.TryGetValue(ev.Player, out enumerable);
			if (!flag)
			{
				foreach (Effect effect in enumerable)
				{
					ev.Player.SyncEffect(effect);
				}
				IEnumerable<Effect> enumerable2;
				Scp500SaveEffect.SavedEffects.TryRemove(ev.Player, out enumerable2);
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000D308 File Offset: 0x0000B508
		private static void Reset()
		{
			Scp500SaveEffect.SavedEffects.Clear();
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D318 File Offset: 0x0000B518
		public static void Register()
		{
			bool flag = !Scp500SaveEffect.IsEnabled;
			if (!flag)
			{
				Event<UsingItemEventArgs> usingItem = Player.UsingItem;
				CustomEventHandler<UsingItemEventArgs> customEventHandler;
				if ((customEventHandler = Scp500SaveEffect.<>O.<0>__OnPlayerUsingScp500) == null)
				{
					customEventHandler = (Scp500SaveEffect.<>O.<0>__OnPlayerUsingScp500 = new CustomEventHandler<UsingItemEventArgs>(Scp500SaveEffect.OnPlayerUsingScp500));
				}
				Player.UsingItem = usingItem + customEventHandler;
				Event<UsedItemEventArgs> usedItem = Player.UsedItem;
				CustomEventHandler<UsedItemEventArgs> customEventHandler2;
				if ((customEventHandler2 = Scp500SaveEffect.<>O.<1>__OnPlayerUsedItem) == null)
				{
					customEventHandler2 = (Scp500SaveEffect.<>O.<1>__OnPlayerUsedItem = new CustomEventHandler<UsedItemEventArgs>(Scp500SaveEffect.OnPlayerUsedItem));
				}
				Player.UsedItem = usedItem + customEventHandler2;
				Event waitingForPlayers = Server.WaitingForPlayers;
				CustomEventHandler customEventHandler3;
				if ((customEventHandler3 = Scp500SaveEffect.<>O.<2>__Reset) == null)
				{
					customEventHandler3 = (Scp500SaveEffect.<>O.<2>__Reset = new CustomEventHandler(Scp500SaveEffect.Reset));
				}
				Server.WaitingForPlayers = waitingForPlayers + customEventHandler3;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000D3B8 File Offset: 0x0000B5B8
		public static void Unregister()
		{
			Event<UsingItemEventArgs> usingItem = Player.UsingItem;
			CustomEventHandler<UsingItemEventArgs> customEventHandler;
			if ((customEventHandler = Scp500SaveEffect.<>O.<0>__OnPlayerUsingScp500) == null)
			{
				customEventHandler = (Scp500SaveEffect.<>O.<0>__OnPlayerUsingScp500 = new CustomEventHandler<UsingItemEventArgs>(Scp500SaveEffect.OnPlayerUsingScp500));
			}
			Player.UsingItem = usingItem - customEventHandler;
			Event<UsedItemEventArgs> usedItem = Player.UsedItem;
			CustomEventHandler<UsedItemEventArgs> customEventHandler2;
			if ((customEventHandler2 = Scp500SaveEffect.<>O.<1>__OnPlayerUsedItem) == null)
			{
				customEventHandler2 = (Scp500SaveEffect.<>O.<1>__OnPlayerUsedItem = new CustomEventHandler<UsedItemEventArgs>(Scp500SaveEffect.OnPlayerUsedItem));
			}
			Player.UsedItem = usedItem - customEventHandler2;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler3;
			if ((customEventHandler3 = Scp500SaveEffect.<>O.<2>__Reset) == null)
			{
				customEventHandler3 = (Scp500SaveEffect.<>O.<2>__Reset = new CustomEventHandler(Scp500SaveEffect.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler3;
		}

		// Token: 0x0400010A RID: 266
		private static readonly bool IsEnabled = MainPlugin.PluginConfig.IsEnableScp500Save;

		// Token: 0x0400010B RID: 267
		private static readonly ConcurrentDictionary<Player, IEnumerable<Effect>> SavedEffects = new ConcurrentDictionary<Player, IEnumerable<Effect>>();

		// Token: 0x02000096 RID: 150
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000224 RID: 548
			public static CustomEventHandler<UsingItemEventArgs> <0>__OnPlayerUsingScp500;

			// Token: 0x04000225 RID: 549
			public static CustomEventHandler<UsedItemEventArgs> <1>__OnPlayerUsedItem;

			// Token: 0x04000226 RID: 550
			public static CustomEventHandler <2>__Reset;
		}
	}
}
