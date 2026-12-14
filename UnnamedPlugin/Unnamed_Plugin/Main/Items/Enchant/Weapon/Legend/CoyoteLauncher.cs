using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000031 RID: 49
	public class CoyoteLauncher : EnchantBase
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x0000A1EC File Offset: 0x000083EC
		public CoyoteLauncher(int level)
		{
			base.Type = EnchantEnum.郊狼发射器;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "郊狼发射器";
			base.Color = "#F5A900";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000A25C File Offset: 0x0000845C
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				ev.IsAllowed = false;
				target.EnableEffect(12, 1, 2f, false);
				target.DropHeldItem();
			}
		}
	}
}
