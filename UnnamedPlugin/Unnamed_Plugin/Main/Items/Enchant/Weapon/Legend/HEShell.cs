using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.Enchant;
using UnityEngine;

namespace Main.Items.Enchant.Weapon.Legend
{
	// Token: 0x02000032 RID: 50
	public class HEShell : EnchantBase
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0000A2A8 File Offset: 0x000084A8
		public HEShell(int level)
		{
			base.Type = EnchantEnum.高爆弹;
			base.Quality = EnchantQualityEnum.神话;
			base.Name = "高爆弹";
			base.Color = "#F5A900";
			base.Level = level;
			base.MaxLevel = 3;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 90f },
				{ 2, 5f },
				{ 3, 5f }
			};
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A330 File Offset: 0x00008530
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			bool flag = attacker == null || target == null || ev == null;
			if (!flag)
			{
				IEnumerable<Player> list = Player.List;
				Func<Player, bool> <>9__0;
				Func<Player, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = (Player x) => x.Role.Side != attacker.Role.Side && Vector3.Distance(x.Position, target.Position) < (float)this.Level && x != target && x.IsAlive);
				}
				foreach (Player player in list.Where<Player>(func))
				{
					player.Hurt(ev.Amount, 0, "");
					player.ShowHitMarker(1f);
				}
			}
		}
	}
}
