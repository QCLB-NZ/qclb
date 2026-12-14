using System;
using System.Reflection;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using HarmonyLib;

namespace InfinityPatch
{
    public class IPlugin : Plugin<IConfig2>
    {
        public override string Author { get { return "Admin"; } }
        public override string Name { get { return "InfinityPatch"; } }
        public override Version Version { get { return new Version(8, 0, 1); } }

        public override void OnEnabled()
        {
            this.harmony = new Harmony("com.infinity.v80");

            try { this.harmony.Patch(AccessTools.Method("Main.UI.Data.PlayerDataManager:GetLevel", null, null), null,
                new HarmonyMethod(AccessTools.Method(typeof(H), "GetLevelPostfix", null, null)), null, null); }
            catch (Exception ex) { Log.Error("[IP] GetLevel: " + ex.Message); }

            try { this.harmony.Patch(AccessTools.Method("Main.UI.Type.PlayerUI:AppendProximityInfo", null, null), null,
                new HarmonyMethod(AccessTools.Method(typeof(H), "ProxInfoPostfix", null, null)), null, null); }
            catch (Exception ex) { Log.Error("[IP] ProxInfo: " + ex.Message); }

            try { this.harmony.Patch(AccessTools.Method("Main.UI.Type.PlayerUI:AppendTopTeamInfo", null, null), null,
                new HarmonyMethod(AccessTools.Method(typeof(H), "SpecFixPostfix", null, null)), null, null); }
            catch (Exception ex) { Log.Error("[IP] SpecFix: " + ex.Message); }

            this._onRoundEnd = new CustomEventHandler<RoundEndedEventArgs>(this.OnRoundEnd);
            Exiled.Events.Handlers.Server.RoundEnded += this._onRoundEnd;
            Log.Info("[IP] v8.0.1 已加载");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Server.RoundEnded -= this._onRoundEnd;
            if (this.harmony != null)
                this.harmony.UnpatchAll(null);
            base.OnDisabled();
        }

        private void OnRoundEnd(RoundEndedEventArgs ev)
        {
            if (Toggle._closed)
            {
                Toggle.All(true);
                Log.Info("[nzcj] 回合结束,自动恢复插件");
            }
        }

        private Harmony harmony;
        private CustomEventHandler<RoundEndedEventArgs> _onRoundEnd;
    }
}
