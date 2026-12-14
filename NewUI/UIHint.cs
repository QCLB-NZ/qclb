using Avarta.UI;
using Avarta.UI.Entities;
using Avarta.UI.Enum;
using Exiled.API.Features;

namespace Avarta.UI;

public class UIHint
{
    public static void SendMsg(string text, Player player, double time = 5, bool countdown = true)
    {
        using (var model = new Entity.Builder()
                   .SetOwner(player)
                   .SetPosition(PositionEnum.PlayerInfo)
                   .SetText(text)
                   .SetType(ExistType.Temporary)
                   .SetWeight(5)
                   .SetEndTime(time)
                   .IsTimer(countdown)
                   .Build())
        {
            UiUtility.Add(player, model);
        }
    }
}