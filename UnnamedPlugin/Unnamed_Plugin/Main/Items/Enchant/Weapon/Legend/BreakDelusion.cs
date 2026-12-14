using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000030 RID: 48
	public class BreakDelusion : EnchantBase
	{
		// Token: 0x0600019F RID: 415 RVA: 0x0000A0B4 File Offset: 0x000082B4
		public BreakDelusion(int level)
		{
			base.Type = EnchantEnum.破妄;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "破妄";
			base.Color = "#5A90D9";
			base.Level = level;
			base.MaxLevel = 10;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 50f },
				{ 2, 10f },
				{ 3, 5f },
				{ 4, 5f },
				{ 5, 5f },
				{ 6, 5f },
				{ 7, 5f },
				{ 8, 5f },
				{ 9, 5f },
				{ 10, 5f }
			};
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000A19A File Offset: 0x0000839A
		public override void OnEnchantingItem(Item item, CustomItemBase customItem)
		{
			customItem.CanDealDamageInTimeStop = true;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000A1A8 File Offset: 0x000083A8
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = ev == null || attacker == null || target == null;
			if (!flag)
			{
				target.Hurt((float)(10 + 5 * base.Level), 0, "");
			}
		}
	}
}
