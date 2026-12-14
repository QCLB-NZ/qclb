using System;
using CommandSystem;
using Exiled.API.Features;

namespace Collection.Tools.HeadText
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class SetnameCommand : ICommand
    {
        public string Command { get { return "setname"; } }
        public string[] Aliases { get { return new string[0]; } }
        public string Description { get { return "更改玩家显示名称。setname <玩家ID> <新名称>"; } }

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 2)
            {
                response = "用法: setname <玩家ID> <新名称>";
                return false;
            }

            int playerId;
            if (!int.TryParse(arguments.At(0), out playerId))
            {
                response = "玩家ID必须是数字";
                return false;
            }

            Player target = Player.Get(playerId);
            if (target == null)
            {
                response = "未找到玩家 ID: " + playerId;
                return false;
            }

            // setname <playerID> <name> — name starts at index 2
            string newName = "";
            for (int i = 2; i < arguments.Count; i++)
                newName += (i > 2 ? " " : "") + arguments.At(i);
            target.DisplayNickname = newName;

            response = "已将 " + target.Nickname + " 的显示名称改为: " + newName;
            return true;
        }
    }
}
