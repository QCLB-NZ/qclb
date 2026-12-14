using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000035 RID: 53
	public class Mucus : EnchantBase
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0000A63C File Offset: 0x0000883C
		public Mucus(int level)
		{
			base.Type = EnchantEnum.粘液;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "粘液";
			base.Color = "#F5A900";
			base.Level = level;
			base.MaxLevel = 5;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 25f },
				{ 2, 25f },
				{ 3, 25f },
				{ 4, 25f },
				{ 5, 25f }
			};
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000A6E0 File Offset: 0x000088E0
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				float num = 1.5f * (float)base.Level;
				target.EnableEffect(43, (byte)base.Level, num, false);
			}
		}
	}
}
