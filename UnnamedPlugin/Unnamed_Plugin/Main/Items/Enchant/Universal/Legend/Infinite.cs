using System;
using System.Collections.Generic;
using Exiled.API.Features.Items;
using LabApi.Events.Arguments.PlayerEvents;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Universal.Legend
{
	// Token: 0x02000043 RID: 67
	public class Infinite : EnchantBase
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x0000B534 File Offset: 0x00009734
		public Infinite(int level)
		{
			base.Type = EnchantEnum.无限;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "无限";
			base.Color = "#F5A900";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000B5A4 File Offset: 0x000097A4
		public override void OnEnchantingItem(Item item, CustomItemBase customItem)
		{
			Jailbird jailbird = item as Jailbird;
			bool flag = jailbird == null;
			if (!flag)
			{
				jailbird.TotalCharges = -114514;
				jailbird.TotalDamageDealt = -114514f;
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000B5E0 File Offset: 0x000097E0
		public override void EffectOnPlayerShooting(PlayerShootingWeaponEventArgs ev)
		{
			Item item = Item.Get(ev.FirearmItem.Serial);
			Firearm firearm = item.As<Firearm>();
			firearm.MagazineAmmo = firearm.MaxMagazineAmmo;
		}
	}
}
