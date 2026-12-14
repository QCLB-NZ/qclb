using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AdminToys;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using LabApi.Events;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using Main.Function;
using Main.Items;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;
using Main.UI;
using ProjectMER.Features;
using ProjectMER.Features.Objects;
using UnityEngine;

namespace Main.Object.Enchant
{
	// Token: 0x0200001D RID: 29
	public class EnchantingTable
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000614C File Offset: 0x0000434C
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00006154 File Offset: 0x00004354
		public bool IsSpawned { get; private set; } = false;

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000615D File Offset: 0x0000435D
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00006165 File Offset: 0x00004365
		public bool IsInteractable { get; private set; } = true;

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x0000616E File Offset: 0x0000436E
		public InteractableToy InteractableToy
		{
			get
			{
				return this._interactableToy;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00006176 File Offset: 0x00004376
		public Vector3 Position
		{
			get
			{
				SchematicObject tableSchematic = this._tableSchematic;
				return (tableSchematic != null) ? tableSchematic.Position : Vector3.zero;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x0000618E File Offset: 0x0000438E
		public Quaternion Rotation
		{
			get
			{
				SchematicObject tableSchematic = this._tableSchematic;
				return (tableSchematic != null) ? tableSchematic.Rotation : Quaternion.identity;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000061A6 File Offset: 0x000043A6
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000061AE File Offset: 0x000043AE
		public List<EnchantEnum> AvailableEnchants { get; set; } = new List<EnchantEnum>();

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000061B7 File Offset: 0x000043B7
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000061BF File Offset: 0x000043BF
		public string EnchantPoolName { get; set; } = (DateUtil.IsAprilFoolsDay() ? "AprilFools" : "Default");

		// Token: 0x060000D7 RID: 215 RVA: 0x000061C8 File Offset: 0x000043C8
		public EnchantingTable(string name, Vector3 pos, Quaternion rot, Transform parent = null, float interactDuration = 3f)
		{
			this._name = name;
			EnchantmentPool.InitializeDefault();
			this._tableSchematic = ObjectSpawner.SpawnSchematic("EnchantingTable", pos, rot);
			bool flag = parent != null;
			if (flag)
			{
				this._tableSchematic.transform.SetParent(parent);
			}
			AdminToy adminToy;
			InteractableToy interactableToy;
			bool flag2;
			if (AdminToy.TryGet(this._tableSchematic.AdminToyBases.First<AdminToyBase>((AdminToyBase x) => x.name == "交互玩具"), ref adminToy))
			{
				interactableToy = adminToy as InteractableToy;
				flag2 = interactableToy == null;
			}
			else
			{
				flag2 = true;
			}
			bool flag3 = flag2;
			if (!flag3)
			{
				this._interactableToy = interactableToy;
				this._interactableToy.InteractionDuration = interactDuration;
				this.AvailableEnchants = (from EnchantEnum e in Enum.GetValues(typeof(EnchantEnum))
					where !EnchantingTable.DisableEnchantingTypes.Contains(e)
					select e).ToList<EnchantEnum>();
				this.RegisterEvents();
				this.IsSpawned = true;
				Log.Info(string.Format("附魔台已初始化在位置：{0}，使用附魔池：{1}", pos, this.EnchantPoolName));
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006324 File Offset: 0x00004524
		public void SetInteractable(bool interactable)
		{
			this.IsInteractable = interactable;
			bool flag = this._interactableToy != null;
			if (flag)
			{
				this._interactableToy.IsLocked = !this.IsInteractable;
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006360 File Offset: 0x00004560
		private bool EnchantPlayerItemRandom(Player player, EnchantQualityEnum? quality = null)
		{
			Log.Info("[附魔台] EnchantPlayerItemRandom 开始 - player=" + ((player != null) ? player.Nickname : null));
			bool flag = player == null || player.CurrentItem == null;
			bool flag2;
			if (flag)
			{
				Log.Info("[附魔台] 失败: 玩家null或没有手持物品");
				player.SendMsg("你必须手持一个物品", 5.0, true, 5);
				flag2 = false;
			}
			else
			{
				Log.Info(string.Format("[附魔台] 手持物品: Type={0}, Serial={1}", player.CurrentItem.Type, player.CurrentItem.Serial));
				Item item = Item.Get(player.CurrentItem.Serial);
				Log.Info("[附魔台] Item.Get 结果: " + ((item != null) ? item.Type.ToString() : "null"));
				ItemCategory category = ItemExtensions.GetCategory(item.Type);
				Log.Info(string.Format("[附魔台] 物品类别: {0}", category));
				bool flag3 = category != 4 && category != 7;
				if (flag3)
				{
					Log.Info(string.Format("[附魔台] 失败: 物品不是武器 (类别={0})", category));
					player.SendMsg("手持物品必须是一个武器！", 5.0, true, 5);
					flag2 = false;
				}
				else
				{
					CustomItemBase customItemBase;
					bool flag4 = item.TryGetCustomItem(out customItemBase) && customItemBase.Enchants.Count >= 2;
					if (flag4)
					{
						Log.Info("[附魔台] 失败: 物品已有2个附魔");
						player.SendMsg("手持物品已达到附魔上限（2个）！", 5.0, true, 5);
						flag2 = false;
					}
					else
					{
						bool flag5 = quality != null;
						EnchantEnum enchantEnum;
						if (flag5)
						{
							List<EnchantEnum> list = this.AvailableEnchants.Where<EnchantEnum>(delegate(EnchantEnum e)
							{
								EnchantBase enchantBase2 = CustomItemMap.CreateEnchant(e, 1);
								EnchantQualityEnum quality2 = enchantBase2.Quality;
								EnchantQualityEnum? quality3 = quality;
								return (quality2 == quality3.GetValueOrDefault()) & (quality3 != null);
							}).ToList<EnchantEnum>();
							bool flag6 = !list.Any<EnchantEnum>();
							if (flag6)
							{
								Log.Info("[附魔台] 失败: 没有该品质的附魔");
								return false;
							}
							enchantEnum = list[Random.Range(0, list.Count)];
						}
						else
						{
							enchantEnum = EnchantmentPool.GetRandomEnchant(this.EnchantPoolName, this.AvailableEnchants);
						}
						Log.Info(string.Format("[附魔台] 选中附魔: {0}", enchantEnum));
						EnchantBase enchantBase = CustomItemMap.CreateEnchant(enchantEnum, 1);
						Log.Info(string.Format("[附魔台] 附魔实例: Name={0}, Quality={1}", (enchantBase != null) ? enchantBase.Name : null, (enchantBase != null) ? new EnchantQualityEnum?(enchantBase.Quality) : null));
						int randomLevelByProbability = this.GetRandomLevelByProbability(enchantBase);
						enchantBase.Level = randomLevelByProbability;
						Log.Info(string.Format("[附魔台] 附魔等级: {0}", randomLevelByProbability));
						try
						{
							item.Enchant(enchantBase, "#FFFFFF");
							Log.Info(string.Format("[附魔台] 附魔成功! {0} Lv.{1}", enchantBase.Name, randomLevelByProbability));
							player.SendMsg(string.Format("<color=#FFD700>附魔成功：[{0}] Lv.{1}</color>", enchantBase.Name, randomLevelByProbability), 5.0, true, 5);
							flag2 = true;
						}
						catch (Exception ex)
						{
							Log.Error(string.Format("[附魔台] 附魔异常: {0}", ex));
							flag2 = false;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000066AC File Offset: 0x000048AC
		private int GetRandomLevelByProbability(EnchantBase enchant)
		{
			bool flag = enchant.LevelProbabilities == null || !enchant.LevelProbabilities.Any<KeyValuePair<int, float>>();
			int num;
			if (flag)
			{
				num = 1;
			}
			else
			{
				float num2 = enchant.LevelProbabilities.Values.Sum();
				float num3 = Random.Range(0f, num2);
				float num4 = 0f;
				foreach (KeyValuePair<int, float> keyValuePair in enchant.LevelProbabilities)
				{
					num4 += keyValuePair.Value;
					bool flag2 = num3 <= num4;
					if (flag2)
					{
						return keyValuePair.Key;
					}
				}
				num = 1;
			}
			return num;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006770 File Offset: 0x00004970
		private void OnPlayerSearchedToyStatic(PlayerSearchedToyEventArgs ev)
		{
			bool flag = this._interactableToy == null || this._interactableToy.GameObject == null;
			if (!flag)
			{
				bool flag2 = this._interactableToy.GameObject != ev.Interactable.GameObject;
				if (!flag2)
				{
					Log.Info("玩家 " + ev.Player.Nickname + " 搜索了附魔台 " + this._name);
					DelayedTaskManager.AddTask(0.5f, delegate
					{
						Player player = Player.Get(ev.Player.UserId);
						bool flag3 = player != null && player.IsAlive;
						if (flag3)
						{
							this.EnchantPlayerItemRandom(player, null);
						}
					});
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000681C File Offset: 0x00004A1C
		private void RegisterEvents()
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006820 File Offset: 0x00004A20
		public void Destroy()
		{
			this.IsSpawned = false;
			this.SetInteractable(false);
			bool flag = this._tableSchematic != null && this._tableSchematic.gameObject != null;
			if (flag)
			{
				this._tableSchematic.Destroy();
			}
			this._tableSchematic = null;
			this._interactableToy = null;
			EnchantingTable.ActiveTables.Remove(this);
			Log.Info("附魔台已销毁");
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006898 File Offset: 0x00004A98
		public static EnchantingTable Create(string name, Vector3 pos, Quaternion rot, Transform parent = null, float interactDuration = 3f, string enchantPoolName = null)
		{
			EnchantingTable enchantingTable = new EnchantingTable(name, pos, rot, parent, interactDuration);
			bool flag = enchantPoolName != null;
			if (flag)
			{
				enchantingTable.EnchantPoolName = enchantPoolName;
			}
			EnchantingTable.ActiveTables.Add(enchantingTable);
			return enchantingTable;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000068D8 File Offset: 0x00004AD8
		public static void DestroyAllTables()
		{
			foreach (EnchantingTable enchantingTable in EnchantingTable.ActiveTables.ToArray())
			{
				enchantingTable.Destroy();
			}
			EnchantingTable.ActiveTables.Clear();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006916 File Offset: 0x00004B16
		public static List<EnchantingTable> GetAllTable()
		{
			return EnchantingTable.ActiveTables;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000691D File Offset: 0x00004B1D
		private static void Reset()
		{
			EnchantingTable.DestroyAllTables();
			EnchantingTable.ActiveTables.Clear();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006934 File Offset: 0x00004B34
		private static void OnPlayerSearchedToy(PlayerSearchedToyEventArgs ev)
		{
			string text = "[附魔台] SearchedToy 事件触发 - 玩家: {0}, ActiveTables: {1}";
			Player player = ev.Player;
			Log.Info(string.Format(text, (player != null) ? player.Nickname : null, EnchantingTable.ActiveTables.Count));
			foreach (EnchantingTable enchantingTable in EnchantingTable.ActiveTables)
			{
				string text2 = "[附魔台] 检查桌子: InteractableToy={0}, IsLocked={1}";
				object obj = ((enchantingTable._interactableToy != null) ? enchantingTable._interactableToy.GetType().Name : "null");
				InteractableToy interactableToy = enchantingTable._interactableToy;
				Log.Info(string.Format(text2, obj, (interactableToy != null) ? new bool?(interactableToy.IsLocked) : null));
			}
			IEnumerable<EnchantingTable> activeTables = EnchantingTable.ActiveTables;
			Func<EnchantingTable, bool> <>9__0;
			Func<EnchantingTable, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (EnchantingTable x) => x._interactableToy != null && x._interactableToy.GameObject == ev.Interactable.GameObject);
			}
			using (IEnumerator<EnchantingTable> enumerator2 = activeTables.Where<EnchantingTable>(func).GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					EnchantingTable enchantingTable2 = enumerator2.Current;
					Log.Info("[附魔台] 匹配成功! 桌子=" + enchantingTable2._name);
					Player player2 = Player.Get(ev.Player.UserId);
					Log.Info(string.Format("[附魔台] 玩家获取: {0}, IsAlive={1}", (player2 != null) ? player2.Nickname : "null", (player2 != null) ? new bool?(player2.IsAlive) : null));
					bool flag = player2 != null && player2.IsAlive;
					if (flag)
					{
						string text3 = "[附魔台] 开始附魔 - 玩家手持: {0}";
						Item currentItem = player2.CurrentItem;
						Log.Info(string.Format(text3, (currentItem != null) ? new ItemType?(currentItem.Type) : null));
						enchantingTable2.EnchantPlayerItemRandom(player2, null);
					}
				}
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006B58 File Offset: 0x00004D58
		public static void Register()
		{
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = EnchantingTable.<>O.<0>__Reset) == null)
			{
				customEventHandler = (EnchantingTable.<>O.<0>__Reset = new CustomEventHandler(EnchantingTable.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers + customEventHandler;
			LabEventHandler<PlayerSearchedToyEventArgs> labEventHandler;
			if ((labEventHandler = EnchantingTable.<>O.<1>__OnPlayerSearchedToy) == null)
			{
				labEventHandler = (EnchantingTable.<>O.<1>__OnPlayerSearchedToy = new LabEventHandler<PlayerSearchedToyEventArgs>(EnchantingTable.OnPlayerSearchedToy));
			}
			PlayerEvents.SearchedToy += labEventHandler;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006BB4 File Offset: 0x00004DB4
		public static void Unregister()
		{
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler;
			if ((customEventHandler = EnchantingTable.<>O.<0>__Reset) == null)
			{
				customEventHandler = (EnchantingTable.<>O.<0>__Reset = new CustomEventHandler(EnchantingTable.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler;
			LabEventHandler<PlayerSearchedToyEventArgs> labEventHandler;
			if ((labEventHandler = EnchantingTable.<>O.<1>__OnPlayerSearchedToy) == null)
			{
				labEventHandler = (EnchantingTable.<>O.<1>__OnPlayerSearchedToy = new LabEventHandler<PlayerSearchedToyEventArgs>(EnchantingTable.OnPlayerSearchedToy));
			}
			PlayerEvents.SearchedToy -= labEventHandler;
		}

		// Token: 0x04000049 RID: 73
		private string _name;

		// Token: 0x0400004A RID: 74
		private SchematicObject _tableSchematic;

		// Token: 0x0400004B RID: 75
		private InteractableToy _interactableToy;

		// Token: 0x04000050 RID: 80
		public static readonly List<EnchantEnum> DisableEnchantingTypes = new List<EnchantEnum>(4)
		{
			EnchantEnum.None,
			EnchantEnum.破妄,
			EnchantEnum.截断,
			EnchantEnum.魂击
		};

		// Token: 0x04000051 RID: 81
		private static readonly List<EnchantingTable> ActiveTables = new List<EnchantingTable>();

		// Token: 0x0200007B RID: 123
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001B2 RID: 434
			public static CustomEventHandler <0>__Reset;

			// Token: 0x040001B3 RID: 435
			public static LabEventHandler<PlayerSearchedToyEventArgs> <1>__OnPlayerSearchedToy;
		}
	}
}
