using System;
using System.Collections.Generic;
using System.Text;

namespace InfinityPatch
{
	// Token: 0x02000006 RID: 6
	public static class H
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002984 File Offset: 0x00000B84
		public static void GetLevelPostfix(ref int __result)
		{
			if (__result >= 4294967)
			{
				__result = -1;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000029A4 File Offset: 0x00000BA4
		public static bool DisplayNicknamePrefix(ref string v)
		{
			bool flag;
			if (string.IsNullOrEmpty(v) || v[0] != '[')
			{
				flag = true;
			}
			else
			{
				int num = v.IndexOf("Lv.");
				int num2 = num + 3;
				int num3 = v.IndexOf(']', num2);
				if (num < 0 || num3 < 0)
				{
					flag = true;
				}
				else
				{
					int num4;
					if (int.TryParse(v.Substring(num2, num3 - num2), out num4) && num4 >= 4294967)
					{
						v = v.Substring(0, num2) + "∞" + v.Substring(num3);
					}
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002A58 File Offset: 0x00000C58
		public static void ProxInfoPostfix(StringBuilder sb)
		{
			foreach (KeyValuePair<string, string> keyValuePair in H.K)
			{
				sb.Replace(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public static void SpecFixPostfix(StringBuilder sb)
		{
			try
			{
				string text = sb.ToString();
				int num = text.IndexOf("当前观战人数");
				if (num >= 0)
				{
					int num2 = text.LastIndexOf('\n', num);
					num2 = ((num2 >= 0) ? (num2 + 1) : 0);
					int num3 = text.IndexOf('\n', num);
					if (num3 < 0)
					{
						num3 = text.Length;
					}
					if (num3 < text.Length)
					{
						num3++;
					}
					while (num2 > 0 && num2 >= 2 && text[num2 - 1] == '\n' && text[num2 - 2] == '\n')
					{
						num2 -= 2;
					}
					while (num2 > 0 && text[num2 - 1] == '\n')
					{
						num2--;
					}
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num3 > num2)
					{
						int num4 = num3 - num2;
						if (num2 + num4 <= sb.Length)
						{
							sb.Remove(num2, num4);
							sb.Append(text.Substring(num2, num4));
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x04000005 RID: 5
		private static readonly Dictionary<string, string> K = new Dictionary<string, string>
		{
			{ "Coarse", "粗加" },
			{ "Rough", "超粗" },
			{ "1:1", "1:1" },
			{ "Fine", "精加" },
			{ "VeryFine", "超精" }
		};
	}
}
