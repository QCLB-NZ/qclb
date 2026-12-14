

using Exiled.Events.EventArgs.Player;

namespace Avarta.UI;

using EventHandler = Exiled.Events.Handlers;
public class Ui
{
    private static void OnPlayerJoinServer(VerifiedEventArgs ev) => UiUtility.AddComponent(ev.Player);
    public static void Register()
    {
        EventHandler.Player.Verified += OnPlayerJoinServer;
    }

    public static void Unregister()
    {
        EventHandler.Player.Verified -= OnPlayerJoinServer;
    }
}