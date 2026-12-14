using System;
using System.Collections.Generic;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Universal.Curse
{
	// Token: 0x02000045 RID: 69
	public class HigherVanishing : EnchantBase
	{
		// Token: 0x060001CF RID: 463 RVA: 0x0000B7C4 File Offset: 0x000099C4
		public HigherVanishing(int level)
		{
			base.Type = EnchantEnum.高阶消失诅咒;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "高阶消失诅咒";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000B834 File Offset: 0x00009A34
		public override void EffectOnPlayerChangedItem(ChangedItemEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.OldItem == null || !ev.OldItem.TryGetCustomItem(out customItemBase) || !customItemBase.Enchants.ContainsKey(EnchantEnum.高阶消失诅咒);
			if (!flag)
			{
				ev.OldItem.DestroyCustomItem();
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000B880 File Offset: 0x00009A80
		public override void EffectOnItemRemoveFormPlayerInventory(ItemRemovedEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.Pickup == null || !ev.Pickup.TryGetCustomItem(out customItemBase) || !customItemBase.Enchants.ContainsKey(EnchantEnum.高阶消失诅咒);
			if (!flag)
			{
				ev.Pickup.DestroyCustomItem();
			}
		}
	}
}
