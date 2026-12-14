using System;
using System.Linq;
using CommandSystem;
using Exiled.API.Features;
using Main.UI.Entities;
using Main.UI.Enum;

namespace Main.UI.Commands
{
	// Token: 0x0200001B RID: 27
	[CommandHandler(typeof(ClientCommandHandler))]
	public class AllChat : ICommand
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00005C84 File Offset: 0x00003E84
		public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
		{
			Player player = Player.Get(sender);
			bool flag = player != null;
			bool flag3;
			if (flag)
			{
				string text = arguments.Aggregate("", (string current, string partStr) => current + partStr + " ");
				bool flag2 = text.Length >= 20;
				if (flag2)
				{
					response = "禁止使用过长文本!";
					flag3 = false;
				}
				else
				{
					string text2 = "white";
					switch (player.Role.Team)
					{
					case 0:
						text2 = "red";
						break;
					case 1:
						text2 = "blue";
						break;
					case 2:
						text2 = "#006400";
						break;
					case 3:
						text2 = "yellow";
						break;
					case 4:
						text2 = "orange";
						break;
					}
					foreach (Player player2 in Player.List)
					{
						UiUtility.Add(player2, new Entity.Builder().SetOwner(player2).SetPosition(PositionEnum.ChatChannel).IsTimer(true)
							.SetEndTime(8.0)
							.SetText(string.Concat(new string[]
							{
								"[<color=",
								text2,
								">全体</color>][",
								string.IsNullOrEmpty(player.CustomInfo) ? player.Role.Type.ToString() : player.CustomInfo,
								"][",
								player.Nickname,
								"]:<noparse>",
								text,
								"</noparse>"
							}))
							.Build());
					}
					Log.Info(string.Format("[全体聊天] [{0}] {1} ({2}): {3}", new object[]
					{
						player.Role.Type,
						player.Nickname,
						player.UserId,
						text
					}));
					ServerConsole.AddLog(string.Format("[全体聊天] [{0}] {1} ({2}): {3}", new object[]
					{
						player.Role.Type,
						player.Nickname,
						player.UserId,
						text
					}), ConsoleColor.Cyan, false);
					string text3 = string.Format("[全体聊天] [{0}] {1}: {2}", player.Role.Type, player.Nickname, text);
					foreach (Player player3 in Player.List)
					{
						player3.SendConsoleMessage(text3, "cyan");
					}
					response = "发送成功";
					flag3 = true;
				}
			}
			else
			{
				response = "发送失败，未知错误";
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005F5C File Offset: 0x0000415C
		public string Command
		{
			get
			{
				return "unn_all";
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00005F63 File Offset: 0x00004163
		public string[] Aliases
		{
			get
			{
				return new string[] { "ub" };
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005F73 File Offset: 0x00004173
		public string Description
		{
			get
			{
				return "发送全体聊天";
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005F7A File Offset: 0x0000417A
		public bool SanitizeResponse { get; }

		// Token: 0x04000043 RID: 67
		private static UiUtility _uiUtility = new UiUtility();
	}
}
