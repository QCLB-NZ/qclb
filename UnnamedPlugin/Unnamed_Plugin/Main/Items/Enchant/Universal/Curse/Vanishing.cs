using System;
using System.Collections.Generic;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Universal.Curse
{
	// Token: 0x02000046 RID: 70
	public class Vanishing : EnchantBase
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x0000B8CC File Offset: 0x00009ACC
		public Vanishing(int level)
		{
			base.Type = EnchantEnum.消失诅咒;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "消失诅咒";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000B93C File Offset: 0x00009B3C
		public override void EffectOnItemRemoveFormPlayerInventory(ItemRemovedEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.Pickup == null || !ev.Pickup.TryGetCustomItem(out customItemBase) || !customItemBase.Enchants.ContainsKey(EnchantEnum.消失诅咒);
			if (!flag)
			{
				ev.Pickup.DestroyCustomItem();
			}
		}
	}
}
