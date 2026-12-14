using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Curse
{
	// Token: 0x0200003B RID: 59
	public class IHuman : EnchantBase
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000ABCC File Offset: 0x00008DCC
		public IHuman(int level)
		{
			base.Type = EnchantEnum.I人;
			base.Quality = EnchantQualityEnum.诅咒;
			base.Name = "I人";
			base.Color = "#FF0000";
			base.Level = level;
			base.MaxLevel = 1;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float> { { 1, 100f } };
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000AC3C File Offset: 0x00008E3C
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null || !target.IsHuman || attacker.Role.Side == target.Role.Side;
			if (!flag)
			{
				target.Heal(ev.Amount, false);
				ev.IsAllowed = false;
			}
		}
	}
}
