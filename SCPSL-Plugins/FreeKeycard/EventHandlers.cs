namespace FreeKeycard
{
    using Exiled.API.Features.Items;
    using Exiled.Events.EventArgs.Player;
    using Exiled.Events.Features;
    using Handlers = Exiled.Events.Handlers;
    using Interactables.Interobjects.DoorUtils;

    public class EventHandlers
    {
        public EventHandlers()
        {
            Handlers.Player.InteractingDoor += new CustomEventHandler<InteractingDoorEventArgs>(OnInteractingDoor);
        }

        public void Unregister()
        {
            Handlers.Player.InteractingDoor -= new CustomEventHandler<InteractingDoorEventArgs>(OnInteractingDoor);
        }

        private void OnInteractingDoor(InteractingDoorEventArgs ev)
        {
            if (ev.Door == null || !ev.Door.IsKeycardDoor || ev.IsAllowed)
                return;

            foreach (var item in ev.Player.Items)
            {
                // Player.Items 是基类 Item，检查 Base 是否是 KeycardItem
                if (!(item.Base is InventorySystem.Items.Keycards.KeycardItem))
                    continue;

                int permInt = 0;
                try
                {
                    // 反射取 Keycard.Permissions
                    var kcType = item.GetType();
                    var permProp = kcType.GetProperty("Permissions");
                    if (permProp != null)
                        permInt = (int)permProp.GetValue(item, null);
                    else
                        continue;
                }
                catch { continue; }

                DoorPermissionFlags flags = (DoorPermissionFlags)permInt;
                if (ev.Door.Base.RequiredPermissions.CheckPermissions(flags))
                {
                    ev.IsAllowed = true;
                    return;
                }
            }
        }
    }
}

