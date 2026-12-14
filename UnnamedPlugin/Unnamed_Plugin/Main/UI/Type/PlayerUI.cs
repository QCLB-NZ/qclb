using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using Exiled.Events.EventArgs.Player;
using Interactables.Interobjects;
using Main.UI.Data;
using Main.UI.Entities;
using Main.UI.Enum;
using PlayerRoles;
using Scp914;
using UnityEngine;

namespace Main.UI.Type
{
	// Token: 0x02000011 RID: 17
	public class PlayerUI
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00003E94 File Offset: 0x00002094
		public static string Generate(Player player, List<Entity> texts)
		{
			string text;
			try
			{
				List<Entity> list = PlayerUI.CleanExpiredEntities(player, texts);
				StringBuilder stringBuilder = new StringBuilder("<voffset=1em><size=70%><line-height=100%>");
				PlayerUI.AppendTopTeamInfo(stringBuilder, player);
				PlayerUI.AppendChatChannel(stringBuilder, list);
				PlayerUI.AppendItemDisplay(stringBuilder, list);
				stringBuilder.Append("\n\n\n\n\n\n\n\n");
				PlayerUI.AppendPlayerStatus(stringBuilder, player);
				PlayerUI.AppendFactionCounts(stringBuilder);
				PlayerUI.AppendProximityInfo(stringBuilder, player);
				PlayerUI.AppendPlayerFooter(stringBuilder, player);
				PlayerUI.AppendNormalHints(stringBuilder, player, list);
				stringBuilder.Append("</line-height></voffset></size>");
				text = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				Log.Error(string.Format("[UI] PlayerUI.Generate 异常: {0}", ex));
				text = "<voffset=8em><size=70%>UI Error: " + ex.Message + "</voffset></size>";
			}
			return text;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003F54 File Offset: 0x00002154
		private static List<Entity> CleanExpiredEntities(Player player, List<Entity> texts)
		{
			foreach (Entity entity in texts.Where<Entity>((Entity e) => e.Endtime <= DateTime.Now).ToList<Entity>())
			{
				UiUtility.Remove(player, entity.Id);
			}
			return texts.Where<Entity>((Entity e) => e.Endtime > DateTime.Now).ToList<Entity>();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004004 File Offset: 0x00002204
		private static void AppendTopTeamInfo(StringBuilder sb, Player player)
		{
			sb.Append("\n\n<size=18><b>当前观战人数: [").Append(player.CurrentSpectatingPlayers.Count<Player>((Player x) => !x.IsOverwatchEnabled)).Append("]</b></size>\n");
			bool flag = player.Role.Side == null || player.Role.Side == 0;
			bool flag2 = player.Role.Side == 1;
			bool flag3 = player.Role.Side == 2;
			sb.Append("<align=right><b>");
			bool flag4 = flag;
			if (flag4)
			{
				PlayerUI.AppendScpTeamInfo(sb);
			}
			else
			{
				bool flag5 = flag2;
				if (flag5)
				{
					PlayerUI.AppendMtfTeamInfo(sb);
				}
				else
				{
					bool flag6 = flag3;
					if (flag6)
					{
						PlayerUI.AppendChaosTeamInfo(sb);
					}
					else
					{
						PlayerUI.AppendEmptyLines(sb, 7);
					}
				}
			}
			sb.Append("</b></align>\n");
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000040E4 File Offset: 0x000022E4
		private static void AppendScpTeamInfo(StringBuilder sb)
		{
			IReadOnlyCollection<Player> list = Player.List;
			int num = list.Count<Player>((Player p) => p.IsScp && p.Role.Type != 10);
			int num2 = 0;
			List<string> list2 = new List<string>();
			foreach (Player player in list.Where<Player>((Player p) => p.Role.Side == 0))
			{
				RoleTypeId type = player.Role.Type;
				RoleTypeId roleTypeId = type;
				if (roleTypeId != 7)
				{
					if (roleTypeId != 10)
					{
						string text = "<color=#ff6abb>";
						string text2 = "<color=#3affdc>";
						bool flag = !player.IsScp;
						if (flag)
						{
							text2 = "<color=#3affdc>";
						}
						list2.Add(string.Format("<color=#ff0000>{0}</color>   [{1}{2}</color>   {3}{4}</color>]\n", new object[]
						{
							PlayerUI.GetRoleDisplayName(player),
							text,
							(int)player.Health,
							text2,
							(int)player.HumeShield
						}));
					}
					else
					{
						num2++;
					}
				}
				else
				{
					Scp079Role scp079Role;
					bool flag2 = player.Role.Is<Scp079Role>(ref scp079Role);
					if (flag2)
					{
						list2.Insert(0, string.Format("<color=#ff0000>SCP-079</color>   [<color=#4698ff>等级:{0}</color> ", scp079Role.Level) + string.Format("<color=#00D0FF>电量:{0}|{1}</color>\n", Math.Round((double)scp079Role.Energy), scp079Role.MaxEnergy));
					}
				}
			}
			bool flag3 = list2.Any<string>();
			if (flag3)
			{
				sb.Append(string.Format("<b><size=25>————[<color=#ff0000>SCP 阵营信息 目前存活:{0}人</color>]————</size>\n", num));
				int num3 = 1;
				foreach (string text3 in list2.Take<string>(7))
				{
					sb.Append(text3);
					num3++;
				}
				bool flag4 = num2 > 0;
				if (flag4)
				{
					sb.Append(string.Format("<color=#ff0000>现有 SCP-049-2 数量</color>   [<color=#ff6abb>{0}</color>]\n", num2));
					num3++;
				}
				sb.Append("</b>");
				for (int i = num3; i < 9; i++)
				{
					sb.Append('\n');
				}
			}
			else
			{
				PlayerUI.AppendEmptyLines(sb, 10);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004380 File Offset: 0x00002580
		private static void AppendMtfTeamInfo(StringBuilder sb)
		{
			PlayerUI.AppendEmptyLines(sb, 3);
			int num = Player.List.Count<Player>((Player p) => p.IsNTF);
			int num2 = Player.List.Count<Player>((Player p) => p.Role.Type == 6);
			bool flag = num > 0;
			if (flag)
			{
				sb.Append(string.Format("<color=#0000ff>机动特遣队数量</color> [{0}]\n", num));
			}
			bool flag2 = num2 > 0;
			if (flag2)
			{
				sb.Append(string.Format("<color=#f8ff42>科学家数量</color> [{0}]\n", num2));
			}
			int num3 = ((num > 0) ? 1 : 0) + ((num2 > 0) ? 1 : 0);
			PlayerUI.AppendEmptyLines(sb, 4 - num3);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004448 File Offset: 0x00002648
		private static void AppendChaosTeamInfo(StringBuilder sb)
		{
			PlayerUI.AppendEmptyLines(sb, 3);
			int num = Player.List.Count<Player>((Player p) => p.IsCHI);
			int num2 = Player.List.Count<Player>((Player p) => p.Role.Type == 1);
			bool flag = num > 0;
			if (flag)
			{
				sb.Append(string.Format("<color=#007d0c>混沌分裂者数量</color> [{0}]\n", num));
			}
			bool flag2 = num2 > 0;
			if (flag2)
			{
				sb.Append(string.Format("<color=#f8ff42>D级数量</color> [{0}]\n", num2));
			}
			int num3 = ((num > 0) ? 1 : 0) + ((num2 > 0) ? 1 : 0);
			PlayerUI.AppendEmptyLines(sb, 4 - num3);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004510 File Offset: 0x00002710
		private static void AppendEmptyLines(StringBuilder sb, int lines)
		{
			for (int i = 0; i < lines; i++)
			{
				sb.Append('\n');
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004538 File Offset: 0x00002738
		private static void AppendChatChannel(StringBuilder sb, List<Entity> entities)
		{
			List<Entity> list = (from e in entities
				where e.Position == PositionEnum.ChatChannel
				orderby e.Endtime, e.Weight descending
				select e).Take<Entity>(5).ToList<Entity>();
			sb.Append("<align=left><size=25><b>");
			int num = 0;
			foreach (Entity entity in list)
			{
				double totalSeconds = (entity.Endtime - DateTime.Now).TotalSeconds;
				sb.Append(string.Format("[{0:F0}]{1}\n", totalSeconds, entity.Text));
				num++;
			}
			PlayerUI.AppendEmptyLines(sb, 5 - num);
			sb.Append("</b></size></align>");
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004660 File Offset: 0x00002860
		private static void AppendItemDisplay(StringBuilder sb, List<Entity> entities)
		{
			List<Entity> list = (from e in entities
				where e.Position == PositionEnum.ItemShow
				orderby e.Endtime, e.Weight descending
				select e).Take<Entity>(4).ToList<Entity>();
			sb.Append("<align=right><b><size=25>\n");
			int num = 0;
			foreach (Entity entity in list)
			{
				sb.Append(entity.Text).Append('\n');
				num++;
			}
			PlayerUI.AppendEmptyLines(sb, 4 - num);
			sb.Append("</size></b></align>\n");
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004764 File Offset: 0x00002964
		private static void AppendNormalHints(StringBuilder sb, Player player, List<Entity> entities)
		{
			int num = ((player.Role.Side == null || player.Role.Side == null) ? 5 : 7);
			List<Entity> list = (from e in entities
				where e.Position == PositionEnum.NormalHint
				orderby e.Endtime, e.Weight descending
				select e).Distinct<Entity>(new Compare()).ToList<Entity>();
			sb.Append("<size=25>");
			int num2 = 0;
			int num3 = ((list.Count > num) ? (num - 1) : num);
			foreach (Entity entity in list.Take<Entity>(num3))
			{
				int num4 = entity.Text.Count<char>((char c) => c == '\n') + 1;
				string text = (entity.Timer ? string.Format("[{0:F0}]{1}", (entity.Endtime - DateTime.Now).TotalSeconds, entity.Text) : entity.Text);
				sb.Append(text).Append('\n');
				num2 += num4;
				bool flag = num2 >= num;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = list.Count > num && num2 < num;
			if (flag2)
			{
				int num5 = list.Count - num3;
				sb.Append(string.Format("剩余{0}条信息...\n", num5));
				num2++;
			}
			PlayerUI.AppendEmptyLines(sb, num - num2);
			sb.Append("</size>\n\n\n\n\n\n\n\n\n\n");
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004964 File Offset: 0x00002B64
		private static void AppendPlayerStatus(StringBuilder sb, Player player)
		{
			sb.Append("<size=22>");
			TimeSpan elapsedTime = Round.ElapsedTime;
			sb.AppendFormat("<align=center><color=#FFFFFF>{0:D2}:{1:D2}</color></align>\n", (int)elapsedTime.TotalMinutes, elapsedTime.Seconds);
			bool flag = !player.IsAlive;
			if (flag)
			{
				sb.Append("<color=#FF4444>█ 已死亡 █</color>\n");
				SpawnableFaction nextKnownSpawnableFaction = Respawn.NextKnownSpawnableFaction;
				bool flag2 = nextKnownSpawnableFaction > 0;
				if (flag2)
				{
					if (!true)
					{
					}
					string text;
					switch (nextKnownSpawnableFaction)
					{
					case 1:
						text = "<color=#00a8ff>MTF</color>";
						break;
					case 2:
						text = "<color=#00ff00>混沌</color>";
						break;
					case 3:
						text = "<color=#00a8ff>MTF</color>";
						break;
					case 4:
						text = "<color=#00ff00>混沌</color>";
						break;
					default:
						text = "";
						break;
					}
					if (!true)
					{
					}
					string text2 = text;
					sb.AppendFormat("<color=#FFAA00>下一波: {0}</color>\n\n", text2);
				}
				else
				{
					sb.Append("<color=#FFAA00>等待重生中...</color>\n\n");
				}
			}
			else
			{
				bool flag3 = player.CurrentItem != null;
				if (flag3)
				{
					sb.Append("<align=center>");
					sb.AppendFormat("<color=#FFCC00>⌖ 武器: {0}</color>", PlayerUI.GetItemDisplayName(player.CurrentItem.Type));
					sb.Append("</align>\n\n");
				}
			}
			sb.Append("</size>");
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004A9C File Offset: 0x00002C9C
		private static void AppendFactionCounts(StringBuilder sb)
		{
			IReadOnlyCollection<Player> list = Player.List;
			int num = list.Count<Player>((Player x) => x.IsAlive && x.Role.Side == 1);
			int num2 = list.Count<Player>((Player x) => x.IsAlive && x.Role.Side == 2);
			int num3 = list.Count<Player>((Player x) => x.IsAlive && x.IsScp);
			int num4 = list.Count<Player>((Player x) => x.IsAlive && x.Role.Type == 1);
			int num5 = list.Count<Player>((Player x) => x.IsAlive && x.Role.Type == 6);
			sb.Append("<align=right><size=24><b>");
			sb.AppendFormat("<color=#00a8ff>MTF:{0}</color>  ", num);
			sb.AppendFormat("<color=#00ff00>CI:{0}</color>  ", num2);
			sb.AppendFormat("<color=#ff0000>SCP:{0}</color>  ", num3);
			sb.AppendFormat("<color=#ff9a00>CD:{0}</color>  ", num4);
			sb.AppendFormat("<color=#f1c40f>SCI:{0}</color>", num5);
			sb.Append("</b></size></align>\n\n");
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004BE4 File Offset: 0x00002DE4
		private static void AppendProximityInfo(StringBuilder sb, Player player)
		{
			sb.Append("<size=20>");
			Room room = Room.Get(4);
			bool flag = room != null && Vector3.Distance(player.Position, room.Position) < 30f;
			if (flag)
			{
				string text = "?";
				try
				{
					Scp914Controller singleton = Scp914Controller.Singleton;
					bool flag2 = singleton != null;
					if (flag2)
					{
						text = singleton.Network_knobSetting.ToString();
					}
				}
				catch
				{
				}
				sb.AppendFormat("<color=#44AAFF>[SCP-914] 模式: {0}</color>\n", text);
			}
			ValueTuple<RoomType, string>[] array = new ValueTuple<RoomType, string>[]
			{
				new ValueTuple<RoomType, string>(44, "地表"),
				new ValueTuple<RoomType, string>(11, "轻收"),
				new ValueTuple<RoomType, string>(28, "重收")
			};
			foreach (ValueTuple<RoomType, string> valueTuple in array)
			{
				RoomType item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				Room room2 = Room.Get(item);
				bool flag3 = room2 == null || Vector3.Distance(player.Position, room2.Position) > 8f;
				if (!flag3)
				{
					string text3;
					string text2 = (PlayerUI.ElevatorCallers.TryGetValue(item.ToString(), out text3) ? text3 : "-");
					sb.AppendFormat("<color=#44FF44>[{0}电梯] {1}</color>\n", item2, text2);
				}
			}
			sb.Append("</size>");
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004D78 File Offset: 0x00002F78
		private static string MapElevatorGroup(ElevatorChamber chamber)
		{
			string text = chamber.AssignedGroup.ToString();
			bool flag = text.Contains("GateA");
			string text2;
			if (flag)
			{
				text2 = "EzShelter";
			}
			else
			{
				bool flag2 = text.Contains("GateB");
				if (flag2)
				{
					text2 = "Hcz096";
				}
				else
				{
					bool flag3 = text.Contains("LczA") || text.Contains("LczB");
					if (flag3)
					{
						text2 = "Lcz173";
					}
					else
					{
						bool flag4 = text.Contains("Nuke");
						if (flag4)
						{
							text2 = "Hcz096";
						}
						else
						{
							text2 = text;
						}
					}
				}
			}
			return text2;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004E10 File Offset: 0x00003010
		public static void OnElevatorInteract(InteractingElevatorEventArgs ev)
		{
			try
			{
				bool flag = ev.Elevator == null;
				if (!flag)
				{
					string text = PlayerUI.MapElevatorGroup(ev.Elevator);
					Dictionary<string, string> elevatorCallers = PlayerUI.ElevatorCallers;
					string text2 = text;
					Player player = ev.Player;
					elevatorCallers[text2] = ((player != null) ? player.Nickname : null) ?? "?";
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004E7C File Offset: 0x0000307C
		private static void AppendPlayerFooter(StringBuilder sb, Player player)
		{
			string uid = PlayerDataManager.GetUid(player.UserId);
			string roundId = PlayerDataManager.RoundId;
			int level = PlayerDataManager.GetLevel(player.UserId);
			string text = ((level < 0) ? "∞" : level.ToString());
			sb.AppendFormat("<size=22>UID: {0}  |  对局: {1}  |  Lv.{2}</size>\n", uid, roundId, text);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004ECC File Offset: 0x000030CC
		private static string GetRoleDisplayName(Player p)
		{
			bool isScp = p.IsScp;
			string text;
			if (isScp)
			{
				text = p.Role.Type.ToString();
			}
			else
			{
				text = p.Role.Name;
			}
			return text;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004F10 File Offset: 0x00003110
		private static string GetItemDisplayName(ItemType type)
		{
			if (!true)
			{
			}
			string text;
			if (type <= 24)
			{
				if (type == 13)
				{
					text = "COM-15";
					goto IL_0104;
				}
				switch (type)
				{
				case 16:
					text = "MicroHID";
					goto IL_0104;
				case 20:
					text = "E-11 SR";
					goto IL_0104;
				case 21:
					text = "Crossvec";
					goto IL_0104;
				case 23:
					text = "FSP-9";
					goto IL_0104;
				case 24:
					text = "Logicer";
					goto IL_0104;
				}
			}
			else
			{
				if (type == 30)
				{
					text = "COM-18";
					goto IL_0104;
				}
				switch (type)
				{
				case 39:
					text = "Revolver";
					goto IL_0104;
				case 40:
					text = "AK";
					goto IL_0104;
				case 41:
					text = "Shotgun";
					goto IL_0104;
				default:
					switch (type)
					{
					case 48:
						text = "COM-45";
						goto IL_0104;
					case 50:
						text = "Jailbird";
						goto IL_0104;
					case 52:
						text = "FR-MG-0";
						goto IL_0104;
					case 53:
						text = "A7";
						goto IL_0104;
					}
					break;
				}
			}
			text = type.ToString();
			IL_0104:
			if (!true)
			{
			}
			return text;
		}

		// Token: 0x0400001A RID: 26
		private const string HEAD = "<voffset=1em><size=70%><line-height=100%>";

		// Token: 0x0400001B RID: 27
		private const string TAIL = "</line-height></voffset></size>";

		// Token: 0x0400001C RID: 28
		private const int MAX_NORMAL_LINES_SCP = 5;

		// Token: 0x0400001D RID: 29
		private const int MAX_NORMAL_LINES_DEFAULT = 7;

		// Token: 0x0400001E RID: 30
		public static readonly Dictionary<string, string> ElevatorCallers = new Dictionary<string, string>();
	}
}
