using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using Main.Items;
using Main.Items.Interface.Enchant;
using UnityEngine;

namespace Main.Object.Enchant
{
	// Token: 0x0200001E RID: 30
	public class EnchantmentPool
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x00006C45 File Offset: 0x00004E45
		private EnchantmentPool(string name, Dictionary<EnchantQualityEnum, float> customWeights = null)
		{
			this._poolName = name;
			this._qualityWeights = ((customWeights != null) ? new Dictionary<EnchantQualityEnum, float>(customWeights) : new Dictionary<EnchantQualityEnum, float>(EnchantmentPool.DefaultQualityWeights));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006C74 File Offset: 0x00004E74
		public static void InitializeDefault()
		{
			bool flag = EnchantmentPool._defaultPool != null;
			if (!flag)
			{
				bool flag2 = DateUtil.IsAprilFoolsDay();
				if (flag2)
				{
					EnchantmentPool._defaultPool = new EnchantmentPool("AprilFools", EnchantmentPool.AprilFoolsQualityWeights);
					EnchantmentPool.RegisteredPools["AprilFools"] = EnchantmentPool._defaultPool;
					Log.Info("[附魔池] 今天是愚人节！已启用特殊概率配置");
				}
				else
				{
					EnchantmentPool._defaultPool = new EnchantmentPool("Default", null);
					EnchantmentPool.RegisteredPools["Default"] = EnchantmentPool._defaultPool;
				}
				Log.Info("[附魔池] 默认池已初始化：" + EnchantmentPool._defaultPool._poolName);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006D18 File Offset: 0x00004F18
		public static void RegisterPool(string poolName, Dictionary<EnchantQualityEnum, float> qualityWeights)
		{
			bool flag = string.IsNullOrEmpty(poolName);
			if (flag)
			{
				Log.Warn("[附魔池] 注册失败：附魔池名称不能为空");
			}
			else
			{
				bool flag2 = qualityWeights != null && !qualityWeights.Any<KeyValuePair<EnchantQualityEnum, float>>();
				if (flag2)
				{
					Log.Warn("[附魔池] 注册失败：" + poolName + " 的概率配置为空");
				}
				else
				{
					EnchantmentPool enchantmentPool = new EnchantmentPool(poolName, qualityWeights);
					EnchantmentPool.RegisteredPools[poolName] = enchantmentPool;
					Log.Info("[附魔池] 已注册：" + poolName);
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006D90 File Offset: 0x00004F90
		public static void RegisterPool(string poolName)
		{
			EnchantmentPool.RegisterPool(poolName, null);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006D9C File Offset: 0x00004F9C
		public static EnchantmentPool GetPool(string poolName)
		{
			EnchantmentPool.InitializeDefault();
			bool flag = string.IsNullOrEmpty(poolName);
			EnchantmentPool enchantmentPool;
			if (flag)
			{
				enchantmentPool = EnchantmentPool._defaultPool;
			}
			else
			{
				EnchantmentPool enchantmentPool2;
				bool flag2 = EnchantmentPool.RegisteredPools.TryGetValue(poolName, out enchantmentPool2);
				if (flag2)
				{
					enchantmentPool = enchantmentPool2;
				}
				else
				{
					Log.Warn("[附魔池] 未找到池：" + poolName + "，使用默认池");
					enchantmentPool = EnchantmentPool._defaultPool;
				}
			}
			return enchantmentPool;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006DF8 File Offset: 0x00004FF8
		public static void SetDefaultPool(string poolName)
		{
			bool flag = string.IsNullOrEmpty(poolName);
			if (flag)
			{
				Log.Warn("[附魔池] 设置失败：池名称不能为空");
			}
			else
			{
				EnchantmentPool enchantmentPool;
				bool flag2 = !EnchantmentPool.RegisteredPools.TryGetValue(poolName, out enchantmentPool);
				if (flag2)
				{
					Log.Warn("[附魔池] 设置失败：未找到池 " + poolName);
				}
				else
				{
					EnchantmentPool._defaultPool = enchantmentPool;
					Log.Info("[附魔池] 已设置默认池为：" + poolName);
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006E60 File Offset: 0x00005060
		public EnchantQualityEnum GetRandomQuality()
		{
			bool flag = this._qualityWeights == null || !this._qualityWeights.Any<KeyValuePair<EnchantQualityEnum, float>>();
			EnchantQualityEnum enchantQualityEnum;
			if (flag)
			{
				enchantQualityEnum = EnchantQualityEnum.普通;
			}
			else
			{
				float num = this._qualityWeights.Values.Sum();
				bool flag2 = num <= 0f;
				if (flag2)
				{
					Log.Warn("[附魔池] " + this._poolName + " 的总权重为 0，使用默认概率");
					enchantQualityEnum = EnchantQualityEnum.普通;
				}
				else
				{
					float num2 = Random.Range(0f, num);
					float num3 = 0f;
					foreach (KeyValuePair<EnchantQualityEnum, float> keyValuePair in this._qualityWeights)
					{
						num3 += keyValuePair.Value;
						bool flag3 = num2 <= num3;
						if (flag3)
						{
							return keyValuePair.Key;
						}
					}
					enchantQualityEnum = EnchantQualityEnum.普通;
				}
			}
			return enchantQualityEnum;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006F58 File Offset: 0x00005158
		public EnchantEnum GetRandomEnchantFromPool(List<EnchantEnum> availableEnchants)
		{
			bool flag = availableEnchants == null || !availableEnchants.Any<EnchantEnum>();
			EnchantEnum enchantEnum;
			if (flag)
			{
				Log.Warn("[附魔池] 可用附魔列表为空");
				enchantEnum = EnchantEnum.None;
			}
			else
			{
				int num = 3;
				int i = 0;
				while (i < num)
				{
					EnchantQualityEnum quality = this.GetRandomQuality();
					List<EnchantEnum> list = availableEnchants.Where<EnchantEnum>(delegate(EnchantEnum e)
					{
						EnchantBase enchantBase = CustomItemMap.CreateEnchant(e, 1);
						return enchantBase.Quality == quality;
					}).ToList<EnchantEnum>();
					bool flag2 = list.Any<EnchantEnum>();
					if (flag2)
					{
						return list[Random.Range(0, list.Count)];
					}
					i++;
					bool flag3 = i >= num;
					if (flag3)
					{
						break;
					}
				}
				EnchantEnum enchantEnum2 = availableEnchants.FirstOrDefault<EnchantEnum>();
				Log.Warn(string.Format("[附魔池] 无法找到匹配的附魔，回退到：{0}", enchantEnum2));
				enchantEnum = enchantEnum2;
			}
			return enchantEnum;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000702C File Offset: 0x0000522C
		public static EnchantEnum GetRandomEnchant(List<EnchantEnum> availableEnchants)
		{
			EnchantmentPool.InitializeDefault();
			return EnchantmentPool._defaultPool.GetRandomEnchantFromPool(availableEnchants);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00007050 File Offset: 0x00005250
		public static EnchantEnum GetRandomEnchant(string poolName, List<EnchantEnum> availableEnchants)
		{
			EnchantmentPool pool = EnchantmentPool.GetPool(poolName);
			return pool.GetRandomEnchantFromPool(availableEnchants);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007070 File Offset: 0x00005270
		public static IEnumerable<string> GetRegisteredPoolNames()
		{
			return EnchantmentPool.RegisteredPools.Keys.ToList<string>();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007094 File Offset: 0x00005294
		public static bool HasPool(string poolName)
		{
			return !string.IsNullOrEmpty(poolName) && EnchantmentPool.RegisteredPools.ContainsKey(poolName);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000070BC File Offset: 0x000052BC
		public static void RemovePool(string poolName)
		{
			bool flag = string.IsNullOrEmpty(poolName);
			if (!flag)
			{
				bool flag2 = EnchantmentPool.RegisteredPools.Remove(poolName);
				if (flag2)
				{
					Log.Info("[附魔池] 已移除：" + poolName);
					EnchantmentPool defaultPool = EnchantmentPool._defaultPool;
					bool flag3 = ((defaultPool != null) ? defaultPool._poolName : null) == poolName;
					if (flag3)
					{
						EnchantmentPool._defaultPool = null;
						EnchantmentPool.InitializeDefault();
						Log.Warn("[附魔池] 默认池已被移除，已重新初始化");
					}
				}
			}
		}

		// Token: 0x04000052 RID: 82
		private readonly string _poolName;

		// Token: 0x04000053 RID: 83
		private readonly Dictionary<EnchantQualityEnum, float> _qualityWeights;

		// Token: 0x04000054 RID: 84
		private static EnchantmentPool _defaultPool;

		// Token: 0x04000055 RID: 85
		private static readonly Dictionary<string, EnchantmentPool> RegisteredPools = new Dictionary<string, EnchantmentPool>();

		// Token: 0x04000056 RID: 86
		private static readonly Dictionary<EnchantQualityEnum, float> DefaultQualityWeights = new Dictionary<EnchantQualityEnum, float>
		{
			{
				EnchantQualityEnum.神话,
				10f
			},
			{
				EnchantQualityEnum.稀有,
				30f
			},
			{
				EnchantQualityEnum.普通,
				40f
			},
			{
				EnchantQualityEnum.诅咒,
				20f
			}
		};

		// Token: 0x04000057 RID: 87
		private static readonly Dictionary<EnchantQualityEnum, float> AprilFoolsQualityWeights = new Dictionary<EnchantQualityEnum, float>
		{
			{
				EnchantQualityEnum.诅咒,
				85f
			},
			{
				EnchantQualityEnum.普通,
				5f
			},
			{
				EnchantQualityEnum.稀有,
				5f
			},
			{
				EnchantQualityEnum.神话,
				5f
			}
		};
	}
}
