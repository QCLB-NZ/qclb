using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Exiled.API.Enums;
using PlayerRoles;
using UnityEngine;

namespace Main
{
	// Token: 0x02000009 RID: 9
	public static class StringUtil
	{
		// Token: 0x0600003B RID: 59 RVA: 0x000026AC File Offset: 0x000008AC
		public static string ToRoman(this int number)
		{
			bool flag = number == 1;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				bool flag2 = number < 1 || number > 3999;
				if (flag2)
				{
					text = string.Empty;
				}
				else
				{
					ValueTuple<int, string>[] array = new ValueTuple<int, string>[]
					{
						new ValueTuple<int, string>(1000, "M"),
						new ValueTuple<int, string>(900, "CM"),
						new ValueTuple<int, string>(500, "D"),
						new ValueTuple<int, string>(400, "CD"),
						new ValueTuple<int, string>(100, "C"),
						new ValueTuple<int, string>(90, "XC"),
						new ValueTuple<int, string>(50, "L"),
						new ValueTuple<int, string>(40, "XL"),
						new ValueTuple<int, string>(10, "X"),
						new ValueTuple<int, string>(9, "IX"),
						new ValueTuple<int, string>(5, "V"),
						new ValueTuple<int, string>(4, "IV"),
						new ValueTuple<int, string>(1, "I")
					};
					StringBuilder stringBuilder = new StringBuilder();
					foreach (ValueTuple<int, string> valueTuple in array)
					{
						int item = valueTuple.Item1;
						string item2 = valueTuple.Item2;
						while (number >= item)
						{
							stringBuilder.Append(item2);
							number -= item;
						}
					}
					text = stringBuilder.ToString();
				}
			}
			return text;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000285C File Offset: 0x00000A5C
		public static string GetChineseName(this RoomType roomType)
		{
			if (roomType <= 36)
			{
				switch (roomType)
				{
				case 29:
					return "办公区红房";
				case 30:
					return "办公区广播室";
				case 31:
					return "办公区A大门";
				default:
					if (roomType == 36)
					{
						return "办公区塌方隧道";
					}
					break;
				}
			}
			else
			{
				if (roomType == 43)
				{
					return "办公区B大门";
				}
				if (roomType == 44)
				{
					return "办公区损坏避难所";
				}
			}
			return "看到这个信息请找服务器技术汇报问题";
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000028D8 File Offset: 0x00000AD8
		public static string GetChineseName(this ItemType itemType)
		{
			string text;
			bool flag = StringUtil.ItemTypeChineseNames.TryGetValue(itemType, out text);
			string text2;
			if (flag)
			{
				text2 = text;
			}
			else
			{
				text2 = string.Format("未知物品 [{0}]", itemType);
			}
			return text2;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002910 File Offset: 0x00000B10
		public static string GetChineseName(this RoleTypeId role)
		{
			string text;
			switch (role)
			{
			case -1:
				text = "啊啊啊啊啊啊啊啊幻森你是一个好香好萌好可爱的香香软软的小男娘口牙！";
				break;
			case 0:
				text = "SCP-173";
				break;
			case 1:
				text = "D级人员";
				break;
			case 2:
				text = "观察者";
				break;
			case 3:
				text = "SCP-106";
				break;
			case 4:
			case 11:
			case 12:
			case 13:
				text = "MTF士兵";
				break;
			case 5:
				text = "SCP-049";
				break;
			case 6:
				text = "科学家";
				break;
			case 7:
				text = "SCP-079";
				break;
			case 8:
			case 18:
			case 19:
			case 20:
				text = "CI士兵";
				break;
			case 9:
				text = "SCP-096";
				break;
			case 10:
				text = "SCP-049-2";
				break;
			case 14:
				text = "教程角色";
				break;
			case 15:
				text = "设施安保";
				break;
			case 16:
				text = "SCP-939";
				break;
			case 17:
				text = "自定义角色[Exiled框架]";
				break;
			case 21:
				text = "视奸者";
				break;
			case 22:
				text = "电影制作员";
				break;
			case 23:
				text = ((Random.Range(1, 101) < 1) ? "嘟嘟大嘟嘟大" : "SCP-3114");
				break;
			case 24:
				text = "已离线";
				break;
			case 25:
				text = "火烈鸟";
				break;
			case 26:
				text = "阿尔法火烈鸟";
				break;
			case 27:
				text = "49的鸟";
				break;
			case 28:
				text = "机特鸟";
				break;
			case 29:
				text = "混裂鸟";
				break;
			default:
				text = "看到这个信息请找服务器技术汇报问题";
				break;
			}
			return text;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public static string NATOCodeConversion(string unitName)
		{
			bool flag = string.IsNullOrEmpty(unitName);
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				char c = unitName[0];
				text = string.Format("NATO_{0}", c);
			}
			return text;
		}

		// Token: 0x04000018 RID: 24
		private static readonly ReadOnlyDictionary<ItemType, string> ItemTypeChineseNames = new ReadOnlyDictionary<ItemType, string>(new Dictionary<ItemType, string>
		{
			{ 53, "A7 弹匣·杠杆式步枪" },
			{ 40, "AK 突击步枪" },
			{ 13, "COM-15" },
			{ 30, "COM-18" },
			{ 48, "COM-45" },
			{ 21, "维克托冲锋枪" },
			{ 20, "HK416-SR" },
			{ 52, "FR-MG-0 轻机枪" },
			{ 23, "MP7 冲锋枪" },
			{ 24, "M249 轻机枪" },
			{ 39, ".44 左轮手枪" },
			{ 62, "SCP-127" },
			{ 41, "DPS-12 霰弹枪" },
			{ 50, "囚鸟" },
			{ 47, "3X-分子裂解者" },
			{ 16, "Micro-H.I.D." },
			{ 0, "清洁工钥匙卡" },
			{ 1, "科学家钥匙卡" },
			{ 2, "研究主管钥匙卡" },
			{ 3, "区域经理钥匙卡" },
			{ 4, "警卫钥匙卡" },
			{ 5, "MTF列兵钥匙卡" },
			{ 6, "收容工程师钥匙卡" },
			{ 7, "MTF特工钥匙卡" },
			{ 8, "MTF队长钥匙卡" },
			{ 9, "设施经理钥匙卡" },
			{ 10, "混沌分裂者破解装置" },
			{ 11, "O5级别钥匙卡" },
			{ 63, "特遣队自定义钥匙卡" },
			{ 64, "常规自定义钥匙卡" },
			{ 65, "管理层自定义钥匙卡" },
			{ 66, "金属框自定义钥匙卡" },
			{ 61, "地表通行证" },
			{ 19, "12口径霰弹" },
			{ 22, "5.56×45mm子弹" },
			{ 27, ".44口径子弹" },
			{ 28, "7.62×39mm子弹" },
			{ 29, "9×19mm子弹" },
			{ 25, "高爆手雷" },
			{ 26, "闪光弹" },
			{ 31, "SCP-018" },
			{ 43, "SCP-2176" },
			{ 56, "雪球" },
			{ 14, "医疗包" },
			{ 17, "SCP-500" },
			{ 18, "SCP-207" },
			{ 33, "肾上腺素" },
			{ 34, "止痛药" },
			{ 51, "反向·SCP-207" },
			{ 36, "轻型护甲" },
			{ 37, "战斗护甲" },
			{ 38, "重型护甲" },
			{ 32, "SCP-268" },
			{ 42, "SCP-330" },
			{ 44, "SCP-244-A" },
			{ 45, "SCP-244-B" },
			{ 46, "SCP-1853" },
			{ 49, "SCP-1576" },
			{ 55, "SCP-1344" },
			{ 59, "SCP-1507の磁带" },
			{ 68, "SCP-1509" },
			{ 69, "SCP-021-J" },
			{ 12, "对讲机" },
			{ 15, "手电筒" },
			{ 35, "硬币" },
			{ 54, "灯笼" },
			{ 57, "煤炭" },
			{ 58, "特殊煤炭" },
			{ 67, "棉花糖人" },
			{ 60, "调试布娃娃移动器" },
			{ -1, "无物品" }
		});
	}
}
