using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.Events.EventArgs.Player;
using LabApi.Events.Arguments.PlayerEvents;
using Main.Items.Interface.CustomItem;
using UnityEngine;

namespace Main.Items.Interface.Enchant
{
	// Token: 0x02000023 RID: 35
	public abstract class EnchantBase
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00008799 File Offset: 0x00006999
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000087A1 File Offset: 0x000069A1
		public EnchantEnum Type { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000087AA File Offset: 0x000069AA
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000087B2 File Offset: 0x000069B2
		public EnchantQualityEnum Quality { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000087BB File Offset: 0x000069BB
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000087C3 File Offset: 0x000069C3
		public string Name { get; set; } = "";

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000087CC File Offset: 0x000069CC
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000087D4 File Offset: 0x000069D4
		public string Color { get; set; } = "#ffffff";

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000087DD File Offset: 0x000069DD
		// (set) Token: 0x06000125 RID: 293 RVA: 0x000087E5 File Offset: 0x000069E5
		public int Level
		{
			get
			{
				return this._level;
			}
			set
			{
				this._level = Mathf.Clamp(value, this.MinLevel, this.MaxLevel);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000087FF File Offset: 0x000069FF
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00008807 File Offset: 0x00006A07
		public int MaxLevel { get; protected set; } = int.MaxValue;

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00008810 File Offset: 0x00006A10
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00008818 File Offset: 0x00006A18
		public int MinLevel { get; protected set; } = int.MinValue;

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00008821 File Offset: 0x00006A21
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00008829 File Offset: 0x00006A29
		public string Description { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00008832 File Offset: 0x00006A32
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000883A File Offset: 0x00006A3A
		public Dictionary<int, float> LevelProbabilities { get; set; } = new Dictionary<int, float>();

		// Token: 0x0600012E RID: 302 RVA: 0x00008843 File Offset: 0x00006A43
		public virtual void OnEnchantingItem(Item item, CustomItemBase customItem)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00008846 File Offset: 0x00006A46
		public virtual void EffectOnHurtingPlayer(Player attacker, Player target, HurtingEventArgs ev = null)
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00008849 File Offset: 0x00006A49
		public virtual void EffectOnPickingUpItem(PickingUpItemEventArgs ev)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000884C File Offset: 0x00006A4C
		public virtual void EffectOnPlayerShooting(PlayerShootingWeaponEventArgs ev)
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000884F File Offset: 0x00006A4F
		public virtual void EffectOnPlayerShot(ShotEventArgs ev)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008852 File Offset: 0x00006A52
		public virtual void EffectOnPlayerChangingItem(ChangingItemEventArgs ev)
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008855 File Offset: 0x00006A55
		public virtual void EffectOnPlayerChangedItem(ChangedItemEventArgs ev)
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00008858 File Offset: 0x00006A58
		public virtual void EffectOnItemRemoveFormPlayerInventory(ItemRemovedEventArgs ev)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000885B File Offset: 0x00006A5B
		public virtual void EffectOnPlayerDroppingItem(DroppingItemEventArgs ev)
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000885E File Offset: 0x00006A5E
		public virtual void EffectOnPlayerDied(DiedEventArgs ev)
		{
		}

		// Token: 0x0400005B RID: 91
		private int _level;
	}
}
