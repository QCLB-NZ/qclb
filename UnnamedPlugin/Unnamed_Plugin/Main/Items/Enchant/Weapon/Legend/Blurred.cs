using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;
using UnityEngine;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x0200002F RID: 47
	public class Blurred : EnchantBase
	{
		// Token: 0x0600019D RID: 413 RVA: 0x00009FBC File Offset: 0x000081BC
		public Blurred(int level)
		{
			base.Type = EnchantEnum.眩晕;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "眩晕";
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

		// Token: 0x0600019E RID: 414 RVA: 0x0000A060 File Offset: 0x00008260
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				byte b = (byte)Mathf.Min((float)base.Level * 1.5f, 5f);
				target.EnableEffect(47, 1, (float)b, false);
			}
		}
	}
}
