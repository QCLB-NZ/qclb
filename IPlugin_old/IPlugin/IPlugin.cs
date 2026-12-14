using System;
using System.Reflection;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using HarmonyLib;

namespace InfinityPatch
{
	// Token: 0x02000002 RID: 2
	public class IPlugin : Plugin<IConfig2>
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public override string Author
		{
			get
			{
				return "Admin";
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		public override string Name
		{
			get
			{
				return "InfinityPatch";
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
		public override Version Version
		{
			get
			{
				return new Version(8, 0, 0);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000209C File Offset: 0x0000029C
		public override void OnEnabled()
		{
			try
			{
				this.harmony = new Harmony("com.infinity.v80");
				this.harmony.Patch(AccessTools.Method("Main.UI.Data.PlayerDataManager:GetLevel", null, null), null, new HarmonyMethod(AccessTools.Method(typeof(H), "GetLevelPostfix", null, null)), null, null);
				Type type = AccessTools.TypeByName("Exiled.API.Features.Player");
				if (type != null)
				{
					MethodInfo methodInfo = AccessTools.PropertySetter(type, "DisplayNickname");
					if (methodInfo != null)
					{
						this.harmony.Patch(methodInfo, new HarmonyMethod(AccessTools.Method(typeof(H), "DisplayNicknamePrefix", null, null)), null, null, null);
					}
				}
				this.harmony.Patch(AccessTools.Method("Main.UI.Type.PlayerUI:AppendProximityInfo", null, null), null, new HarmonyMethod(AccessTools.Method(typeof(H), "ProxInfoPostfix", null, null)), null, null);
				this.harmony.Patch(AccessTools.Method("Main.UI.Type.PlayerUI:AppendTopTeamInfo", null, null), null, new HarmonyMethod(AccessTools.Method(typeof(H), "SpecFixPostfix", null, null)), null, null);
				this._onRoundEnd = new CustomEventHandler<RoundEndedEventArgs>(this.OnRoundEnd);
				Server.RoundEnded += this._onRoundEnd;
				Log.Info("[IP] v8 loaded");
			}
			catch (Exception ex)
			{
				Log.Error("[IP] " + ex);
			}
			base.OnEnabled();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002230 File Offset: 0x00000430
		public override void OnDisabled()
		{
			Server.RoundEnded -= this._onRoundEnd;
			if (this.harmony != null)
			{
				this.harmony.UnpatchAll(null);
			}
			base.OnDisabled();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002278 File Offset: 0x00000478
		private void OnRoundEnd(RoundEndedEventArgs ev)
		{
			if (Toggle._closed)
			{
				Toggle.All(true);
				Log.Info("[nzcj] 回合结束,自动恢复插件");
			}
		}

		// Token: 0x04000001 RID: 1
		private Harmony harmony;

		// Token: 0x04000002 RID: 2
		private CustomEventHandler<RoundEndedEventArgs> _onRoundEnd;
	}
}
