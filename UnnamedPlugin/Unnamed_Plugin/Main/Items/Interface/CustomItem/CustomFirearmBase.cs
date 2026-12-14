using System;
using System.Collections.Generic;
using System.Linq;
using CameraShaking;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Structs;
using Exiled.Events.EventArgs.Item;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items.Firearms;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Events.Arguments.PlayerEvents;
using UnityEngine;

namespace Main.Items.Interface.CustomItem
{
	// Token: 0x02000027 RID: 39
	public abstract class CustomFirearmBase : CustomItemBase
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00008900 File Offset: 0x00006B00
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00008908 File Offset: 0x00006B08
		public float Damage { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00008911 File Offset: 0x00006B11
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00008919 File Offset: 0x00006B19
		public int BarrelMagazineAmmo { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00008922 File Offset: 0x00006B22
		// (set) Token: 0x0600013F RID: 319 RVA: 0x0000892A File Offset: 0x00006B2A
		public int MagazineAmmo { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00008933 File Offset: 0x00006B33
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000893B File Offset: 0x00006B3B
		public int MaxBarrelMagazineAmmo { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00008944 File Offset: 0x00006B44
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0000894C File Offset: 0x00006B4C
		public int MaxMagazineAmmo { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00008955 File Offset: 0x00006B55
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0000895D File Offset: 0x00006B5D
		public float DamageFalloffDistance { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00008966 File Offset: 0x00006B66
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0000896E File Offset: 0x00006B6E
		public float Inaccuracy { get; set; } = -1f;

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00008977 File Offset: 0x00006B77
		// (set) Token: 0x06000149 RID: 329 RVA: 0x0000897F File Offset: 0x00006B7F
		public float Penetration { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00008988 File Offset: 0x00006B88
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00008990 File Offset: 0x00006B90
		public int AmmoDrain { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00008999 File Offset: 0x00006B99
		// (set) Token: 0x0600014D RID: 333 RVA: 0x000089A1 File Offset: 0x00006BA1
		public int CurrentMagazineAmmo { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000089AA File Offset: 0x00006BAA
		// (set) Token: 0x0600014F RID: 335 RVA: 0x000089B2 File Offset: 0x00006BB2
		public bool IsCock { get; set; } = false;

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000089BB File Offset: 0x00006BBB
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000089C3 File Offset: 0x00006BC3
		public uint AttachmentsCode { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000089CC File Offset: 0x00006BCC
		// (set) Token: 0x06000153 RID: 339 RVA: 0x000089D4 File Offset: 0x00006BD4
		public RecoilSettings Recoil { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000089DD File Offset: 0x00006BDD
		// (set) Token: 0x06000155 RID: 341 RVA: 0x000089E5 File Offset: 0x00006BE5
		public List<AttachmentName> RejectAttachment { get; set; }

		// Token: 0x06000156 RID: 342 RVA: 0x000089F0 File Offset: 0x00006BF0
		public override CustomItemBase Give(Player player)
		{
			Firearm firearm = this.InitializeFirearmItem(player);
			firearm.RegisterCustomItems(this);
			return this;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008A14 File Offset: 0x00006C14
		public override CustomItemBase Spawn(Vector3 pos)
		{
			Pickup pickup = this.InitializeFirearmPickUp(pos);
			pickup.RegisterCustomItems(this);
			return this;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00008A38 File Offset: 0x00006C38
		public Firearm InitializeFirearmItem(Player player)
		{
			Firearm firearm = player.AddItem(base.BasicGameItemType).As<Firearm>();
			bool flag = this.Damage > 0f;
			if (flag)
			{
				firearm.Damage = this.Damage;
			}
			bool flag2 = this.BarrelMagazineAmmo > 0;
			if (flag2)
			{
				firearm.BarrelMagazine.Ammo = this.BarrelMagazineAmmo;
			}
			bool flag3 = this.MaxBarrelMagazineAmmo > 0;
			if (flag3)
			{
				firearm.BarrelMagazine.MaxAmmo = this.MaxBarrelMagazineAmmo;
			}
			bool flag4 = this.MagazineAmmo > 0;
			if (flag4)
			{
				firearm.MagazineAmmo = this.MagazineAmmo;
			}
			bool flag5 = this.MaxMagazineAmmo > 0;
			if (flag5)
			{
				firearm.MaxMagazineAmmo = this.MaxMagazineAmmo;
			}
			bool flag6 = this.DamageFalloffDistance > 0f;
			if (flag6)
			{
				firearm.DamageFalloffDistance = this.DamageFalloffDistance;
			}
			bool flag7 = this.Inaccuracy >= 0f;
			if (flag7)
			{
				firearm.Inaccuracy = this.Inaccuracy;
			}
			bool flag8 = this.Penetration > 0f;
			if (flag8)
			{
				firearm.Penetration = this.Penetration;
			}
			bool flag9 = this.AmmoDrain > 0;
			if (flag9)
			{
				firearm.AmmoDrain = this.AmmoDrain;
			}
			bool isCock = this.IsCock;
			if (isCock)
			{
				firearm.BarrelMagazine.IsCocked = this.IsCock;
			}
			bool flag10 = this.AttachmentsCode > 0U;
			if (flag10)
			{
				firearm.ClearAttachments();
				Firearm @base = firearm.Base;
				AttachmentsUtils.ApplyAttachmentsCode(@base, this.AttachmentsCode, false);
			}
			bool flag11 = this.Recoil.AnimationTime != 0f || this.Recoil.FovKick != 0f || this.Recoil.SideKick != 0f || this.Recoil.ZAxis != 0f || this.Recoil.UpKick != 0f;
			if (flag11)
			{
				firearm.Recoil = this.Recoil;
			}
			firearm.Scale = base.Scale;
			base.Serial = firearm.Serial;
			return firearm;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00008C4C File Offset: 0x00006E4C
		public Firearm InitializeFirearmItem(Firearm firearm)
		{
			bool flag = this.Damage > 0f;
			if (flag)
			{
				firearm.Damage = this.Damage;
			}
			bool flag2 = this.BarrelMagazineAmmo > 0;
			if (flag2)
			{
				firearm.BarrelMagazine.Ammo = this.BarrelMagazineAmmo;
			}
			bool flag3 = this.MaxBarrelMagazineAmmo > 0;
			if (flag3)
			{
				firearm.BarrelMagazine.MaxAmmo = this.MaxBarrelMagazineAmmo;
			}
			bool flag4 = this.MagazineAmmo > 0;
			if (flag4)
			{
				firearm.MagazineAmmo = this.MagazineAmmo;
			}
			bool flag5 = this.MaxMagazineAmmo > 0;
			if (flag5)
			{
				firearm.MaxMagazineAmmo = this.MaxMagazineAmmo;
			}
			bool flag6 = this.DamageFalloffDistance > 0f;
			if (flag6)
			{
				firearm.DamageFalloffDistance = this.DamageFalloffDistance;
			}
			bool flag7 = this.Inaccuracy >= 0f;
			if (flag7)
			{
				firearm.Inaccuracy = this.Inaccuracy;
			}
			bool flag8 = this.Penetration > 0f;
			if (flag8)
			{
				firearm.Penetration = this.Penetration;
			}
			bool flag9 = this.AmmoDrain > 0;
			if (flag9)
			{
				firearm.AmmoDrain = this.AmmoDrain;
			}
			bool isCock = this.IsCock;
			if (isCock)
			{
				firearm.BarrelMagazine.IsCocked = this.IsCock;
			}
			bool flag10 = this.AttachmentsCode > 0U;
			if (flag10)
			{
				firearm.ClearAttachments();
				Firearm @base = firearm.Base;
				AttachmentsUtils.ApplyAttachmentsCode(@base, this.AttachmentsCode, false);
			}
			bool flag11 = this.Recoil.AnimationTime != 0f || this.Recoil.FovKick != 0f || this.Recoil.SideKick != 0f || this.Recoil.ZAxis != 0f || this.Recoil.UpKick != 0f;
			if (flag11)
			{
				firearm.Recoil = this.Recoil;
			}
			firearm.Scale = base.Scale;
			base.Serial = firearm.Serial;
			return firearm;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00008E4C File Offset: 0x0000704C
		public Pickup InitializeFirearmPickUp(Vector3 pos)
		{
			FirearmPickup firearmPickup = Pickup.CreateAndSpawn(base.BasicGameItemType, pos, null, null).As<FirearmPickup>();
			bool flag = this.AmmoDrain > 0;
			if (flag)
			{
				firearmPickup.AmmoDrain = this.AmmoDrain;
			}
			bool flag2 = this.MagazineAmmo > 0;
			if (flag2)
			{
				firearmPickup.Ammo = this.MagazineAmmo;
			}
			bool flag3 = this.MaxMagazineAmmo > 0;
			if (flag3)
			{
				firearmPickup.MaxAmmo = this.MaxMagazineAmmo;
			}
			bool flag4 = this.AmmoDrain > 0;
			if (flag4)
			{
				firearmPickup.AmmoDrain = this.AmmoDrain;
			}
			firearmPickup.Scale = base.Scale;
			base.Serial = firearmPickup.Serial;
			return firearmPickup;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00008F04 File Offset: 0x00007104
		public Pickup InitializeFirearmPickUp(FirearmPickup pickUp)
		{
			bool flag = this.AmmoDrain > 0;
			if (flag)
			{
				pickUp.AmmoDrain = this.AmmoDrain;
			}
			bool flag2 = this.MagazineAmmo > 0;
			if (flag2)
			{
				pickUp.Ammo = this.MagazineAmmo;
			}
			bool flag3 = this.MaxMagazineAmmo > 0;
			if (flag3)
			{
				pickUp.MaxAmmo = this.MaxMagazineAmmo;
			}
			bool flag4 = this.AmmoDrain > 0;
			if (flag4)
			{
				pickUp.AmmoDrain = this.AmmoDrain;
			}
			pickUp.Scale = base.Scale;
			base.Serial = pickUp.Serial;
			return pickUp;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00008F9C File Offset: 0x0000719C
		public Item PickUpItem(Player player, FirearmPickup pickup)
		{
			Firearm firearm = player.AddItem(pickup, 2).As<Firearm>();
			firearm.ClearAttachments();
			Firearm @base = firearm.Base;
			AttachmentsUtils.ApplyAttachmentsCode(@base, (this.AttachmentsCode > 0U) ? this.AttachmentsCode : pickup.Attachments, false);
			firearm.Scale = base.Scale;
			firearm.AmmoDrain = pickup.AmmoDrain;
			firearm.MagazineAmmo = this.CurrentMagazineAmmo;
			pickup.Destroy();
			bool flag = this.MaxBarrelMagazineAmmo > 0;
			if (flag)
			{
				firearm.BarrelMagazine.MaxAmmo = this.MaxBarrelMagazineAmmo;
			}
			bool flag2 = this.MaxMagazineAmmo > 0;
			if (flag2)
			{
				firearm.MaxMagazineAmmo = this.MaxMagazineAmmo;
			}
			return firearm;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00009054 File Offset: 0x00007254
		public override void OnPickingUp(PickingUpItemEventArgs ev)
		{
			CustomItemBase customItemBase;
			CustomFirearmBase customFirearmBase;
			FirearmPickup firearmPickup;
			bool flag;
			if (ev.Pickup.TryGetCustomItem(out customItemBase))
			{
				customFirearmBase = customItemBase as CustomFirearmBase;
				if (customFirearmBase != null)
				{
					firearmPickup = ev.Pickup as FirearmPickup;
					flag = firearmPickup == null;
					goto IL_0030;
				}
			}
			flag = true;
			IL_0030:
			bool flag2 = flag;
			if (!flag2)
			{
				ev.IsAllowed = false;
				customFirearmBase.PickUpItem(ev.Player, firearmPickup);
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000090B0 File Offset: 0x000072B0
		public virtual void ChangeCurrentMagazineAmmo(Item item)
		{
			CustomItemBase customItemBase;
			CustomFirearmBase customFirearmBase;
			Firearm firearm;
			bool flag;
			if (item.TryGetCustomItem(out customItemBase))
			{
				customFirearmBase = customItemBase as CustomFirearmBase;
				if (customFirearmBase != null)
				{
					firearm = item as Firearm;
					flag = firearm == null;
					goto IL_0026;
				}
			}
			flag = true;
			IL_0026:
			bool flag2 = flag;
			if (!flag2)
			{
				customFirearmBase.CurrentMagazineAmmo = firearm.MagazineAmmo;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000090F8 File Offset: 0x000072F8
		public virtual void ChangingAttachment(ChangingAttachmentsEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.Player.CurrentItem == null || !ev.Player.CurrentItem.TryGetCustomItem(out customItemBase) || !(customItemBase is CustomFirearmBase) || ev.NewAttachmentIdentifiers.All<AttachmentIdentifier>((AttachmentIdentifier x) => !this.RejectAttachment.Contains(x.Name));
			if (!flag)
			{
				ev.IsAllowed = false;
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000915C File Offset: 0x0000735C
		public virtual void OnShooting(ShootingEventArgs ev)
		{
			CustomItemBase customItemBase;
			bool flag = ev.Player.CurrentItem == null || !ev.Player.CurrentItem.TryGetCustomItem(out customItemBase) || !(customItemBase is CustomFirearmBase) || ev.Firearm.AttachmentIdentifiers.All<AttachmentIdentifier>((AttachmentIdentifier x) => !this.RejectAttachment.Contains(x.Name));
			if (!flag)
			{
				ev.IsAllowed = false;
				ev.Firearm.BarrelAmmo = 0;
				foreach (AttachmentIdentifier attachmentIdentifier in ev.Firearm.AttachmentIdentifiers.Where<AttachmentIdentifier>((AttachmentIdentifier x) => this.RejectAttachment.Contains(x.Name)))
				{
					ev.Firearm.RemoveAttachment(attachmentIdentifier);
				}
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000922C File Offset: 0x0000742C
		public virtual void OnShooting(PlayerShootingWeaponEventArgs ev)
		{
			Player player = Player.Get(ev.Player.UserId);
			Firearm firearm = Item.Get(ev.FirearmItem.Serial).As<Firearm>();
			CustomItemBase customItemBase;
			bool flag = player.CurrentItem == null || !player.CurrentItem.TryGetCustomItem(out customItemBase) || !(customItemBase is CustomFirearmBase) || firearm.AttachmentIdentifiers.All<AttachmentIdentifier>((AttachmentIdentifier x) => !this.RejectAttachment.Contains(x.Name));
			if (!flag)
			{
				ev.IsAllowed = false;
				firearm.BarrelAmmo = 0;
				foreach (AttachmentIdentifier attachmentIdentifier in firearm.AttachmentIdentifiers.Where<AttachmentIdentifier>((AttachmentIdentifier x) => this.RejectAttachment.Contains(x.Name)))
				{
					firearm.RemoveAttachment(attachmentIdentifier);
				}
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000930C File Offset: 0x0000750C
		protected CustomFirearmBase()
		{
			RecoilSettings recoilSettings = default(RecoilSettings);
			recoilSettings.AnimationTime = 0f;
			recoilSettings.FovKick = 0f;
			recoilSettings.SideKick = 0f;
			recoilSettings.ZAxis = 0f;
			recoilSettings.UpKick = 0f;
			this.Recoil = recoilSettings;
			this.RejectAttachment = new List<AttachmentName>();
			base..ctor();
		}
	}
}
