using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000033 RID: 51
	public class LifeAbsorption : EnchantBase
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x0000A404 File Offset: 0x00008604
		public LifeAbsorption(int level)
		{
			base.Type = EnchantEnum.吸血;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "吸血";
			base.Color = "#F5A900";
			base.Level = level;
			base.MaxLevel = 3;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 85f },
				{ 2, 10f },
				{ 3, 5f }
			};
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000A490 File Offset: 0x00008690
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				attacker.Heal((float)base.Level * 0.3f * ev.Amount, false);
			}
		}
	}
}
