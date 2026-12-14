using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using Main.UI.Entities;
using Main.UI.Enum;
using Main.UI.Helper.Entities;

namespace Main.UI.Helper
{
	// Token: 0x02000013 RID: 19
	public class CommonHelper
	{
		// Token: 0x0600007B RID: 123 RVA: 0x0000513C File Offset: 0x0000333C
		public static List<Guid> SetPlayerRoleHint(Player player, RoleMessage roleMessage)
		{
			List<Entity> list = CommonHelper.GetEntityModel(player, roleMessage).ToList<Entity>();
			foreach (Entity entity in list)
			{
			}
			UiUtility.Add(player, list);
			return list.Select<Entity, Guid>((Entity x) => x.Id).ToList<Guid>();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000051CC File Offset: 0x000033CC
		public static List<Guid> SetItemHint(Player player, ItemMessage itemMessage, double endTime)
		{
			List<Entity> list = CommonHelper.GetEntityModel(player, itemMessage, endTime, PositionEnum.ItemShow).ToList<Entity>();
			foreach (Entity entity in list)
			{
			}
			UiUtility.Remove(player, (Entity x) => x.Position == PositionEnum.ItemShow);
			UiUtility.Add(player, list);
			return list.Select<Entity, Guid>((Entity x) => x.Id).ToList<Guid>();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005284 File Offset: 0x00003484
		public static List<Guid> SetCustomStateHint(Player player, ItemMessage itemMessage, double endTime)
		{
			List<Entity> list = CommonHelper.GetEntityModel(player, itemMessage, endTime, PositionEnum.CustomState).ToList<Entity>();
			foreach (Entity entity in list)
			{
			}
			UiUtility.Remove(player, (Entity x) => x.Position == PositionEnum.CustomState);
			UiUtility.Add(player, list);
			return list.Select<Entity, Guid>((Entity x) => x.Id).ToList<Guid>();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000533C File Offset: 0x0000353C
		private static IEnumerable<Entity> GetEntityModel(Player player, RoleMessage roleMessage)
		{
			Entity entity = new Entity.Builder().SetOwner(player).SetPosition(PositionEnum.PlayerInfo).SetType(ExistType.Neverexpire)
				.SetEndTime(2147483647.0)
				.SetText(roleMessage.RoleName)
				.SetWeight(10)
				.Build();
			Entity entity2 = new Entity.Builder().SetOwner(player).SetPosition(PositionEnum.PlayerInfo).SetType(ExistType.Neverexpire)
				.SetEndTime(2147483647.0)
				.SetText(roleMessage.Desc)
				.SetWeight(9)
				.Build();
			Entity entity3 = new Entity.Builder().SetOwner(player).SetPosition(PositionEnum.PlayerInfo).SetType(ExistType.Neverexpire)
				.SetEndTime(2147483647.0)
				.SetText(roleMessage.SkillsDesc)
				.SetWeight(8)
				.Build();
			return new List<Entity> { entity, entity2, entity3 };
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005424 File Offset: 0x00003624
		private static IEnumerable<Entity> GetEntityModel(Player player, ItemMessage itemMessage, double endTime, PositionEnum position = PositionEnum.ItemShow)
		{
			Entity entity = new Entity.Builder().SetOwner(player).SetPosition(position).SetType(ExistType.Temporary)
				.SetEndTime(endTime)
				.SetText(itemMessage.ItemName)
				.SetWeight(10)
				.Build();
			Entity entity2 = new Entity.Builder().SetOwner(player).SetPosition(position).SetType(ExistType.Temporary)
				.SetEndTime(endTime)
				.SetText(itemMessage.Desc)
				.SetWeight(9)
				.Build();
			Entity entity3 = new Entity.Builder().SetOwner(player).SetPosition(position).SetType(ExistType.Temporary)
				.SetEndTime(endTime)
				.SetText(itemMessage.SecondDesc)
				.SetWeight(8)
				.Build();
			Entity entity4 = new Entity.Builder().SetOwner(player).SetPosition(position).SetType(ExistType.Temporary)
				.SetEndTime(endTime)
				.SetText(itemMessage.ThirdDesc)
				.SetWeight(7)
				.Build();
			return new List<Entity> { entity, entity2, entity3, entity4 };
		}
	}
}
