using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Main.UI.Component;
using Main.UI.Entities;
using Main.UI.Enum;
using Main.UI.Type;
using UnityEngine;

namespace Main.UI
{
	// Token: 0x0200000F RID: 15
	public class UiUtility
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00003C7C File Offset: 0x00001E7C
		public static bool AddComponent(Player target)
		{
			Component component;
			bool flag = target.GameObject.TryGetComponent<Component>(ref component);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				target.GameObject.AddComponent<Component>().Player = target;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public static bool RemoveComponent(Player target)
		{
			Component component;
			bool flag = target.GameObject.TryGetComponent<Component>(ref component);
			bool flag2;
			if (flag)
			{
				Object.Destroy(component);
				flag2 = true;
			}
			else
			{
				target.GameObject.AddComponent<Component>().Player = target;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003CFC File Offset: 0x00001EFC
		public static void Add(Player player, Entity entity)
		{
			Component component;
			bool flag = player.GameObject.TryGetComponent<Component>(ref component);
			if (flag)
			{
				component.Add(entity);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003D28 File Offset: 0x00001F28
		public static void Add(Player player, ICollection<Entity> entities)
		{
			Component component;
			bool flag = player.GameObject.TryGetComponent<Component>(ref component);
			if (flag)
			{
				component.Add(entities);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003D54 File Offset: 0x00001F54
		public static void Remove(Player player, Guid entityId)
		{
			Component component;
			bool flag = player.GameObject.TryGetComponent<Component>(ref component);
			if (flag)
			{
				component.Del(entityId);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003D80 File Offset: 0x00001F80
		public static void Remove(Player player, Predicate<Entity> match)
		{
			bool flag = player == null || player.ReferenceHub == null || player.GameObject == null;
			if (!flag)
			{
				Component component;
				bool flag2 = player.GameObject.TryGetComponent<Component>(ref component);
				if (flag2)
				{
					component.Del(match);
				}
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003DD4 File Offset: 0x00001FD4
		public static void ClearAll(Player player)
		{
			Component component;
			bool flag = player.GameObject.TryGetComponent<Component>(ref component);
			if (flag)
			{
				component.ClearAll();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003DFC File Offset: 0x00001FFC
		public static void ClearByPosition(Player player, PositionEnum position)
		{
			Component component;
			bool flag = player.GameObject.TryGetComponent<Component>(ref component);
			if (flag)
			{
				component.ClearByPosition(position);
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003E28 File Offset: 0x00002028
		public static string GenerateRichText(Player player, List<Entity> texts)
		{
			return PlayerUI.Generate(player, texts);
		}
	}
}
