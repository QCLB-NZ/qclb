using System;
using System.Collections.Generic;
using Exiled.API.Features.Items;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;
using Main.Items.Weapon.SP;

namespace Main.Items.Enchant.Weapon.Curse
{
	// Token: 0x02000039 RID: 57
	public class Feeble : EnchantBase
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x0000A9C4 File Offset: 0x00008BC4
		public Feeble(int level)
		{
			base.Type = EnchantEnum.羸弱;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "羸弱";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 3;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 20f },
				{ 2, 30f },
				{ 3, 50f }
			};
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000AA50 File Offset: 0x00008C50
		public override void OnEnchantingItem(Item item, CustomItemBase customItem)
		{
			bool flag = customItem is CustomFirearmBase;
			if (!flag)
			{
				Firearm firearm = item as Firearm;
				if (firearm == null)
				{
					Jailbird jailbird = item as Jailbird;
					if (jailbird != null)
					{
						jailbird.ChargeDamage /= (float)base.Level;
						jailbird.MeleeDamage /= (float)base.Level;
					}
				}
				else
				{
					EnchantedFirearm enchantedFirearm = new EnchantedFirearm
					{
						Damage = firearm.Damage / (float)base.Level,
						Name = customItem.Name,
						Color = customItem.Color,
						BasicGameItemType = customItem.BasicGameItemType,
						CustomItemType = CustomItemEnum.None,
						Scale = customItem.Scale,
						Serial = customItem.Serial
					};
					enchantedFirearm.InitializeFirearmItem(firearm);
					customItem.Enchants.CopyEnchantsTo(enchantedFirearm.Enchants);
					CustomItemBase customItemBase;
					item.UnregisterCustomItems(out customItemBase);
					item.RegisterCustomItems(enchantedFirearm);
				}
			}
		}
	}
}
