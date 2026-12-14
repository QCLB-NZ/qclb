using System;
using System.Collections.Generic;
using CommandSystem;
using Exiled.API.Features;
using MEC;
using UnityEngine;

namespace Main.Function
{
	// Token: 0x0200004C RID: 76
	[CommandHandler(typeof(RemoteAdminCommandHandler))]
	public class OmegaCommand : ParentCommand
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000CD83 File Offset: 0x0000AF83
		public override string Command
		{
			get
			{
				return "omega";
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000CD8A File Offset: 0x0000AF8A
		public override string[] Aliases
		{
			get
			{
				return new string[] { "nuke" };
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000CD9A File Offset: 0x0000AF9A
		public override string Description
		{
			get
			{
				return "OMEGA 系统指令。用法: omega lock / omega nuke / omega reset";
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000CDA1 File Offset: 0x0000AFA1
		public override void LoadGeneratedCommands()
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000CDA4 File Offset: 0x0000AFA4
		protected override bool ExecuteParent(ArraySegment<string> arguments, ICommandSender sender, out string response)
		{
			bool flag = arguments.Count < 1;
			bool flag2;
			if (flag)
			{
				response = "用法: omega <lock|nuke|reset>\n  lock  - 立即启动封锁程序\n  nuke  - 立即发射核弹（90秒逐秒倒计时）\n  reset - 重置核弹/封锁状态";
				flag2 = false;
			}
			else
			{
				string text = CollectionExtensions.At<string>(arguments, 0).ToLower();
				string text2 = text;
				string text3 = text2;
				if (!(text3 == "lock"))
				{
					if (!(text3 == "nuke"))
					{
						if (!(text3 == "reset"))
						{
							response = "未知子命令。用法: omega <lock|nuke|reset>";
							flag2 = false;
						}
						else
						{
							Warhead.IsLocked = true;
							Warhead.Stop();
							response = "OMEGA 系统已重置";
							flag2 = true;
						}
					}
					else
					{
						Warhead.IsLocked = false;
						Warhead.DetonationTimer = 90f;
						Warhead.Start(true, false, null);
						Timing.RunCoroutine(OmegaCommand.NukeCountdown());
						response = "核弹已发射，90秒逐秒倒计时";
						flag2 = true;
					}
				}
				else
				{
					LockDown.NeedTrigger = true;
					LockDown.StartLockDown();
					Map.Broadcast(new Broadcast("<size=35><color=#ff0000>封锁程序已启动 ☢</color></size>", 10, true, 0), true);
					response = "封锁程序已启动 — HCZ/EZ 逐级封锁";
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000CE8D File Offset: 0x0000B08D
		private static IEnumerator<float> NukeCountdown()
		{
			float startTime = Time.time;
			float elapsed;
			while ((elapsed = Time.time - startTime) < 90f)
			{
				double remaining = Math.Max(Math.Round((double)(90f - elapsed)), 0.0);
				Map.Broadcast(new Broadcast("<size=30><color=red>/././—— O.M.E.G.A.核弹爆炸倒计时：" + string.Format("<color=#8300ff>{0}</color>", remaining) + " 秒——/././</color></size>", 2, true, 0), true);
				yield return Timing.WaitForSeconds(1f);
			}
			yield break;
		}
	}
}
