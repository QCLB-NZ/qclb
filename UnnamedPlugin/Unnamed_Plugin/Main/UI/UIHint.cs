using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Main.UI.Entities;
using Main.UI.Enum;
using Main.UI.Helper;
using Main.UI.Helper.Entities;

namespace Main.UI
{
	// Token: 0x0200000D RID: 13
	public static class UIHint
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003ABC File Offset: 0x00001CBC
		public static List<Guid> SendMsgRight(string text, Player player, double time = 3.0)
		{
			string[] array = text.Split(new char[] { '\n' });
			ItemMessage itemMessage;
			switch (array.Length)
			{
			case 0:
				itemMessage = new ItemMessage.Builder().SetItemName("").SetDesc("").SetSecondDesc("")
					.SetThirdDesc("")
					.Build();
				break;
			case 1:
				itemMessage = new ItemMessage.Builder().SetItemName(array[0]).SetDesc("").SetSecondDesc("")
					.SetThirdDesc("")
					.Build();
				break;
			case 2:
				itemMessage = new ItemMessage.Builder().SetItemName(array[0]).SetDesc(array[1]).SetSecondDesc("")
					.SetThirdDesc("")
					.Build();
				break;
			case 3:
				itemMessage = new ItemMessage.Builder().SetItemName(array[0]).SetDesc(array[1]).SetSecondDesc(array[2])
					.SetThirdDesc("")
					.Build();
				break;
			default:
				itemMessage = new ItemMessage.Builder().SetItemName(array[0]).SetDesc(array[1]).SetSecondDesc(array[2])
					.SetThirdDesc(array[3])
					.Build();
				break;
			}
			return CommonHelper.SetItemHint(player, itemMessage, time);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003C08 File Offset: 0x00001E08
		public static Guid SendMsg(this Player player, string text, double time = 5.0, bool countdown = true, int weight = 5)
		{
			Guid id;
			using (Entity entity = new Entity.Builder().SetOwner(player).SetPosition(PositionEnum.NormalHint).SetText(text)
				.SetType(ExistType.Temporary)
				.SetWeight(weight)
				.SetEndTime(time)
				.IsTimer(countdown)
				.Build())
			{
				UiUtility.Add(player, entity);
				id = entity.Id;
			}
			return id;
		}
	}
}
