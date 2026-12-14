using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Item;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp914;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using LabApi.Events;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using Main.Items.Interface.CustomItem;
using Main.Items.Interface.Enchant;
using Main.Items.Item.SP;
using UnityEngine;

namespace Main.Items
{
	// Token: 0x0200001F RID: 31
	public static class CustomItemManager
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x000071C0 File Offset: 0x000053C0
		public static bool IsCustomItem(this Item item)
		{
			return CustomItemManager._customItemDictionary.ContainsKey(item.Serial);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000071E4 File Offset: 0x000053E4
		public static bool IsCustomItem(this Pickup pickup)
		{
			return CustomItemManager._customItemDictionary.ContainsKey(pickup.Serial);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007208 File Offset: 0x00005408
		public static bool IsANTItem(this Item item)
		{
			CustomItemBase customItemBase;
			return item.TryGetCustomItem(out customItemBase) && customItemBase.IsANTItem();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007230 File Offset: 0x00005430
		public static bool IsANTItem(this Pickup pickup)
		{
			CustomItemBase customItemBase;
			return pickup.TryGetCustomItem(out customItemBase) && customItemBase.IsANTItem();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007258 File Offset: 0x00005458
		public static bool TryGetCustomItem(this Item item, out CustomItemBase customCustomItemBase)
		{
			CustomItemBase customItemBase;
			bool flag = CustomItemManager._customItemDictionary.TryGetValue(item.Serial, out customItemBase);
			bool flag2;
			if (flag)
			{
				customCustomItemBase = customItemBase;
				flag2 = true;
			}
			else
			{
				customCustomItemBase = null;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000728C File Offset: 0x0000548C
		public static bool TryGetCustomItem(this Pickup item, out CustomItemBase customCustomItemBase)
		{
			CustomItemBase customItemBase;
			bool flag = CustomItemManager._customItemDictionary.TryGetValue(item.Serial, out customItemBase);
			bool flag2;
			if (flag)
			{
				customCustomItemBase = customItemBase;
				flag2 = true;
			}
			else
			{
				customCustomItemBase = null;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000072C0 File Offset: 0x000054C0
		public static bool DestroyCustomItem(this Item item)
		{
			CustomItemBase customItemBase;
			bool flag = !item.UnregisterCustomItems(out customItemBase);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				try
				{
					customItemBase.OnDestroy();
					item.Destroy();
					flag2 = true;
				}
				catch (Exception ex)
				{
					Log.Error(string.Format("[CustomItemManager]: Error Removing custom item {0}: {1}", customItemBase.CustomItemType, ex));
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007328 File Offset: 0x00005528
		public static bool DestroyCustomItem(this Pickup pickup)
		{
			CustomItemBase customItemBase;
			bool flag = !pickup.UnregisterCustomItems(out customItemBase);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				try
				{
					customItemBase.OnDestroy();
					pickup.Destroy();
					flag2 = true;
				}
				catch (Exception ex)
				{
					Log.Error(string.Format("[CustomItemManager]: Error Removing custom item {0}: {1}", customItemBase.CustomItemType, ex));
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007390 File Offset: 0x00005590
		public static CustomItemBase AddCustomItem(this Player player, CustomItemEnum customItemEnum)
		{
			CustomItemBase customItemBase;
			try
			{
				Func<CustomItemBase> func;
				customItemBase = ((!CustomItemMap.ItemTypeMap.TryGetValue(customItemEnum, out func)) ? null : func().Give(player));
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error adding custom item {0} to player {1}: {2}", customItemEnum, player.Nickname, ex));
				customItemBase = null;
			}
			return customItemBase;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000073F4 File Offset: 0x000055F4
		public static List<CustomItemBase> AddCustomItem(this Player player, CustomItemEnum customItemEnum, int itemCount)
		{
			Func<CustomItemBase> func;
			bool flag = !CustomItemMap.ItemTypeMap.TryGetValue(customItemEnum, out func);
			List<CustomItemBase> list;
			if (flag)
			{
				list = new List<CustomItemBase>();
			}
			else
			{
				List<CustomItemBase> list2 = new List<CustomItemBase>();
				CustomItemBase customItemBase = func();
				for (int i = 0; i < itemCount; i++)
				{
					try
					{
						list2.Add(customItemBase.Give(player));
					}
					catch (Exception ex)
					{
						Log.Error(string.Format("[CustomItemManager]: Error creating custom item {0} at index {1}: {2}", customItemEnum, i, ex));
					}
				}
				list = list2;
			}
			return list;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00007494 File Offset: 0x00005694
		public static CustomItemBase SpawnCustomItem(Vector3 position, CustomItemEnum customItemEnum)
		{
			CustomItemBase customItemBase;
			try
			{
				Func<CustomItemBase> func;
				customItemBase = ((!CustomItemMap.ItemTypeMap.TryGetValue(customItemEnum, out func)) ? null : func().Spawn(position));
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error spawning custom item {0} at position {1}: {2}", customItemEnum, position, ex));
				customItemBase = null;
			}
			return customItemBase;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000074F8 File Offset: 0x000056F8
		public static CustomItemBase Enchant(this Item item, EnchantBase enchant, string color = "#FFFFFF")
		{
			CustomItemBase customItemBase;
			bool flag = !item.TryGetCustomItem(out customItemBase);
			if (flag)
			{
				EnchantedItem enchantedItem = new EnchantedItem
				{
					Name = item.Type.GetChineseName(),
					Color = color,
					BasicGameItemType = item.Type,
					CustomItemType = CustomItemEnum.None,
					Scale = new Vector3(2f, 2f, 2f)
				};
				item.Scale = enchantedItem.Scale;
				item.RegisterCustomItems(enchantedItem);
				customItemBase = enchantedItem;
				customItemBase.Serial = item.Serial;
			}
			EnchantBase enchantBase;
			bool flag2 = customItemBase.Enchants.TryGetValue(enchant.Type, out enchantBase);
			if (flag2)
			{
				bool flag3 = enchant.Level > enchantBase.Level;
				if (flag3)
				{
					customItemBase.Enchants[enchant.Type] = enchant;
				}
			}
			else
			{
				customItemBase.Enchants.TryAdd(enchant.Type, enchant);
			}
			foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
			{
				EnchantBase value = keyValuePair.Value;
				value.OnEnchantingItem(item, customItemBase);
			}
			return customItemBase;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007640 File Offset: 0x00005840
		public static CustomItemBase Enchant(this Item item, EnchantEnum enchantEnum, int level = 1, string color = "#FFFFFF")
		{
			CustomItemBase customItemBase;
			bool flag = !item.TryGetCustomItem(out customItemBase);
			if (flag)
			{
				EnchantedItem enchantedItem = new EnchantedItem
				{
					Name = item.Type.GetChineseName(),
					Color = color,
					BasicGameItemType = item.Type,
					CustomItemType = CustomItemEnum.None,
					Scale = new Vector3(2f, 2f, 2f)
				};
				item.Scale = enchantedItem.Scale;
				item.RegisterCustomItems(enchantedItem);
				customItemBase = enchantedItem;
				customItemBase.Serial = item.Serial;
			}
			EnchantBase enchantBase = CustomItemMap.CreateEnchant(enchantEnum, level);
			EnchantBase enchantBase2;
			bool flag2 = customItemBase.Enchants.TryGetValue(enchantEnum, out enchantBase2);
			if (flag2)
			{
				bool flag3 = enchantBase.Level > enchantBase2.Level;
				if (flag3)
				{
					customItemBase.Enchants[enchantEnum] = enchantBase;
				}
			}
			else
			{
				customItemBase.Enchants.TryAdd(enchantEnum, enchantBase);
			}
			foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
			{
				EnchantBase value = keyValuePair.Value;
				value.OnEnchantingItem(item, customItemBase);
			}
			return customItemBase;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007784 File Offset: 0x00005984
		public static bool RegisterCustomItems(this Item item, CustomItemBase customCustomItemBase)
		{
			return CustomItemManager._customItemDictionary.TryAdd(item.Serial, customCustomItemBase);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000077A8 File Offset: 0x000059A8
		public static bool RegisterCustomItems(this Pickup pickup, CustomItemBase customCustomItemBase)
		{
			return CustomItemManager._customItemDictionary.TryAdd(pickup.Serial, customCustomItemBase);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000077CC File Offset: 0x000059CC
		public static bool RegisterCustomItems(ushort serial, CustomItemBase customCustomItemBase)
		{
			return CustomItemManager._customItemDictionary.TryAdd(serial, customCustomItemBase);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000077EC File Offset: 0x000059EC
		public static bool UnregisterCustomItems(this Item item, out CustomItemBase oldItem)
		{
			oldItem = CustomItemManager._customItemDictionary[item.Serial];
			CustomItemBase customItemBase;
			return CustomItemManager._customItemDictionary.TryRemove(item.Serial, out customItemBase);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00007824 File Offset: 0x00005A24
		public static bool UnregisterCustomItems(this Pickup pickup, out CustomItemBase oldItem)
		{
			oldItem = CustomItemManager._customItemDictionary[pickup.Serial];
			CustomItemBase customItemBase;
			return CustomItemManager._customItemDictionary.TryRemove(pickup.Serial, out customItemBase);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000785C File Offset: 0x00005A5C
		public static bool UnregisterCustomItems(ushort serial, out CustomItemBase oldItem)
		{
			oldItem = CustomItemManager._customItemDictionary[serial];
			CustomItemBase customItemBase;
			return CustomItemManager._customItemDictionary.TryRemove(serial, out customItemBase);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00007888 File Offset: 0x00005A88
		private static void OnPlayerPickingUpItem(PickingUpItemEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = !ev.Pickup.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					customItemBase.OnPickingUp(ev);
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnPickingUpItem(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerPickingUpItem: {0}", ex));
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000792C File Offset: 0x00005B2C
		private static void OnPlayerDroppingItem(DroppingItemEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				CustomFirearmBase customFirearmBase;
				bool flag;
				if (ev.Item.TryGetCustomItem(out customItemBase))
				{
					customFirearmBase = customItemBase as CustomFirearmBase;
					flag = customFirearmBase == null;
				}
				else
				{
					flag = true;
				}
				bool flag2 = flag;
				if (!flag2)
				{
					customFirearmBase.ChangeCurrentMagazineAmmo(ev.Item);
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerDroppingItem: {0}", ex));
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007998 File Offset: 0x00005B98
		private static void OnPlayerChangingAttachment(ChangingAttachmentsEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				CustomFirearmBase customFirearmBase;
				bool flag;
				if (ev.Item.TryGetCustomItem(out customItemBase))
				{
					customFirearmBase = customItemBase as CustomFirearmBase;
					flag = customFirearmBase == null;
				}
				else
				{
					flag = true;
				}
				bool flag2 = flag;
				if (!flag2)
				{
					customFirearmBase.ChangingAttachment(ev);
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerChangingAttachment: {0}", ex));
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007A00 File Offset: 0x00005C00
		private static void OnPlayerShooting(ShootingEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = !ev.Item.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					CustomFirearmBase customFirearmBase = customItemBase as CustomFirearmBase;
					bool flag2 = customFirearmBase == null;
					if (!flag2)
					{
						customFirearmBase.OnShooting(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnOnPlayerShooting: {0}", ex));
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00007A6C File Offset: 0x00005C6C
		private static void OnPlayerShooting(PlayerShootingWeaponEventArgs ev)
		{
			Item item = Item.Get(ev.FirearmItem.Serial);
			try
			{
				CustomItemBase customItemBase;
				bool flag = !item.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnPlayerShooting(ev);
					}
					CustomFirearmBase customFirearmBase = customItemBase as CustomFirearmBase;
					bool flag2 = customFirearmBase == null;
					if (!flag2)
					{
						customFirearmBase.OnShooting(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnOnPlayerShooting: {0}", ex));
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00007B38 File Offset: 0x00005D38
		private static void OnPlayerShot(ShotEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag;
				if (ev.Item.TryGetCustomItem(out customItemBase))
				{
					CustomFirearmBase customFirearmBase = customItemBase as CustomFirearmBase;
					flag = customFirearmBase == null;
				}
				else
				{
					flag = true;
				}
				bool flag2 = flag;
				if (!flag2)
				{
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnPlayerShot(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerShot: {0}", ex));
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00007BE4 File Offset: 0x00005DE4
		private static void OnPlayerChangingItem(ChangingItemEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = ev.Item == null || !ev.Item.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					customItemBase.OnChangingItem(ev);
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnPlayerChangingItem(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerChangingItem: {0}", ex));
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007C94 File Offset: 0x00005E94
		private static void OnPlayerChangedItem(ChangedItemEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = ev.OldItem == null || !ev.OldItem.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnPlayerChangedItem(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerChangedItem: {0}", ex));
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00007D3C File Offset: 0x00005F3C
		private static void OnItemUpdate(UpgradingPickupEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = !ev.Pickup.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					customItemBase.OnItemUpdate(ev);
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnItemUpdate (UpgradingPickup): {0}", ex));
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00007D94 File Offset: 0x00005F94
		private static void OnItemUpdate(UpgradingInventoryItemEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = !ev.Item.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					customItemBase.OnItemUpdate(ev);
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnItemUpdate (UpgradingInventoryItem): {0}", ex));
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00007DEC File Offset: 0x00005FEC
		private static void OnPlayerDying(DyingEventArgs ev)
		{
			try
			{
				foreach (Item item in ev.ItemsToDrop)
				{
					CustomItemBase customItemBase;
					CustomFirearmBase customFirearmBase;
					bool flag;
					if (item.TryGetCustomItem(out customItemBase))
					{
						customFirearmBase = customItemBase as CustomFirearmBase;
						flag = customFirearmBase == null;
					}
					else
					{
						flag = true;
					}
					bool flag2 = flag;
					if (!flag2)
					{
						customFirearmBase.ChangeCurrentMagazineAmmo(item);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerDying: {0}", ex));
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007E90 File Offset: 0x00006090
		private static void OnItemRemovedFromInventory(ItemRemovedEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = !ev.Item.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnItemRemoveFormPlayerInventory(ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnItemRemovedFromInventory: {0}", ex));
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007F2C File Offset: 0x0000612C
		private static void OnPlayerHurting(HurtingEventArgs ev)
		{
			try
			{
				CustomItemBase customItemBase;
				bool flag = ev.Attacker == null || ev.Attacker.CurrentItem == null || !ev.Attacker.CurrentItem.TryGetCustomItem(out customItemBase);
				if (!flag)
				{
					foreach (KeyValuePair<EnchantEnum, EnchantBase> keyValuePair in customItemBase.Enchants)
					{
						EnchantBase value = keyValuePair.Value;
						value.EffectOnHurtingPlayer(ev.Attacker, ev.Player, ev);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[CustomItemManager]: Error in OnPlayerHurting: {0}", ex));
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007FF8 File Offset: 0x000061F8
		private static void Reset()
		{
			CustomItemManager._customItemDictionary.Clear();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008008 File Offset: 0x00006208
		public static void Register()
		{
			Event<ChangingItemEventArgs> changingItem = Player.ChangingItem;
			CustomEventHandler<ChangingItemEventArgs> customEventHandler;
			if ((customEventHandler = CustomItemManager.<>O.<0>__OnPlayerChangingItem) == null)
			{
				customEventHandler = (CustomItemManager.<>O.<0>__OnPlayerChangingItem = new CustomEventHandler<ChangingItemEventArgs>(CustomItemManager.OnPlayerChangingItem));
			}
			Player.ChangingItem = changingItem + customEventHandler;
			Event<ChangedItemEventArgs> changedItem = Player.ChangedItem;
			CustomEventHandler<ChangedItemEventArgs> customEventHandler2;
			if ((customEventHandler2 = CustomItemManager.<>O.<1>__OnPlayerChangedItem) == null)
			{
				customEventHandler2 = (CustomItemManager.<>O.<1>__OnPlayerChangedItem = new CustomEventHandler<ChangedItemEventArgs>(CustomItemManager.OnPlayerChangedItem));
			}
			Player.ChangedItem = changedItem + customEventHandler2;
			Event<PickingUpItemEventArgs> pickingUpItem = Player.PickingUpItem;
			CustomEventHandler<PickingUpItemEventArgs> customEventHandler3;
			if ((customEventHandler3 = CustomItemManager.<>O.<2>__OnPlayerPickingUpItem) == null)
			{
				customEventHandler3 = (CustomItemManager.<>O.<2>__OnPlayerPickingUpItem = new CustomEventHandler<PickingUpItemEventArgs>(CustomItemManager.OnPlayerPickingUpItem));
			}
			Player.PickingUpItem = pickingUpItem + customEventHandler3;
			Event<DroppingItemEventArgs> droppingItem = Player.DroppingItem;
			CustomEventHandler<DroppingItemEventArgs> customEventHandler4;
			if ((customEventHandler4 = CustomItemManager.<>O.<3>__OnPlayerDroppingItem) == null)
			{
				customEventHandler4 = (CustomItemManager.<>O.<3>__OnPlayerDroppingItem = new CustomEventHandler<DroppingItemEventArgs>(CustomItemManager.OnPlayerDroppingItem));
			}
			Player.DroppingItem = droppingItem + customEventHandler4;
			Event<ChangingAttachmentsEventArgs> changingAttachments = Item.ChangingAttachments;
			CustomEventHandler<ChangingAttachmentsEventArgs> customEventHandler5;
			if ((customEventHandler5 = CustomItemManager.<>O.<4>__OnPlayerChangingAttachment) == null)
			{
				customEventHandler5 = (CustomItemManager.<>O.<4>__OnPlayerChangingAttachment = new CustomEventHandler<ChangingAttachmentsEventArgs>(CustomItemManager.OnPlayerChangingAttachment));
			}
			Item.ChangingAttachments = changingAttachments + customEventHandler5;
			Event<ShootingEventArgs> shooting = Player.Shooting;
			CustomEventHandler<ShootingEventArgs> customEventHandler6;
			if ((customEventHandler6 = CustomItemManager.<>O.<5>__OnPlayerShooting) == null)
			{
				customEventHandler6 = (CustomItemManager.<>O.<5>__OnPlayerShooting = new CustomEventHandler<ShootingEventArgs>(CustomItemManager.OnPlayerShooting));
			}
			Player.Shooting = shooting + customEventHandler6;
			LabEventHandler<PlayerShootingWeaponEventArgs> labEventHandler;
			if ((labEventHandler = CustomItemManager.<>O.<6>__OnPlayerShooting) == null)
			{
				labEventHandler = (CustomItemManager.<>O.<6>__OnPlayerShooting = new LabEventHandler<PlayerShootingWeaponEventArgs>(CustomItemManager.OnPlayerShooting));
			}
			PlayerEvents.ShootingWeapon += labEventHandler;
			Event<ShotEventArgs> shot = Player.Shot;
			CustomEventHandler<ShotEventArgs> customEventHandler7;
			if ((customEventHandler7 = CustomItemManager.<>O.<7>__OnPlayerShot) == null)
			{
				customEventHandler7 = (CustomItemManager.<>O.<7>__OnPlayerShot = new CustomEventHandler<ShotEventArgs>(CustomItemManager.OnPlayerShot));
			}
			Player.Shot = shot + customEventHandler7;
			Event<DyingEventArgs> dying = Player.Dying;
			CustomEventHandler<DyingEventArgs> customEventHandler8;
			if ((customEventHandler8 = CustomItemManager.<>O.<8>__OnPlayerDying) == null)
			{
				customEventHandler8 = (CustomItemManager.<>O.<8>__OnPlayerDying = new CustomEventHandler<DyingEventArgs>(CustomItemManager.OnPlayerDying));
			}
			Player.Dying = dying + customEventHandler8;
			Event<UpgradingPickupEventArgs> upgradingPickup = Scp914.UpgradingPickup;
			CustomEventHandler<UpgradingPickupEventArgs> customEventHandler9;
			if ((customEventHandler9 = CustomItemManager.<>O.<9>__OnItemUpdate) == null)
			{
				customEventHandler9 = (CustomItemManager.<>O.<9>__OnItemUpdate = new CustomEventHandler<UpgradingPickupEventArgs>(CustomItemManager.OnItemUpdate));
			}
			Scp914.UpgradingPickup = upgradingPickup + customEventHandler9;
			Event<UpgradingInventoryItemEventArgs> upgradingInventoryItem = Scp914.UpgradingInventoryItem;
			CustomEventHandler<UpgradingInventoryItemEventArgs> customEventHandler10;
			if ((customEventHandler10 = CustomItemManager.<>O.<10>__OnItemUpdate) == null)
			{
				customEventHandler10 = (CustomItemManager.<>O.<10>__OnItemUpdate = new CustomEventHandler<UpgradingInventoryItemEventArgs>(CustomItemManager.OnItemUpdate));
			}
			Scp914.UpgradingInventoryItem = upgradingInventoryItem + customEventHandler10;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler11;
			if ((customEventHandler11 = CustomItemManager.<>O.<11>__Reset) == null)
			{
				customEventHandler11 = (CustomItemManager.<>O.<11>__Reset = new CustomEventHandler(CustomItemManager.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers + customEventHandler11;
			Event<ItemRemovedEventArgs> itemRemoved = Player.ItemRemoved;
			CustomEventHandler<ItemRemovedEventArgs> customEventHandler12;
			if ((customEventHandler12 = CustomItemManager.<>O.<12>__OnItemRemovedFromInventory) == null)
			{
				customEventHandler12 = (CustomItemManager.<>O.<12>__OnItemRemovedFromInventory = new CustomEventHandler<ItemRemovedEventArgs>(CustomItemManager.OnItemRemovedFromInventory));
			}
			Player.ItemRemoved = itemRemoved + customEventHandler12;
			Event<HurtingEventArgs> hurting = Player.Hurting;
			CustomEventHandler<HurtingEventArgs> customEventHandler13;
			if ((customEventHandler13 = CustomItemManager.<>O.<13>__OnPlayerHurting) == null)
			{
				customEventHandler13 = (CustomItemManager.<>O.<13>__OnPlayerHurting = new CustomEventHandler<HurtingEventArgs>(CustomItemManager.OnPlayerHurting));
			}
			Player.Hurting = hurting + customEventHandler13;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008268 File Offset: 0x00006468
		public static void Unregister()
		{
			Event<ChangingItemEventArgs> changingItem = Player.ChangingItem;
			CustomEventHandler<ChangingItemEventArgs> customEventHandler;
			if ((customEventHandler = CustomItemManager.<>O.<0>__OnPlayerChangingItem) == null)
			{
				customEventHandler = (CustomItemManager.<>O.<0>__OnPlayerChangingItem = new CustomEventHandler<ChangingItemEventArgs>(CustomItemManager.OnPlayerChangingItem));
			}
			Player.ChangingItem = changingItem - customEventHandler;
			Event<ChangedItemEventArgs> changedItem = Player.ChangedItem;
			CustomEventHandler<ChangedItemEventArgs> customEventHandler2;
			if ((customEventHandler2 = CustomItemManager.<>O.<1>__OnPlayerChangedItem) == null)
			{
				customEventHandler2 = (CustomItemManager.<>O.<1>__OnPlayerChangedItem = new CustomEventHandler<ChangedItemEventArgs>(CustomItemManager.OnPlayerChangedItem));
			}
			Player.ChangedItem = changedItem - customEventHandler2;
			Event<PickingUpItemEventArgs> pickingUpItem = Player.PickingUpItem;
			CustomEventHandler<PickingUpItemEventArgs> customEventHandler3;
			if ((customEventHandler3 = CustomItemManager.<>O.<2>__OnPlayerPickingUpItem) == null)
			{
				customEventHandler3 = (CustomItemManager.<>O.<2>__OnPlayerPickingUpItem = new CustomEventHandler<PickingUpItemEventArgs>(CustomItemManager.OnPlayerPickingUpItem));
			}
			Player.PickingUpItem = pickingUpItem - customEventHandler3;
			Event<DroppingItemEventArgs> droppingItem = Player.DroppingItem;
			CustomEventHandler<DroppingItemEventArgs> customEventHandler4;
			if ((customEventHandler4 = CustomItemManager.<>O.<3>__OnPlayerDroppingItem) == null)
			{
				customEventHandler4 = (CustomItemManager.<>O.<3>__OnPlayerDroppingItem = new CustomEventHandler<DroppingItemEventArgs>(CustomItemManager.OnPlayerDroppingItem));
			}
			Player.DroppingItem = droppingItem - customEventHandler4;
			Event<ChangingAttachmentsEventArgs> changingAttachments = Item.ChangingAttachments;
			CustomEventHandler<ChangingAttachmentsEventArgs> customEventHandler5;
			if ((customEventHandler5 = CustomItemManager.<>O.<4>__OnPlayerChangingAttachment) == null)
			{
				customEventHandler5 = (CustomItemManager.<>O.<4>__OnPlayerChangingAttachment = new CustomEventHandler<ChangingAttachmentsEventArgs>(CustomItemManager.OnPlayerChangingAttachment));
			}
			Item.ChangingAttachments = changingAttachments - customEventHandler5;
			Event<ShootingEventArgs> shooting = Player.Shooting;
			CustomEventHandler<ShootingEventArgs> customEventHandler6;
			if ((customEventHandler6 = CustomItemManager.<>O.<5>__OnPlayerShooting) == null)
			{
				customEventHandler6 = (CustomItemManager.<>O.<5>__OnPlayerShooting = new CustomEventHandler<ShootingEventArgs>(CustomItemManager.OnPlayerShooting));
			}
			Player.Shooting = shooting - customEventHandler6;
			LabEventHandler<PlayerShootingWeaponEventArgs> labEventHandler;
			if ((labEventHandler = CustomItemManager.<>O.<6>__OnPlayerShooting) == null)
			{
				labEventHandler = (CustomItemManager.<>O.<6>__OnPlayerShooting = new LabEventHandler<PlayerShootingWeaponEventArgs>(CustomItemManager.OnPlayerShooting));
			}
			PlayerEvents.ShootingWeapon -= labEventHandler;
			Event<ShotEventArgs> shot = Player.Shot;
			CustomEventHandler<ShotEventArgs> customEventHandler7;
			if ((customEventHandler7 = CustomItemManager.<>O.<7>__OnPlayerShot) == null)
			{
				customEventHandler7 = (CustomItemManager.<>O.<7>__OnPlayerShot = new CustomEventHandler<ShotEventArgs>(CustomItemManager.OnPlayerShot));
			}
			Player.Shot = shot - customEventHandler7;
			Event<DyingEventArgs> dying = Player.Dying;
			CustomEventHandler<DyingEventArgs> customEventHandler8;
			if ((customEventHandler8 = CustomItemManager.<>O.<8>__OnPlayerDying) == null)
			{
				customEventHandler8 = (CustomItemManager.<>O.<8>__OnPlayerDying = new CustomEventHandler<DyingEventArgs>(CustomItemManager.OnPlayerDying));
			}
			Player.Dying = dying - customEventHandler8;
			Event<UpgradingPickupEventArgs> upgradingPickup = Scp914.UpgradingPickup;
			CustomEventHandler<UpgradingPickupEventArgs> customEventHandler9;
			if ((customEventHandler9 = CustomItemManager.<>O.<9>__OnItemUpdate) == null)
			{
				customEventHandler9 = (CustomItemManager.<>O.<9>__OnItemUpdate = new CustomEventHandler<UpgradingPickupEventArgs>(CustomItemManager.OnItemUpdate));
			}
			Scp914.UpgradingPickup = upgradingPickup - customEventHandler9;
			Event<UpgradingInventoryItemEventArgs> upgradingInventoryItem = Scp914.UpgradingInventoryItem;
			CustomEventHandler<UpgradingInventoryItemEventArgs> customEventHandler10;
			if ((customEventHandler10 = CustomItemManager.<>O.<10>__OnItemUpdate) == null)
			{
				customEventHandler10 = (CustomItemManager.<>O.<10>__OnItemUpdate = new CustomEventHandler<UpgradingInventoryItemEventArgs>(CustomItemManager.OnItemUpdate));
			}
			Scp914.UpgradingInventoryItem = upgradingInventoryItem - customEventHandler10;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler11;
			if ((customEventHandler11 = CustomItemManager.<>O.<11>__Reset) == null)
			{
				customEventHandler11 = (CustomItemManager.<>O.<11>__Reset = new CustomEventHandler(CustomItemManager.Reset));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler11;
			Event<ItemRemovedEventArgs> itemRemoved = Player.ItemRemoved;
			CustomEventHandler<ItemRemovedEventArgs> customEventHandler12;
			if ((customEventHandler12 = CustomItemManager.<>O.<12>__OnItemRemovedFromInventory) == null)
			{
				customEventHandler12 = (CustomItemManager.<>O.<12>__OnItemRemovedFromInventory = new CustomEventHandler<ItemRemovedEventArgs>(CustomItemManager.OnItemRemovedFromInventory));
			}
			Player.ItemRemoved = itemRemoved - customEventHandler12;
			Event<HurtingEventArgs> hurting = Player.Hurting;
			CustomEventHandler<HurtingEventArgs> customEventHandler13;
			if ((customEventHandler13 = CustomItemManager.<>O.<13>__OnPlayerHurting) == null)
			{
				customEventHandler13 = (CustomItemManager.<>O.<13>__OnPlayerHurting = new CustomEventHandler<HurtingEventArgs>(CustomItemManager.OnPlayerHurting));
			}
			Player.Hurting = hurting - customEventHandler13;
		}

		// Token: 0x04000058 RID: 88
		private static ConcurrentDictionary<ushort, CustomItemBase> _customItemDictionary = new ConcurrentDictionary<ushort, CustomItemBase>();

		// Token: 0x02000081 RID: 129
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001BD RID: 445
			public static CustomEventHandler<ChangingItemEventArgs> <0>__OnPlayerChangingItem;

			// Token: 0x040001BE RID: 446
			public static CustomEventHandler<ChangedItemEventArgs> <1>__OnPlayerChangedItem;

			// Token: 0x040001BF RID: 447
			public static CustomEventHandler<PickingUpItemEventArgs> <2>__OnPlayerPickingUpItem;

			// Token: 0x040001C0 RID: 448
			public static CustomEventHandler<DroppingItemEventArgs> <3>__OnPlayerDroppingItem;

			// Token: 0x040001C1 RID: 449
			public static CustomEventHandler<ChangingAttachmentsEventArgs> <4>__OnPlayerChangingAttachment;

			// Token: 0x040001C2 RID: 450
			public static CustomEventHandler<ShootingEventArgs> <5>__OnPlayerShooting;

			// Token: 0x040001C3 RID: 451
			public static LabEventHandler<PlayerShootingWeaponEventArgs> <6>__OnPlayerShooting;

			// Token: 0x040001C4 RID: 452
			public static CustomEventHandler<ShotEventArgs> <7>__OnPlayerShot;

			// Token: 0x040001C5 RID: 453
			public static CustomEventHandler<DyingEventArgs> <8>__OnPlayerDying;

			// Token: 0x040001C6 RID: 454
			public static CustomEventHandler<UpgradingPickupEventArgs> <9>__OnItemUpdate;

			// Token: 0x040001C7 RID: 455
			public static CustomEventHandler<UpgradingInventoryItemEventArgs> <10>__OnItemUpdate;

			// Token: 0x040001C8 RID: 456
			public static CustomEventHandler <11>__Reset;

			// Token: 0x040001C9 RID: 457
			public static CustomEventHandler<ItemRemovedEventArgs> <12>__OnItemRemovedFromInventory;

			// Token: 0x040001CA RID: 458
			public static CustomEventHandler<HurtingEventArgs> <13>__OnPlayerHurting;
		}
	}
}
