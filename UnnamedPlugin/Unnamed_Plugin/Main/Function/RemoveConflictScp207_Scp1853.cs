using System;
using System.Runtime.CompilerServices;
using CustomPlayerEffects;
using Exiled.API.Extensions;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;

namespace Main.Function
{
	// Token: 0x0200004E RID: 78
	public class RemoveConflictScp207_Scp1853
	{
		// Token: 0x06000213 RID: 531 RVA: 0x0000CF70 File Offset: 0x0000B170
		private static void OnPlayerReceivingEffect(ReceivingEffectEventArgs ev)
		{
			bool flag = !ev.Player.IsEffectActive<Scp207>() || !ev.Player.IsEffectActive<Scp1853>() || EffectTypeExtension.GetEffectType(ev.Effect) != 18;
			if (!flag)
			{
				ev.IsAllowed = false;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000CFBC File Offset: 0x0000B1BC
		public static void Register()
		{
			bool flag = !RemoveConflictScp207_Scp1853.IsEnabled;
			if (!flag)
			{
				Event<ReceivingEffectEventArgs> receivingEffect = Player.ReceivingEffect;
				CustomEventHandler<ReceivingEffectEventArgs> customEventHandler;
				if ((customEventHandler = RemoveConflictScp207_Scp1853.<>O.<0>__OnPlayerReceivingEffect) == null)
				{
					customEventHandler = (RemoveConflictScp207_Scp1853.<>O.<0>__OnPlayerReceivingEffect = new CustomEventHandler<ReceivingEffectEventArgs>(RemoveConflictScp207_Scp1853.OnPlayerReceivingEffect));
				}
				Player.ReceivingEffect = receivingEffect + customEventHandler;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000D003 File Offset: 0x0000B203
		public static void Unregister()
		{
			Event<ReceivingEffectEventArgs> receivingEffect = Player.ReceivingEffect;
			CustomEventHandler<ReceivingEffectEventArgs> customEventHandler;
			if ((customEventHandler = RemoveConflictScp207_Scp1853.<>O.<0>__OnPlayerReceivingEffect) == null)
			{
				customEventHandler = (RemoveConflictScp207_Scp1853.<>O.<0>__OnPlayerReceivingEffect = new CustomEventHandler<ReceivingEffectEventArgs>(RemoveConflictScp207_Scp1853.OnPlayerReceivingEffect));
			}
			Player.ReceivingEffect = receivingEffect - customEventHandler;
		}

		// Token: 0x04000107 RID: 263
		private static readonly bool IsEnabled = MainPlugin.PluginConfig.IsEnableNoConflict;

		// Token: 0x02000093 RID: 147
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000221 RID: 545
			public static CustomEventHandler<ReceivingEffectEventArgs> <0>__OnPlayerReceivingEffect;
		}
	}
}
