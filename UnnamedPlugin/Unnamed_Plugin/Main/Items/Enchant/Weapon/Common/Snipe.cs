using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;
using Main.UI;
using UnityEngine;

namespace Main.Items.Enchant.Weapon.Common
{
	// Token: 0x02000042 RID: 66
	public class Snipe : EnchantBase
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x0000B404 File Offset: 0x00009604
		public Snipe(int level)
		{
			base.Type = EnchantEnum.狙击;
			base.Quality = EnchantQualityEnum.普通;
			base.Name = "狙击";
			base.Color = "#03FF00";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000B474 File Offset: 0x00009674
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				float num = Vector3.Distance(attacker.Position, target.Position);
				if (!true)
				{
				}
				float num2;
				if (num > 5f)
				{
					if (num < 20f)
					{
						num2 = Mathf.Lerp(0.5f, 1.35f, (num - 5f) / 15f);
					}
					else
					{
						num2 = 1.35f;
					}
				}
				else
				{
					num2 = 0.5f;
				}
				if (!true)
				{
				}
				float num3 = num2;
				attacker.SendMsg(string.Format("[<color=#03FF00>狙击</color>] 伤害倍数：{0}", num3), 2.5, true, 5);
				ev.Amount *= num3;
			}
		}
	}
}
