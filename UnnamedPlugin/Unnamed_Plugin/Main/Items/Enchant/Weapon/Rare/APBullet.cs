using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Rare
{
	// Token: 0x0200002C RID: 44
	public class APBullet : EnchantBase
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00009BC8 File Offset: 0x00007DC8
		public APBullet(int level)
		{
			base.Type = EnchantEnum.穿甲弹;
			base.Quality = EnchantQualityEnum.稀有;
			base.Name = "穿甲弹";
			base.Color = "#00E3ED";
			base.Level = level;
			base.MaxLevel = 4;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 60f },
				{ 2, 20f },
				{ 3, 10f },
				{ 4, 10f }
			};
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009C60 File Offset: 0x00007E60
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (flag)
			{
			}
		}
	}
}
