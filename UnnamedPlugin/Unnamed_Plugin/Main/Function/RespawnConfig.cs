using System;
using System.Runtime.CompilerServices;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using Exiled.Events.Handlers;

namespace Main.Function
{
	// Token: 0x0200004F RID: 79
	public static class RespawnConfig
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0000D04C File Offset: 0x0000B24C
		public static void Register()
		{
			bool registered = RespawnConfig._registered;
			if (!registered)
			{
				RespawnConfig._registered = true;
				Event<RespawningTeamEventArgs> respawningTeam = Server.RespawningTeam;
				CustomEventHandler<RespawningTeamEventArgs> customEventHandler;
				if ((customEventHandler = RespawnConfig.<>O.<0>__OnRespawningTeam) == null)
				{
					customEventHandler = (RespawnConfig.<>O.<0>__OnRespawningTeam = new CustomEventHandler<RespawningTeamEventArgs>(RespawnConfig.OnRespawningTeam));
				}
				Server.RespawningTeam = respawningTeam + customEventHandler;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000D098 File Offset: 0x0000B298
		public static void Unregister()
		{
			bool flag = !RespawnConfig._registered;
			if (!flag)
			{
				RespawnConfig._registered = false;
				Event<RespawningTeamEventArgs> respawningTeam = Server.RespawningTeam;
				CustomEventHandler<RespawningTeamEventArgs> customEventHandler;
				if ((customEventHandler = RespawnConfig.<>O.<0>__OnRespawningTeam) == null)
				{
					customEventHandler = (RespawnConfig.<>O.<0>__OnRespawningTeam = new CustomEventHandler<RespawningTeamEventArgs>(RespawnConfig.OnRespawningTeam));
				}
				Server.RespawningTeam = respawningTeam - customEventHandler;
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D0E5 File Offset: 0x0000B2E5
		private static void OnRespawningTeam(RespawningTeamEventArgs ev)
		{
			ev.MaximumRespawnAmount = int.MaxValue;
		}

		// Token: 0x04000108 RID: 264
		private static bool _registered;

		// Token: 0x02000094 RID: 148
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000222 RID: 546
			public static CustomEventHandler<RespawningTeamEventArgs> <0>__OnRespawningTeam;
		}
	}
}
