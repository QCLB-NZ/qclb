using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;
using Main.UI;
using UnityEngine;

namespace Main.Items.Enchant.Weapon.Common
{
	// Token: 0x0200003E RID: 62
	public class Bayonet : EnchantBase
	{
		// Token: 0x060001BE RID: 446 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		public Bayonet(int level)
		{
			base.Type = EnchantEnum.刺刀;
			base.Quality = EnchantQualityEnum.普通;
			base.Name = "刺刀";
			base.Color = "#03FF00";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000AE60 File Offset: 0x00009060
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
				if (num > 2.5f)
				{
					if (num < 10f)
					{
						num2 = Mathf.Lerp(1.35f, 0.5f, (num - 2.5f) / 7.5f);
					}
					else
					{
						num2 = 0.5f;
					}
				}
				else
				{
					num2 = 1.35f;
				}
				if (!true)
				{
				}
				float num3 = num2;
				attacker.SendMsg(string.Format("[<color=#03FF00>刺刀</color>] 伤害倍数：{0}", num3), 2.5, true, 5);
				ev.Amount *= num3;
			}
		}
	}
}
