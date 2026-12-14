using System;
using Exiled.API.Interfaces;

namespace InfinityPatch
{
	// Token: 0x02000007 RID: 7
	public class IConfig2 : IConfig
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002C78 File Offset: 0x00000E78
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002C8F File Offset: 0x00000E8F
		public bool IsEnabled { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002C98 File Offset: 0x00000E98
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002CAF File Offset: 0x00000EAF
		public bool Debug { get; set; }

		// Token: 0x0600001E RID: 30 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public IConfig2()
		{
			this.IsEnabled = true;
			this.Debug = false;
		}
	}
}
