namespace RoleAutoSetup
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using CommandSystem;
    using Exiled.API.Features;

    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class RespawnCommand : ICommand
    {
        public string Command { get { return "respawn"; } }
        public string[] Aliases { get { return new string[] { "rsp" }; } }
        public string Description { get { return "重生预设队伍。respawn [编号] [角色名]  省略参数显示菜单"; } }

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            List<TeamSetup> setups = Main.Instance.Config.GetSetupList();

            if (arguments.Count < 1 || arguments.At(0).ToLower() == "help")
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("\n=== 重生预设菜单 ===");
                sb.AppendLine("用法: respawn <编号> [角色名|留空=全服随机]");
                sb.AppendLine("");
                foreach (TeamSetup s in setups)
                {
                    string en = string.IsNullOrEmpty(s.NameEn) ? "" : " / " + s.NameEn;
                    string size;
                    if (s.CommanderCount > 0 && s.CommanderCount < s.TeamSize)
                        size = string.Format("{0}人({1}指挥+{2}队员)", s.TeamSize, s.CommanderCount, s.TeamSize - s.CommanderCount);
                    else
                        size = string.Format("{0}人", s.TeamSize);
                    sb.AppendLine(string.Format("  {0,2}. {1}{2}  [{3}]", s.Id, s.NameZh, en, size));
                }
                response = sb.ToString().TrimEnd();
                return true;
            }

            int id;
            if (!int.TryParse(arguments.At(0), out id))
            {
                response = "编号必须是数字。输入 respawn 查看菜单";
                return false;
            }

            TeamSetup setup = EventHandlers.FindSetup(id);
            if (setup == null)
            {
                response = "编号 " + id + " 不存在 (共加载 " + setups.Count + " 个预设)。输入 respawn 查看菜单";
                return false;
            }

            string targetRole = arguments.Count >= 2 ? arguments.At(1) : "";
            int online = Exiled.API.Features.Player.List.Count;
            int cmds = setup.CommanderCommands.Count + setup.MemberCommands.Count;
            EventHandlers.RunTeamSetup(setup, targetRole);

            string info = string.Format("[{0}. {1}] 部署中: {2}人队伍, {3}条命令, 在线{4}人",
                setup.Id, setup.NameZh, setup.TeamSize, cmds, online);
            if (!string.IsNullOrEmpty(targetRole))
                info += " (目标: " + targetRole + ")";

            response = info;
            return true;
        }
    }
}
