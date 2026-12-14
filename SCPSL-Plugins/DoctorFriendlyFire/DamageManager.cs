namespace DoctorFriendlyFire
{
    using Exiled.API.Features;
    using Exiled.Events.EventArgs.Player;
    using PlayerRoles;
    using PlayerStatsSystem;

    public class DamageManager
    {
        private readonly Main plugin;

        public DamageManager(Main main)
        {
            plugin = main;
        }

        public void ProcessDamage(HurtingEventArgs ev)
        {
            if (!ev.IsAllowed)
                return;

            if (ev.Attacker == null || ev.Player == null)
                return;

            HandleFriendlyFire(ev);
            HandleSelfExplosion(ev);
        }

        private void HandleFriendlyFire(HurtingEventArgs ev)
        {
            RoleTypeId a = ev.Attacker.Role.Type;
            RoleTypeId v = ev.Player.Role.Type;

            if ((a == RoleTypeId.ClassD || a == RoleTypeId.Scientist) &&
                (v == RoleTypeId.ClassD || v == RoleTypeId.Scientist))
            {
                ev.IsAllowed = false;

                if (plugin.Config.Debug)
                    Log.Debug(string.Format("[NoFF] 阻止了 {0} -> {1} 的同阵营伤害",
                        a, v));
            }
        }

        private void HandleSelfExplosion(HurtingEventArgs ev)
        {
            if (ev.Attacker != ev.Player)
                return;

            DamageHandlerBase handler = ev.DamageHandler;

            if (handler is ExplosionDamageHandler ||
                handler is Scp018DamageHandler ||
                handler is GrayCandyDamageHandler)
            {
                ev.IsAllowed = false;

                if (plugin.Config.Debug)
                    Log.Debug(string.Format("[NoFF] {0} 自身爆炸伤害已免疫 ({1})",
                        ev.Player.Nickname, handler.GetType().Name));
            }
        }
    }
}
