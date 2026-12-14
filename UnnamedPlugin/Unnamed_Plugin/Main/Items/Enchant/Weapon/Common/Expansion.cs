using System;
using System.Collections.Generic;
using Exiled.API.Features.Items;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;
using Main.Items.Weapon.SP;

namespace Main.Items.Enchant.Weapon.Common
{
	// Token: 0x02000041 RID: 65
	public class Expansion : EnchantBase
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x0000B2A0 File Offset: 0x000094A0
		public Expansion(int level)
		{
			base.Type = EnchantEnum.扩容;
			base.Quality = EnchantQualityEnum.普通;
			base.Name = "扩容";
			base.Color = "#03FF00";
			base.Level = level;
			base.MaxLevel = 3;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 50f },
				{ 2, 30f },
				{ 3, 20f }
			};
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000B32C File Offset: 0x0000952C
		public override void OnEnchantingItem(Item item, CustomItemBase customItem)
		{
			Firearm firearm = item as Firearm;
			bool flag = firearm == null || customItem is CustomFirearmBase;
			if (!flag)
			{
				EnchantedFirearm enchantedFirearm = new EnchantedFirearm
				{
					Damage = firearm.Damage,
					Name = customItem.Name,
					Color = customItem.Color,
					BasicGameItemType = customItem.BasicGameItemType,
					CustomItemType = CustomItemEnum.None,
					Scale = customItem.Scale,
					Serial = customItem.Serial,
					MaxMagazineAmmo = (int)((float)firearm.MaxMagazineAmmo * (1f + (float)base.Level * 0.1f))
				};
				enchantedFirearm.InitializeFirearmItem(firearm);
				customItem.Enchants.CopyEnchantsTo(enchantedFirearm.Enchants);
				CustomItemBase customItemBase;
				item.UnregisterCustomItems(out customItemBase);
				item.RegisterCustomItems(enchantedFirearm);
			}
		}

		// Token: 0x040000EA RID: 234
		private float _causedDamage;
	}
}
