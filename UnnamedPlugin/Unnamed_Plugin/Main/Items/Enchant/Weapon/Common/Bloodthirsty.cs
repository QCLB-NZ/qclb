using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.Events.EventArgs.Player;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;
using Main.Items.Weapon.SP;
using Main.UI;

namespace Main.Items.Enchant.Weapon.Common
{
	// Token: 0x0200003F RID: 63
	public class Bloodthirsty : EnchantBase
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x0000AF20 File Offset: 0x00009120
		public Bloodthirsty(int level)
		{
			base.Type = EnchantEnum.嗜血;
			base.Quality = EnchantQualityEnum.普通;
			base.Name = "嗜血";
			base.Color = "#03FF00";
			base.Level = level;
			base.MaxLevel = 2;
			base.MinLevel = 1;
			base.LevelProbabilities = new Dictionary<int, float>
			{
				{ 1, 50f },
				{ 2, 50f }
			};
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000AF9C File Offset: 0x0000919C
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
					Serial = customItem.Serial
				};
				enchantedFirearm.InitializeFirearmItem(firearm);
				customItem.Enchants.CopyEnchantsTo(enchantedFirearm.Enchants);
				CustomItemBase customItemBase;
				item.UnregisterCustomItems(out customItemBase);
				item.RegisterCustomItems(enchantedFirearm);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000B050 File Offset: 0x00009250
		public override void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
			CustomItemBase customItemBase;
			CustomFirearmBase customFirearmBase;
			bool flag;
			if (!(attacker == null) && !(target == null) && ev != null && attacker.CurrentItem != null && attacker.CurrentItem.TryGetCustomItem(out customItemBase))
			{
				customFirearmBase = customItemBase as CustomFirearmBase;
				if (customFirearmBase != null)
				{
					flag = this._addedDamage >= 30f;
					goto IL_004A;
				}
			}
			flag = true;
			IL_004A:
			bool flag2 = flag;
			if (!flag2)
			{
				Item currentItem = attacker.CurrentItem;
				this._causedDamage += ev.Amount;
				bool flag3 = this._causedDamage < 500f;
				if (!flag3)
				{
					int level = base.Level;
					this._addedDamage += (float)level;
					Item item = currentItem;
					Item item2 = item;
					Firearm firearm = item2 as Firearm;
					if (firearm == null)
					{
						Jailbird jailbird = item2 as Jailbird;
						if (jailbird != null)
						{
							jailbird.MeleeDamage += (float)level;
							jailbird.ChargeDamage += (float)level;
						}
					}
					else
					{
						customFirearmBase.Damage += (float)level;
						firearm.Damage += (float)level;
					}
					base.Description = string.Format("+{0}", this._addedDamage);
					attacker.SendMsg(string.Format("武器伤害+{0}", level), 2.5, true, 5);
					this._causedDamage = 0f;
				}
			}
		}

		// Token: 0x040000E7 RID: 231
		private float _causedDamage;

		// Token: 0x040000E8 RID: 232
		private float _addedDamage;
	}
}
