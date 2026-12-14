using System;
using System.ComponentModel;
using Exiled.API.Interfaces;

namespace Main
{
	// Token: 0x02000006 RID: 6
	public sealed class Config : IConfig
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000230F File Offset: 0x0000050F
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002317 File Offset: 0x00000517
		[Description("是否开启本插件")]
		public bool IsEnabled { get; set; } = true;

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002328 File Offset: 0x00000528
		[Description("是否开启本插件的Debug模式")]
		public bool Debug { get; set; } = false;

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002331 File Offset: 0x00000531
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002339 File Offset: 0x00000539
		[Description("是否开启无限子弹")]
		public bool IsEnableInfAmmo { get; set; } = true;

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002342 File Offset: 0x00000542
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000234A File Offset: 0x0000054A
		[Description("可乐单次掉血值（0为无伤）")]
		public float Scp207HurtDamage { get; set; } = 0f;

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002353 File Offset: 0x00000553
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000235B File Offset: 0x0000055B
		[Description("是否开启可乐洗手液不冲突")]
		public bool IsEnableNoConflict { get; set; } = true;

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000236C File Offset: 0x0000056C
		[Description("是否开启SCP-500保留正面效果")]
		public bool IsEnableScp500Save { get; set; } = true;

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002375 File Offset: 0x00000575
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000237D File Offset: 0x0000057D
		[Description("SCP-330是否能拿出粉糖")]
		public bool IsEnablePinkCandy { get; set; } = true;

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002386 File Offset: 0x00000586
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000238E File Offset: 0x0000058E
		[Description("SCP-330能拿出粉糖的概率（0-100）")]
		public float PickUpPinkCandyChance { get; set; } = 5f;

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002397 File Offset: 0x00000597
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000239F File Offset: 0x0000059F
		[Description("大厅提示紧急屏蔽(是则显示,否则不显示)")]
		public bool LobbyHint { get; set; } = true;

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000023A8 File Offset: 0x000005A8
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000023B0 File Offset: 0x000005B0
		[Description("是否开启开局SCP播报")]
		public bool IsRoundBroadCast { get; set; } = true;

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000023B9 File Offset: 0x000005B9
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000023C1 File Offset: 0x000005C1
		[Description("3114是否刷新")]
		public bool Is3114Spawned { get; set; } = true;

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000023CA File Offset: 0x000005CA
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000023D2 File Offset: 0x000005D2
		[Description("是否开启设施封锁")]
		public bool IsLockDown { get; set; } = true;

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000023DB File Offset: 0x000005DB
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000023E3 File Offset: 0x000005E3
		[Description("重收容封锁时间，轻收容封锁后多少秒，单位秒")]
		public float HCZLockDownTime { get; set; } = 420f;

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000023EC File Offset: 0x000005EC
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000023F4 File Offset: 0x000005F4
		[Description("入口区（办公区）封锁时间，轻收容封锁后多少秒，单位秒")]
		public float EZLockDownTime { get; set; } = 840f;

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000023FD File Offset: 0x000005FD
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002405 File Offset: 0x00000605
		[Description("核弹开始时间，轻收容封锁后多少秒，单位秒")]
		public float NukeStartTime { get; set; } = 1200f;
	}
}
