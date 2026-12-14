using System;
using System.Collections.Generic;
using Main.Items.Enchant.Universal.Curse;
using Main.Items.Enchant.Universal.Legend;
using Main.Items.Enchant.Weapon.Common;
using Main.Items.Enchant.Weapon.Curse;
using Main.Items.Enchant.Weapon.Legend;
using Main.Items.Enchant.Weapon.Rare;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;

namespace Main.Items
{
	// Token: 0x02000020 RID: 32
	public static class CustomItemMap
	{
		// Token: 0x06000118 RID: 280 RVA: 0x000084D4 File Offset: 0x000066D4
		public static EnchantBase CreateEnchant(EnchantEnum enchantType, int level = 1)
		{
			Type type;
			bool flag = !CustomItemMap.EnchantTypeMap.TryGetValue(enchantType, out type);
			if (flag)
			{
				throw new ArgumentException(string.Format("未知的附魔类型：{0}", enchantType));
			}
			EnchantBase enchantBase = Activator.CreateInstance(type, new object[] { level }) as EnchantBase;
			bool flag2 = enchantBase == null;
			if (flag2)
			{
				throw new InvalidOperationException("无法创建 " + type.Name + " 的实例");
			}
			return enchantBase;
		}

		// Token: 0x04000059 RID: 89
		public static readonly Dictionary<CustomItemEnum, Func<CustomItemBase>> ItemTypeMap = new Dictionary<CustomItemEnum, Func<CustomItemBase>>();

		// Token: 0x0400005A RID: 90
		private static readonly Dictionary<EnchantEnum, Type> EnchantTypeMap = new Dictionary<EnchantEnum, Type>
		{
			{
				EnchantEnum.破妄,
				typeof(BreakDelusion)
			},
			{
				EnchantEnum.截断,
				typeof(Truncate)
			},
			{
				EnchantEnum.魂击,
				typeof(SoulPoint)
			},
			{
				EnchantEnum.魔法子弹,
				typeof(MagicBullet)
			},
			{
				EnchantEnum.无限,
				typeof(Infinite)
			},
			{
				EnchantEnum.高爆弹,
				typeof(HEShell)
			},
			{
				EnchantEnum.粘液,
				typeof(Mucus)
			},
			{
				EnchantEnum.眩晕,
				typeof(Blurred)
			},
			{
				EnchantEnum.郊狼发射器,
				typeof(CoyoteLauncher)
			},
			{
				EnchantEnum.吸血,
				typeof(LifeAbsorption)
			},
			{
				EnchantEnum.智慧核心,
				typeof(SmartCore)
			},
			{
				EnchantEnum.空尖弹,
				typeof(JHPBullet)
			},
			{
				EnchantEnum.穿甲弹,
				typeof(APBullet)
			},
			{
				EnchantEnum.饮血,
				typeof(DrinkBlood)
			},
			{
				EnchantEnum.嗜血,
				typeof(Bloodthirsty)
			},
			{
				EnchantEnum.扩容,
				typeof(Expansion)
			},
			{
				EnchantEnum.刺刀,
				typeof(Bayonet)
			},
			{
				EnchantEnum.狙击,
				typeof(Snipe)
			},
			{
				EnchantEnum.反智慧核心,
				typeof(AntiSmartCore)
			},
			{
				EnchantEnum.羸弱,
				typeof(Feeble)
			},
			{
				EnchantEnum.节扎术,
				typeof(Ligation)
			},
			{
				EnchantEnum.弑主,
				typeof(Regicide)
			},
			{
				EnchantEnum.I9,
				typeof(I9)
			},
			{
				EnchantEnum.I人,
				typeof(IHuman)
			},
			{
				EnchantEnum.消失诅咒,
				typeof(Vanishing)
			},
			{
				EnchantEnum.高阶消失诅咒,
				typeof(HigherVanishing)
			},
			{
				EnchantEnum.真消失诅咒,
				typeof(AntiHigherVanishing)
			},
			{
				EnchantEnum.病毒,
				typeof(Virus)
			}
		};
	}
}
