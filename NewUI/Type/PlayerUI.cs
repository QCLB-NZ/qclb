using System;
using System.Collections.Generic;
using System.Linq;
using Avarta.UI.Data;
using Avarta.UI.Entities;
using Avarta.UI.Enum;
using Exiled.API.Features;

namespace Avarta.UI.Type;

public class PlayerUI
{
    public static string Generate(Player player, List<Entity> texts)
    {
        const string head = "<voffset=8em><size=70%><line-height=100%>";
        const string tail = "</voffset></size>";

        foreach (var guid in texts.Where(msg => msg.ExistType != ExistType.Neverexpire && msg.Endtime <= DateTime.Now).Select(msg => msg.Id))
            UiUtility.Remove(player, guid);

        var msgList = texts.Where(msg => msg.ExistType == ExistType.Neverexpire || msg.Endtime > DateTime.Now);

        var msgStr = "";

        for (int i = 0; i < 28; i++)
            msgStr += "\n";

        var infoMsgs = msgList.Where(x => x.Position == PositionEnum.PlayerInfo)
                              .OrderBy(item => item.Endtime)
                              .ThenByDescending(item => item.Weight);

        foreach (var msg in infoMsgs)
            msgStr += msg.Text + "\n";

        var uid = PlayerDataManager.GetUid(player.UserId);
        var roundId = PlayerDataManager.RoundId;
        var level = PlayerDataManager.GetLevel(player.UserId);
        var levelStr = level < 0 ? "∞" : level.ToString();
        msgStr += $"\n<size=22>UID: {uid}  |  对局: {roundId}  |  Lv.{levelStr}</size>";

        return head + "<align=center>" + msgStr + "</align>" + tail;
    }
}
