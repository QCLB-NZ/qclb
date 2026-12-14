using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp914;
using Main.Items.Interface.Enchant;
using Main.UI;
using UnityEngine;

namespace Main.Items.Interface.CustomItem
{
	// Token: 0x02000029 RID: 41
	public abstract class CustomItemBase
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00009420 File Offset: 0x00007620
		public Player Owner
		{
			get
			{
				Item item = Item.Get(this.Serial);
				return (item != null) ? item.Owner : null;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00009439 File Offset: 0x00007639
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00009441 File Offset: 0x00007641
		public string Name { get; set; } = "";

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000944A File Offset: 0x0000764A
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00009452 File Offset: 0x00007652
		public string Color { get; set; } = "#FFFFFF";

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000945B File Offset: 0x0000765B
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00009463 File Offset: 0x00007663
		public CustomItemDescription CustomItemDescription { get; set; } = new CustomItemDescription
		{
			Description = "",
			DisplayDuration = 5f
		};

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000946C File Offset: 0x0000766C
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00009474 File Offset: 0x00007674
		public ItemType BasicGameItemType { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000947D File Offset: 0x0000767D
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00009485 File Offset: 0x00007685
		public CustomItemEnum CustomItemType { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000948E File Offset: 0x0000768E
		public ConcurrentDictionary<EnchantEnum, EnchantBase> Enchants { get; } = new ConcurrentDictionary<EnchantEnum, EnchantBase>();

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00009496 File Offset: 0x00007696
		// (set) Token: 0x0600017A RID: 378 RVA: 0x0000949E File Offset: 0x0000769E
		public Vector3 Scale { get; set; } = Vector3.one;

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000094A7 File Offset: 0x000076A7
		// (set) Token: 0x0600017C RID: 380 RVA: 0x000094AF File Offset: 0x000076AF
		public float Weight { get; set; } = 0f;

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600017D RID: 381 RVA: 0x000094B8 File Offset: 0x000076B8
		// (set) Token: 0x0600017E RID: 382 RVA: 0x000094C0 File Offset: 0x000076C0
		public ushort Serial { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600017F RID: 383 RVA: 0x000094C9 File Offset: 0x000076C9
		// (set) Token: 0x06000180 RID: 384 RVA: 0x000094D1 File Offset: 0x000076D1
		public bool UseDescription { get; set; } = true;

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000094DA File Offset: 0x000076DA
		// (set) Token: 0x06000182 RID: 386 RVA: 0x000094E2 File Offset: 0x000076E2
		public bool DisPlayEnchantPrefix { get; set; } = true;

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000094EB File Offset: 0x000076EB
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000094F3 File Offset: 0x000076F3
		public bool DisPlayEnchant { get; set; } = true;

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000094FC File Offset: 0x000076FC
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00009504 File Offset: 0x00007704
		public bool CanDealDamageInTimeStop { get; set; } = false;

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000950D File Offset: 0x0000770D
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00009515 File Offset: 0x00007715
		public bool IgnoreTimeStop { get; set; } = false;

		// Token: 0x06000189 RID: 393 RVA: 0x00009520 File Offset: 0x00007720
		public virtual bool IsANTItem()
		{
			CustomItemEnum customItemType = this.CustomItemType;
			return customItemType - CustomItemEnum.Ant轮回湮灭者 <= 6;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00009548 File Offset: 0x00007748
		public virtual CustomItemBase Give(Player player)
		{
			Item item = player.AddItem(this.BasicGameItemType);
			item.Scale = this.Scale;
			this.Serial = item.Serial;
			item.RegisterCustomItems(this);
			return this;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000958C File Offset: 0x0000778C
		public virtual CustomItemBase Spawn(Vector3 pos)
		{
			Pickup pickup = Pickup.CreateAndSpawn(this.BasicGameItemType, pos, null, null);
			pickup.Scale = this.Scale;
			this.Serial = pickup.Serial;
			pickup.RegisterCustomItems(this);
			return this;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000095D8 File Offset: 0x000077D8
		public virtual void OnDestroy()
		{
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000095DB File Offset: 0x000077DB
		public virtual void OnPickingUp(PickingUpItemEventArgs ev)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000095E0 File Offset: 0x000077E0
		public virtual void OnChangingItem(ChangingItemEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.Item == null || !ev.Item.TryGetCustomItem(out customItemBase) || !customItemBase.UseDescription;
			if (!flag)
			{
				string text = ((this.Enchants.Any<KeyValuePair<EnchantEnum, EnchantBase>>() && this.DisPlayEnchantPrefix) ? "<color=#CD00FF>附魔</color>-" : "");
				string text2 = string.Concat(new string[]
				{
					"[",
					text,
					"<color=",
					customItemBase.Color,
					">",
					customItemBase.Name,
					"</color>]\n",
					customItemBase.CustomItemDescription.Description,
					"\n"
				});
				string text3;
				if (!this.DisPlayEnchant)
				{
					text3 = "";
				}
				else
				{
					text3 = string.Join(" ", this.Enchants.Values.Select<EnchantBase, string>((EnchantBase e) => string.Concat(new string[]
					{
						"<color=",
						e.Color,
						">",
						e.Name,
						e.Level.ToRoman(),
						e.Description,
						"</color>"
					})));
				}
				string text4 = text3;
				string text5 = ((text4.Length > 0) ? ("[" + text4 + "]") : "");
				UIHint.SendMsgRight(text2 + text5, ev.Player, (double)customItemBase.CustomItemDescription.DisplayDuration);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00009724 File Offset: 0x00007924
		public virtual string GetBaseItemDisplayText(CustomItemBase item)
		{
			string text = ((this.Enchants.Any<KeyValuePair<EnchantEnum, EnchantBase>>() && this.DisPlayEnchantPrefix) ? "<color=#CD00FF>附魔</color>-" : "");
			string text2 = string.Concat(new string[]
			{
				"[",
				text,
				"<color=",
				item.Color,
				">",
				item.Name,
				"</color>]\n",
				item.CustomItemDescription.Description
			});
			string text3;
			if (!this.DisPlayEnchant)
			{
				text3 = "";
			}
			else
			{
				text3 = string.Join(" ", this.Enchants.Values.Select<EnchantBase, string>((EnchantBase e) => string.Concat(new string[]
				{
					"<color=",
					e.Color,
					">",
					e.Name,
					e.Level.ToRoman(),
					"</color>"
				})));
			}
			string text4 = text3;
			string text5 = ((text4.Length > 0) ? ("[" + text4 + "]") : "");
			return text2 + "\n%REPLACE%\n" + text5;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00009820 File Offset: 0x00007A20
		public virtual void OnItemUpdate(UpgradingPickupEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = !ev.Pickup.TryGetCustomItem(out customItemBase);
			if (!flag)
			{
				ev.IsAllowed = false;
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000984C File Offset: 0x00007A4C
		public virtual void OnItemUpdate(UpgradingInventoryItemEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = !ev.Item.TryGetCustomItem(out customItemBase) || customItemBase.CustomItemType == CustomItemEnum.Ant粒子发射器;
			if (!flag)
			{
				ev.IsAllowed = false;
				ev.Player.SendMsg(string.Concat(new string[] { "您无法在914升级您的 [<color=", customItemBase.Color, ">", customItemBase.Name, "</color>]！" }), 5.0, true, 5);
			}
		}
	}
}
