using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000038 RID: 56
	public class Virus : EnchantBase
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0000A938 File Offset: 0x00008B38
		public Virus(int level)
		{
			base.Type = EnchantEnum.病毒;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "病毒";
			base.Color = "#00853A";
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

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A9C1 File Offset: 0x00008BC1
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
		}
	}
}
