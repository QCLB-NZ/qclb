using System;

namespace Main.UI.Helper.Entities
{
	// Token: 0x02000015 RID: 21
	public class RoleMessage
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00005586 File Offset: 0x00003786
		private RoleMessage()
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00005590 File Offset: 0x00003790
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00005598 File Offset: 0x00003798
		public string RoleName { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000055A1 File Offset: 0x000037A1
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000055A9 File Offset: 0x000037A9
		public string Desc { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000055B2 File Offset: 0x000037B2
		// (set) Token: 0x06000090 RID: 144 RVA: 0x000055BA File Offset: 0x000037BA
		public string SkillsDesc { get; private set; }

		// Token: 0x02000067 RID: 103
		public class Builder
		{
			// Token: 0x0600028A RID: 650 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
			public RoleMessage.Builder SetRoleName(string roleName)
			{
				this._roleMessage.RoleName = roleName;
				return this;
			}

			// Token: 0x0600028B RID: 651 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
			public RoleMessage.Builder SetDesc(string desc)
			{
				this._roleMessage.Desc = desc;
				return this;
			}

			// Token: 0x0600028C RID: 652 RVA: 0x0000F9E4 File Offset: 0x0000DBE4
			public RoleMessage.Builder SetSkillsDesc(string skillsDesc)
			{
				this._roleMessage.SkillsDesc = skillsDesc;
				return this;
			}

			// Token: 0x0600028D RID: 653 RVA: 0x0000FA04 File Offset: 0x0000DC04
			public RoleMessage Build()
			{
				return this._roleMessage;
			}

			// Token: 0x04000171 RID: 369
			private readonly RoleMessage _roleMessage = new RoleMessage();
		}
	}
}
