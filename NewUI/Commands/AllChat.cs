using System;
using System.Linq;
using Avarta.UI.Entities;
using Avarta.UI.Enum;
using CommandSystem;
using Exiled.API.Features;
using PlayerRoles;

namespace Avarta.UI.Commands;

[CommandHandler(typeof(ClientCommandHandler))]
public class AllChat:ICommand
{
    private static UiUtility _uiUtility = new();
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        var senderOwner = Player.Get(sender);
        if (senderOwner != null)
        {
            var str = arguments.Aggregate("", (current, partStr) => current + (partStr + " "));
            if (str.Length >= 20)
            {
                response = "禁止使用过长文本!";
                return false;
            }
            var color = "white";
            switch (senderOwner.Role.Team)
            {
                case Team.Scientists:
                    color = "yellow";
                    break;
                case Team.ClassD:
                    color = "orange";
                    break;
                case Team.SCPs:
                    color = "red";
                    break;
                case Team.FoundationForces:
                    color = "blue";
                    break;
                case Team.ChaosInsurgency:
                    color = "#006400";
                    break;
            }
            foreach (var target in Player.List)
            {
                UiUtility.Add(target,new Entity.Builder()
                    .SetOwner(target).SetPosition(PositionEnum.ChatChannel)
                    .IsTimer(true)
                    .SetEndTime(8)
                    .SetText($"[<color={color}>全体</color>][{(string.IsNullOrEmpty(senderOwner.CustomInfo) ? senderOwner.Role.Type.ToString() : senderOwner.CustomInfo)}][{senderOwner.Nickname}]:<noparse>{str}</noparse>")
                    .Build());
            }

            Log.Info($"[全体聊天] [{senderOwner.Role.Type}] {senderOwner.Nickname} ({senderOwner.UserId}): {str}");
            ServerConsole.AddLog($"[全体聊天] [{senderOwner.Role.Type}] {senderOwner.Nickname} ({senderOwner.UserId}): {str}", ConsoleColor.Cyan);

            string consoleMessage = $"[全体聊天] [{senderOwner.Role.Type}] {senderOwner.Nickname}: {str}";
            foreach (var player in Player.List)
            {
                player.SendConsoleMessage(consoleMessage, "cyan");
            }

            response = "发送成功";
            return true;
        }
        response = "发送失败，未知错误";
        return false;
    }

    public string Command => "allchat";
    public string[] Aliases => ["bc"];
    public string Description => "发送全体聊天";
    public bool SanitizeResponse { get; }
}