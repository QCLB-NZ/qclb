using System;
using System.Runtime.CompilerServices;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features.Items;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;

namespace Main.Function
{
	// Token: 0x0200004A RID: 74
	public class InfAmmo
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
		private static void OnPickupAdded(PickupAddedEventArgs ev)
		{
			bool flag = ItemExtensions.IsAmmo(ev.Pickup.Type);
			if (flag)
			{
				ev.Pickup.Destroy();
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
		private static void OnReloading(ReloadingWeaponEventArgs ev)
		{
			Firearm firearm = ev.Item as Firearm;
			bool flag = firearm == null || firearm.Type == 47 || firearm.Type == 50;
			if (!flag)
			{
				int num = ev.Firearm.MaxMagazineAmmo + ev.Firearm.MaxBarrelAmmo;
				AmmoType ammoType = ev.Firearm.AmmoType;
				bool flag2 = (int)ev.Player.GetAmmo(ammoType) < num;
				if (flag2)
				{
					ev.Player.SetAmmo(ammoType, (ushort)num);
				}
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000C664 File Offset: 0x0000A864
		private static void OnChangingItem(ChangingItemEventArgs ev)
		{
			Firearm firearm = ev.Item as Firearm;
			bool flag = firearm == null || firearm.Type == 47 || firearm.Type == 50;
			if (!flag)
			{
				int num = firearm.MaxMagazineAmmo + firearm.MaxBarrelAmmo;
				AmmoType ammoType = firearm.AmmoType;
				bool flag2 = (int)ev.Player.GetAmmo(ammoType) < num;
				if (flag2)
				{
					ev.Player.SetAmmo(ammoType, (ushort)num);
				}
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		private static void OnShot(ShotEventArgs ev)
		{
			Firearm firearm = ev.Item as Firearm;
			bool flag = firearm == null || firearm.Type == 47 || firearm.Type == 50;
			if (!flag)
			{
				int num = ev.Firearm.MaxMagazineAmmo + ev.Firearm.MaxBarrelAmmo;
				AmmoType ammoType = ev.Firearm.AmmoType;
				bool flag2 = (int)ev.Player.GetAmmo(ammoType) < num;
				if (flag2)
				{
					ev.Player.SetAmmo(ammoType, (ushort)num);
				}
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000C75C File Offset: 0x0000A95C
		public static void Register()
		{
			bool flag = !InfAmmo.IsEnabled;
			if (!flag)
			{
				Event<ShotEventArgs> shot = Player.Shot;
				CustomEventHandler<ShotEventArgs> customEventHandler;
				if ((customEventHandler = InfAmmo.<>O.<0>__OnShot) == null)
				{
					customEventHandler = (InfAmmo.<>O.<0>__OnShot = new CustomEventHandler<ShotEventArgs>(InfAmmo.OnShot));
				}
				Player.Shot = shot + customEventHandler;
				Event<ReloadingWeaponEventArgs> reloadingWeapon = Player.ReloadingWeapon;
				CustomEventHandler<ReloadingWeaponEventArgs> customEventHandler2;
				if ((customEventHandler2 = InfAmmo.<>O.<1>__OnReloading) == null)
				{
					customEventHandler2 = (InfAmmo.<>O.<1>__OnReloading = new CustomEventHandler<ReloadingWeaponEventArgs>(InfAmmo.OnReloading));
				}
				Player.ReloadingWeapon = reloadingWeapon + customEventHandler2;
				Event<ChangingItemEventArgs> changingItem = Player.ChangingItem;
				CustomEventHandler<ChangingItemEventArgs> customEventHandler3;
				if ((customEventHandler3 = InfAmmo.<>O.<2>__OnChangingItem) == null)
				{
					customEventHandler3 = (InfAmmo.<>O.<2>__OnChangingItem = new CustomEventHandler<ChangingItemEventArgs>(InfAmmo.OnChangingItem));
				}
				Player.ChangingItem = changingItem + customEventHandler3;
				Event<PickupAddedEventArgs> pickupAdded = Map.PickupAdded;
				CustomEventHandler<PickupAddedEventArgs> customEventHandler4;
				if ((customEventHandler4 = InfAmmo.<>O.<3>__OnPickupAdded) == null)
				{
					customEventHandler4 = (InfAmmo.<>O.<3>__OnPickupAdded = new CustomEventHandler<PickupAddedEventArgs>(InfAmmo.OnPickupAdded));
				}
				Map.PickupAdded = pickupAdded + customEventHandler4;
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000C828 File Offset: 0x0000AA28
		public static void Unregister()
		{
			Event<ShotEventArgs> shot = Player.Shot;
			CustomEventHandler<ShotEventArgs> customEventHandler;
			if ((customEventHandler = InfAmmo.<>O.<0>__OnShot) == null)
			{
				customEventHandler = (InfAmmo.<>O.<0>__OnShot = new CustomEventHandler<ShotEventArgs>(InfAmmo.OnShot));
			}
			Player.Shot = shot - customEventHandler;
			Event<ReloadingWeaponEventArgs> reloadingWeapon = Player.ReloadingWeapon;
			CustomEventHandler<ReloadingWeaponEventArgs> customEventHandler2;
			if ((customEventHandler2 = InfAmmo.<>O.<1>__OnReloading) == null)
			{
				customEventHandler2 = (InfAmmo.<>O.<1>__OnReloading = new CustomEventHandler<ReloadingWeaponEventArgs>(InfAmmo.OnReloading));
			}
			Player.ReloadingWeapon = reloadingWeapon - customEventHandler2;
			Event<ChangingItemEventArgs> changingItem = Player.ChangingItem;
			CustomEventHandler<ChangingItemEventArgs> customEventHandler3;
			if ((customEventHandler3 = InfAmmo.<>O.<2>__OnChangingItem) == null)
			{
				customEventHandler3 = (InfAmmo.<>O.<2>__OnChangingItem = new CustomEventHandler<ChangingItemEventArgs>(InfAmmo.OnChangingItem));
			}
			Player.ChangingItem = changingItem - customEventHandler3;
			Event<PickupAddedEventArgs> pickupAdded = Map.PickupAdded;
			CustomEventHandler<PickupAddedEventArgs> customEventHandler4;
			if ((customEventHandler4 = InfAmmo.<>O.<3>__OnPickupAdded) == null)
			{
				customEventHandler4 = (InfAmmo.<>O.<3>__OnPickupAdded = new CustomEventHandler<PickupAddedEventArgs>(InfAmmo.OnPickupAdded));
			}
			Map.PickupAdded = pickupAdded - customEventHandler4;
		}

		// Token: 0x040000F5 RID: 245
		private static readonly bool IsEnabled = MainPlugin.PluginConfig.IsEnableInfAmmo;

		// Token: 0x0200008B RID: 139
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001F6 RID: 502
			public static CustomEventHandler<ShotEventArgs> <0>__OnShot;

			// Token: 0x040001F7 RID: 503
			public static CustomEventHandler<ReloadingWeaponEventArgs> <1>__OnReloading;

			// Token: 0x040001F8 RID: 504
			public static CustomEventHandler<ChangingItemEventArgs> <2>__OnChangingItem;

			// Token: 0x040001F9 RID: 505
			public static CustomEventHandler<PickupAddedEventArgs> <3>__OnPickupAdded;
		}
	}
}
