using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using LabApi.Events.Arguments.PlayerEvents;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Curse
{
	// Token: 0x0200003D RID: 61
	public class Regicide : EnchantBase
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000AD30 File Offset: 0x00008F30
		public Regicide(int level)
		{
			base.Type = EnchantEnum.弑主;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "弑主";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		public override void EffectOnPlayerShooting(PlayerShootingWeaponEventArgs ev)
		{
			Player player = Player.Get(ev.Player.UserId);
			Firearm firearm = Item.Get(ev.FirearmItem.Serial).As<Firearm>();
			ev.IsAllowed = false;
			player.Hurt(firearm.Damage, 0, "");
		}
	}
}
