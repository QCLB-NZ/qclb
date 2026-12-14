using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000036 RID: 54
	public class SoulPoint : EnchantBase
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000A730 File Offset: 0x00008930
		public SoulPoint(int level)
		{
			base.Type = EnchantEnum.魂击;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "魂击";
			base.Color = "#494FFF";
			base.Level = level;
			base.MaxLevel = 3;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 70f },
				{ 2, 20f },
				{ 3, 10f }
			};
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000A7B8 File Offset: 0x000089B8
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
		}
	}
}
