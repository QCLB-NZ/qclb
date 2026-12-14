using System;
using System.Runtime.CompilerServices;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;

namespace Main.Function
{
	// Token: 0x02000050 RID: 80
	public class Scp207DamageChange
	{
		// Token: 0x0600021B RID: 539 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
		private static void OnPlayerHurtByScp207(HurtingEventArgs ev)
		{
			bool flag = ev.DamageHandler.Type != 13;
			if (!flag)
			{
				bool flag2 = Scp207DamageChange.Damage > 0f;
				if (flag2)
				{
					ev.Amount = Scp207DamageChange.Damage;
				}
				else
				{
					ev.IsAllowed = false;
				}
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D140 File Offset: 0x0000B340
		public static void Register()
		{
			Event<HurtingEventArgs> hurting = Player.Hurting;
			CustomEventHandler<HurtingEventArgs> customEventHandler;
			if ((customEventHandler = Scp207DamageChange.<>O.<0>__OnPlayerHurtByScp207) == null)
			{
				customEventHandler = (Scp207DamageChange.<>O.<0>__OnPlayerHurtByScp207 = new CustomEventHandler<HurtingEventArgs>(Scp207DamageChange.OnPlayerHurtByScp207));
			}
			Player.Hurting = hurting + customEventHandler;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D16E File Offset: 0x0000B36E
		public static void Unregister()
		{
			Event<HurtingEventArgs> hurting = Player.Hurting;
			CustomEventHandler<HurtingEventArgs> customEventHandler;
			if ((customEventHandler = Scp207DamageChange.<>O.<0>__OnPlayerHurtByScp207) == null)
			{
				customEventHandler = (Scp207DamageChange.<>O.<0>__OnPlayerHurtByScp207 = new CustomEventHandler<HurtingEventArgs>(Scp207DamageChange.OnPlayerHurtByScp207));
			}
			Player.Hurting = hurting - customEventHandler;
		}

		// Token: 0x04000109 RID: 265
		private static readonly float Damage = MainPlugin.PluginConfig.Scp207HurtDamage;

		// Token: 0x02000095 RID: 149
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000223 RID: 547
			public static CustomEventHandler<HurtingEventArgs> <0>__OnPlayerHurtByScp207;
		}
	}
}
