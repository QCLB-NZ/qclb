using System;
using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Curse
{
	// Token: 0x0200003C RID: 60
	public class Ligation : EnchantBase
	{
		// Token: 0x060001BA RID: 442 RVA: 0x0000ACA0 File Offset: 0x00008EA0
		public Ligation(int level)
		{
			base.Type = EnchantEnum.节扎术;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "节扎术";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000AD10 File Offset: 0x00008F10
		public override void EffectOnPlayerShooting(PlayerShootingWeaponEventArgs ev)
		{
			bool flag = ev == null;
			if (!flag)
			{
				ev.IsAllowed = false;
			}
		}
	}
}
