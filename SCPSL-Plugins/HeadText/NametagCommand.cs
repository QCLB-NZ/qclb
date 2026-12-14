using System;
using CommandSystem;
using Exiled.API.Features;

namespace Collection.Tools.HeadText
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class NametagCommand : ICommand
    {
        public string Command { get { return "nametag"; } }
        public string[] Aliases { get { return new string[] { "hds", "headtextset" }; } }
        public string Description { get { return "nametag addcustom <文字> <玩家ID> / nametag remove <玩家ID>"; } }

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 2)
            {
                response = "用法: nametag addcustom <文字> <玩家ID>\n       nametag remove <玩家ID>";
                return false;
            }

            string action = arguments.At(0).ToLower();
            int playerId;

            if (action == "addcustom")
            {
                if (arguments.Count < 3)
                {
                    response = "用法: nametag addcustom <文字> <玩家ID>";
                    return false;
                }
                // Player ID is the last argument: nametag addcustom <text...> <playerID>
                if (!int.TryParse(arguments.At(arguments.Count - 1), out playerId))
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
                string text = "";
                for (int i = 1; i < arguments.Count - 1; i++)
                    text += (i > 1 ? " " : "") + arguments.At(i);
                GenerateText.SpawnAText(target, text);
                response = "已为 " + target.Nickname + " 添加名牌";
                return true;
            }
            else if (action == "remove")
            {
                if (!int.TryParse(arguments.At(1), out playerId))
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
                GenerateText.RemoveText(target);
                response = "已移除 " + target.Nickname + " 的名牌";
                return true;
            }

            response = "未知操作: " + action + "。可用: addcustom / remove";
            return false;
        }
    }
}
