using System;
using System.Runtime.CompilerServices;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;

namespace Main.UI
{
	// Token: 0x0200000C RID: 12
	public class Ui
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003A48 File Offset: 0x00001C48
		private static void OnPlayerJoinServer(VerifiedEventArgs ev)
		{
			UiUtility.AddComponent(ev.Player);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003A56 File Offset: 0x00001C56
		public static void Register()
		{
			Event<VerifiedEventArgs> verified = Player.Verified;
			CustomEventHandler<VerifiedEventArgs> customEventHandler;
			if ((customEventHandler = Ui.<>O.<0>__OnPlayerJoinServer) == null)
			{
				customEventHandler = (Ui.<>O.<0>__OnPlayerJoinServer = new CustomEventHandler<VerifiedEventArgs>(Ui.OnPlayerJoinServer));
			}
			Player.Verified = verified + customEventHandler;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003A84 File Offset: 0x00001C84
		public static void Unregister()
		{
			Event<VerifiedEventArgs> verified = Player.Verified;
			CustomEventHandler<VerifiedEventArgs> customEventHandler;
			if ((customEventHandler = Ui.<>O.<0>__OnPlayerJoinServer) == null)
			{
				customEventHandler = (Ui.<>O.<0>__OnPlayerJoinServer = new CustomEventHandler<VerifiedEventArgs>(Ui.OnPlayerJoinServer));
			}
			Player.Verified = verified - customEventHandler;
		}

		// Token: 0x0200005E RID: 94
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400012D RID: 301
			public static CustomEventHandler<VerifiedEventArgs> <0>__OnPlayerJoinServer;
		}
	}
}
