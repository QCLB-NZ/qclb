using System;

namespace Main.UI.Helper.Entities
{
	// Token: 0x02000014 RID: 20
	public class ItemMessage
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00005538 File Offset: 0x00003738
		private ItemMessage()
		{
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00005542 File Offset: 0x00003742
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000554A File Offset: 0x0000374A
		public string ItemName { get; private set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00005553 File Offset: 0x00003753
		// (set) Token: 0x06000085 RID: 133 RVA: 0x0000555B File Offset: 0x0000375B
		public string Desc { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00005564 File Offset: 0x00003764
		// (set) Token: 0x06000087 RID: 135 RVA: 0x0000556C File Offset: 0x0000376C
		public string SecondDesc { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00005575 File Offset: 0x00003775
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000557D File Offset: 0x0000377D
		public string ThirdDesc { get; private set; }

		// Token: 0x02000066 RID: 102
		public class Builder
		{
			// Token: 0x06000284 RID: 644 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
			public ItemMessage.Builder SetItemName(string itemName)
			{
				this._itemMessage.ItemName = itemName;
				return this;
			}

			// Token: 0x06000285 RID: 645 RVA: 0x0000F918 File Offset: 0x0000DB18
			public ItemMessage.Builder SetDesc(string desc)
			{
				this._itemMessage.Desc = desc;
				return this;
			}

			// Token: 0x06000286 RID: 646 RVA: 0x0000F938 File Offset: 0x0000DB38
			public ItemMessage.Builder SetSecondDesc(string secondDesc)
			{
				this._itemMessage.SecondDesc = secondDesc;
				return this;
			}

			// Token: 0x06000287 RID: 647 RVA: 0x0000F958 File Offset: 0x0000DB58
			public ItemMessage.Builder SetThirdDesc(string thirdDesc)
			{
				this._itemMessage.ThirdDesc = thirdDesc;
				return this;
			}

			// Token: 0x06000288 RID: 648 RVA: 0x0000F978 File Offset: 0x0000DB78
			public ItemMessage Build()
			{
				return this._itemMessage;
			}

			// Token: 0x04000170 RID: 368
			private readonly ItemMessage _itemMessage = new ItemMessage();
		}
	}
}
