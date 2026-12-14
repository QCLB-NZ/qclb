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
	// Token: 0x0200002B RID: 43
	public class AntiSmartCore : EnchantBase
	{
		// Token: 0x06000193 RID: 403 RVA: 0x00009964 File Offset: 0x00007B64
		public AntiSmartCore(int level)
		{
			base.Type = EnchantEnum.反智慧核心;
			base.Quality = EnchantQualityEnum.稀有;
			base.Name = "反·智慧核心";
			base.Color = "#03FF00";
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

		// Token: 0x06000194 RID: 404 RVA: 0x00009A08 File Offset: 0x00007C08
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

		// Token: 0x06000195 RID: 405 RVA: 0x00009ADC File Offset: 0x00007CDC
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
				Player playerBehindBatch = ViewChackUtil.GetPlayerBehindBatch(ev.Player, 100f, 120f, false, false);
				bool flag4 = playerBehindBatch != null;
				if (flag4)
				{
					playerBehindBatch.Hurt(firearm.EffectiveDamage, 0, "");
					player.ShowHitMarker(2f);
				}
			}
		}
	}
}
