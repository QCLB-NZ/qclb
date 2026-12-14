using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using PlayerRoles;

namespace Main.Function.BroadCast
{
	// Token: 0x02000052 RID: 82
	public class RoundBroadCast
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0000D46C File Offset: 0x0000B66C
		public static void BroadCastScPs()
		{
			bool flag = !MainPlugin.PluginConfig.IsRoundBroadCast;
			if (!flag)
			{
				List<RoleTypeId> list = (from x in Player.Get((Player x) => x.Role.Side == 0)
					select x.Role.Type).ToList<RoleTypeId>();
				List<Player> list2 = Player.Get((Player x) => x.Role.Side == 0).ToList<Player>();
				bool flag2 = !list.Any<RoleTypeId>() && !list2.Any<Player>();
				if (!flag2)
				{
					string text = "";
					string text2 = "";
					foreach (RoleTypeId roleTypeId in list)
					{
						text += string.Format("{0} ", roleTypeId);
					}
					bool flag3 = text != "";
					if (flag3)
					{
						Map.Broadcast(new Broadcast(string.Concat(new string[] { "<size=20>[<color=#01C2DA>Site-02</color> ] 所有人员请注意\n已有以下 [ <color=#ff0000>", text, "</color>] [<color=#ff0000>", text2, "</color>]项目突破收容</size>" }), 15, true, 0), true);
					}
				}
			}
		}
	}
}
