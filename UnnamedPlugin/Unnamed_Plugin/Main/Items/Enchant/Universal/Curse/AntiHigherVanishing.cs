using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Universal.Curse
{
	// Token: 0x02000044 RID: 68
	public class AntiHigherVanishing : EnchantBase
	{
		// Token: 0x060001CC RID: 460 RVA: 0x0000B614 File Offset: 0x00009814
		public AntiHigherVanishing(int level)
		{
			base.Type = EnchantEnum.真消失诅咒;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "真·消失诅咒";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000B684 File Offset: 0x00009884
		public override void EffectOnPlayerChangedItem(ChangedItemEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.OldItem == null || !ev.OldItem.TryGetCustomItem(out customItemBase) || !customItemBase.Enchants.ContainsKey(EnchantEnum.真消失诅咒);
			if (!flag)
			{
				ev.Player.Kill("诅咒将你从世间“消失”了", "");
				foreach (Ragdoll ragdoll in Ragdoll.Get(ev.Player))
				{
					ragdoll.Destroy();
				}
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000B724 File Offset: 0x00009924
		public override void EffectOnItemRemoveFormPlayerInventory(ItemRemovedEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.Pickup == null || !ev.Pickup.TryGetCustomItem(out customItemBase) || !customItemBase.Enchants.ContainsKey(EnchantEnum.真消失诅咒);
			if (!flag)
			{
				ev.Player.Kill("诅咒将你从世间“消失”了", "");
				foreach (Ragdoll ragdoll in Ragdoll.Get(ev.Player))
				{
					ragdoll.Destroy();
				}
			}
		}
	}
}
