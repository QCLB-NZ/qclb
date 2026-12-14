using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Main.Items.Interface.Enchant
{
	// Token: 0x02000025 RID: 37
	public static class EnchantExtensions
	{
		// Token: 0x06000139 RID: 313 RVA: 0x000088A4 File Offset: 0x00006AA4
		public static void CopyEnchantsTo(this ConcurrentDictionary<EnchantEnum, EnchantBase> source, ConcurrentDictionary<EnchantEnum, EnchantBase> target)
		{
			foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in source)
			{
				target.TryAdd(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}
}
