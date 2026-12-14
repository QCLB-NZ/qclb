namespace DoctorFriendlyFire
{
    using System;
    using Exiled.API.Features;

    public class Main : Plugin<Config>
    {
        public override string Name { get { return "DoctorFriendlyFire"; } }
        public override string Author { get { return "Claude"; } }
        public override Version Version { get { return new Version(1, 0, 0); } }

        public static Main Instance { get; private set; }
        public DamageManager DamageManager { get; private set; }
        public EventHandlers EventHandlers { get; private set; }

        public override void OnEnabled()
        {
            Instance = this;
            DamageManager = new DamageManager(this);
            EventHandlers = new EventHandlers(DamageManager);

            Log.Info("[NoFF] DD/科学家互殴无伤害 + 自身爆炸免疫已启用");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            EventHandlers.Unregister();
            EventHandlers = null;
            DamageManager = null;
            Instance = null;

            Log.Info("[NoFF] 已禁用");
            base.OnDisabled();
        }
    }
}
