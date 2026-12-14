using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Common
{
	// Token: 0x02000040 RID: 64
	public class DrinkBlood : EnchantBase
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0000B1B4 File Offset: 0x000093B4
		public DrinkBlood(int level)
		{
			base.Type = EnchantEnum.饮血;
			base.Quality = EnchantQualityEnum.普通;
			base.Name = "饮血";
			base.Color = "#03FF00";
			base.Level = level;
			base.MaxLevel = 2;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 50f },
				{ 2, 50f }
			};
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000B230 File Offset: 0x00009430
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				this._causedDamage += ev.Amount;
				bool flag2 = this._causedDamage < 100f;
				if (!flag2)
				{
					attacker.Heal((float)(base.Level * 10), false);
					this._causedDamage = 0f;
				}
			}
		}

		// Token: 0x040000E9 RID: 233
		private float _causedDamage;
	}
}
