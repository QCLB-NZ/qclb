using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using LabApi.Events.Arguments.PlayerEvents;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000034 RID: 52
	public class MagicBullet : EnchantBase
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x0000A4DC File Offset: 0x000086DC
		public MagicBullet(int level)
		{
			base.Type = EnchantEnum.魔法子弹;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "魔法子弹";
			base.Color = "#F5A900";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000A54C File Offset: 0x0000874C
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
				Player playerInViewBatch = ViewChackUtil.GetPlayerInViewBatch(ev.Player, 100f, 60f, true, false);
				bool flag4 = playerInViewBatch != null;
				if (flag4)
				{
					playerInViewBatch.Hurt(firearm.EffectiveDamage, 0, "");
					player.ShowHitMarker(2f);
				}
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000A637 File Offset: 0x00008837
		public void test()
		{
		}
	}
}
