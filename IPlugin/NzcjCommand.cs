using System;
using CommandSystem;

namespace InfinityPatch
{
	// Token: 0x02000004 RID: 4
	[CommandHandler(typeof(RemoteAdminCommandHandler))]
	public class NzcjCommand : ICommand
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000025D4 File Offset: 0x000007D4
		public string Command
		{
			get
			{
				return "nzcj";
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000025EC File Offset: 0x000007EC
		public string[] Aliases
		{
			get
			{
				return new string[0];
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002604 File Offset: 0x00000804
		public string Description
		{
			get
			{
				return "nzcj close — 关插件(本局)  nzcj open — 开插件";
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000261C File Offset: 0x0000081C
		public bool Execute(ArraySegment<string> args, ICommandSender sender, out string r)
		{
			bool flag;
			if (args.Count < 1)
			{
				r = "用法: nzcj open / nzcj close";
				flag = false;
			}
			else
			{
				string text = CollectionExtensions.At<string>(args, 0).ToLower();
				if (text == "close")
				{
					Toggle.All(false);
					r = "已关闭主插件+UI插件 (本局生效,下局自动恢复)";
					flag = true;
				}
				else if (text == "open")
				{
					Toggle.All(true);
					r = "已开启所有插件";
					flag = true;
				}
				else
				{
					r = "用法: nzcj open / nzcj close";
					flag = false;
				}
			}
			return flag;
		}
	}
}
