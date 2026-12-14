using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000037 RID: 55
	public class Truncate : EnchantBase
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0000A7BC File Offset: 0x000089BC
		public Truncate(int level)
		{
			base.Type = EnchantEnum.截断;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "截断";
			base.Color = "#494FFF";
			base.Level = level;
			base.MaxLevel = 5;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 55f },
				{ 2, 20f },
				{ 3, 10f },
				{ 4, 10f },
				{ 5, 5f }
			};
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A860 File Offset: 0x00008A60
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = ev == null || attacker == null || target == null;
			if (!flag)
			{
				bool flag2 = !target.IsScp;
				if (!flag2)
				{
					ev.Amount *= 2f * (float)base.Level;
					target.HumeShield += 0.1f;
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000A8C8 File Offset: 0x00008AC8
		public override void EffectOnPickingUpItem(PickingUpItemEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = !ev.Pickup.TryGetCustomItem(out customItemBase) || !customItemBase.Enchants.ContainsKey(EnchantEnum.截断);
			if (!flag)
			{
				bool flag2 = ev.Player.Role == 23 || ev.Player.Role.Side != 1;
				if (flag2)
				{
					ev.IsAllowed = false;
				}
			}
		}
	}
}
