using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Curse
{
	// Token: 0x0200003A RID: 58
	public class I9 : EnchantBase
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x0000AB58 File Offset: 0x00008D58
		public I9(int level)
		{
			base.Type = EnchantEnum.I9;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "I9";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000ABC7 File Offset: 0x00008DC7
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
		}
	}
}
