namespace DoctorFriendlyFire
{
    using Exiled.Events.EventArgs.Player;
    using Exiled.Events.Features;
    using Handlers = Exiled.Events.Handlers;

    public class EventHandlers
    {
        private readonly DamageManager damageManager;

        public EventHandlers(DamageManager damageMgr)
        {
            damageManager = damageMgr;
            Handlers.Player.Hurting += new CustomEventHandler<HurtingEventArgs>(OnHurting);
        }

        public void Unregister()
        {
            Handlers.Player.Hurting -= new CustomEventHandler<HurtingEventArgs>(OnHurting);
        }

        private void OnHurting(HurtingEventArgs ev)
        {
            damageManager.ProcessDamage(ev);
        }
    }
}
