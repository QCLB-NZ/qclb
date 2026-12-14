namespace FreeKeycard
{
    using System;
    using Exiled.API.Features;

    public class Main : Plugin<Config>
    {
        public override string Name { get { return "FreeKeycard"; } }
        public override string Author { get { return "Claude"; } }
        public override Version Version { get { return new Version(1, 0, 0); } }

        public static Main Instance { get; private set; }
        public EventHandlers EventHandlers { get; private set; }

        public override void OnEnabled()
        {
            Instance = this;
            EventHandlers = new EventHandlers();

            Log.Info("[FreeKeycard] 免持卡开门已启用");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            EventHandlers.Unregister();
            EventHandlers = null;
            Instance = null;

            Log.Info("[FreeKeycard] 已禁用");
            base.OnDisabled();
        }
    }
}
