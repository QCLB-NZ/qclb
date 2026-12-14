using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using LabApi.Events.Arguments.PlayerEvents;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;
using Main.Items.Weapon.SP;
using UnityEngine;

namespace Main.Items.Enchant.Weapon.Rare
{
	// Token: 0x0200002E RID: 46
	public class SmartCore : EnchantBase
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00009D58 File Offset: 0x00007F58
		public SmartCore(int level)
		{
			base.Type = EnchantEnum.智慧核心;
			base.Quality = EnchantQualityEnum.稀有;
			base.Name = "智慧核心";
			base.Color = "#00E3ED";
			base.Level = level;
			base.MaxLevel = 5;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 60f },
				{ 2, 10f },
				{ 3, 10f },
				{ 4, 10f },
				{ 5, 10f }
			};
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00009DFC File Offset: 0x00007FFC
		public override void OnEnchantingItem(Item item, CustomItemBase customItem)
		{
			Firearm firearm = item as Firearm;
			bool flag = firearm == null || customItem is CustomFirearmBase;
			if (!flag)
			{
				EnchantedFirearm enchantedFirearm = new EnchantedFirearm
				{
					Damage = Mathf.Max(firearm.Damage * (1f - 0.1f * (float)base.Level), 1f),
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

		// Token: 0x0600019C RID: 412 RVA: 0x00009ED0 File Offset: 0x000080D0
		public override void EffectOnPlayerShooting(PlayerShootingWeaponEventArgs ev)
		{
			Player player = Player.Get(ev.Player.UserId);
			Item item = Item.Get(ev.FirearmItem.Serial);
			Firearm firearm = item.As<Firearm>();
			bool flag = firearm.MagazineAmmo <= 0 && firearm.BarrelAmmo <= 0;
			if (!flag)
			{
				ev.IsAllowed = false;
				bool flag2 = firearm.MagazineAmmo > 0;
				if (flag2)
				{
					firearm.MagazineAmmo--;
				}
				else
				{
					bool flag3 = firearm.BarrelAmmo > 0;
					if (flag3)
					{
						firearm.BarrelAmmo--;
					}
				}
				Player playerInViewBatch = ViewChackUtil.GetPlayerInViewBatch(ev.Player, 100f, 60f, false, false);
				bool flag4 = playerInViewBatch != null;
				if (flag4)
				{
					playerInViewBatch.Hurt(firearm.EffectiveDamage, 0, "");
					player.ShowHitMarker(2f);
				}
			}
		}
	}
}
