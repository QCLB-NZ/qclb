using System;
using CommandSystem;
using Exiled.API.Features;

namespace Collection.Tools.HeadText;

public class RaCommand
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class Command : ICommand
    {
        public string[] Aliases { get; } = ["hds"];

        public string Description { get; } = "设定玩家角色头顶上方名牌";

        string ICommand.Command { get; } = "headtextset";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 1)
            {
                response = "用法:命令 + [空格] + 玩家列表ID + [空格] + 文本内容(不需要填写大小)";
                return false;
            }
            
            if (int.TryParse(arguments.At(0), out var id))
            {
                if (Player.Get(arguments.At(0)) != null)
                {
                    var player = Player.Get(id);
                    if(arguments.Count >= 2)
                    {
                        GenerateText.SpawnAText(player, arguments.At(1));
                        response = "成功添加名牌";
                        return true;
                    }

                    response = "参数不全!";
                    return false;
                }
                
                response = "目标ID不存在!";
                return false;
                
            }
            else
            {
                response = "ID必须为正整数!";
                return false;
            }

        }
    }
}