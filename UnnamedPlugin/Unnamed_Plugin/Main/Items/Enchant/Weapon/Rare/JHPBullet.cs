using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Rare
{
	// Token: 0x0200002D RID: 45
	public class JHPBullet : EnchantBase
	{
		// Token: 0x06000198 RID: 408 RVA: 0x00009C90 File Offset: 0x00007E90
		public JHPBullet(int level)
		{
			base.Type = EnchantEnum.空尖弹;
			base.Quality = EnchantQualityEnum.稀有;
			base.Name = "空尖弹";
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

		// Token: 0x06000199 RID: 409 RVA: 0x00009D28 File Offset: 0x00007F28
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (flag)
			{
			}
		}
	}
}
