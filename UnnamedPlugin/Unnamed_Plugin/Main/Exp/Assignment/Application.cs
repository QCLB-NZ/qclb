using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using Main.Function;
using Main.UI;
using PlayerRoles;
using UnityEngine;

namespace Main.Exp.Assignment
{
	// Token: 0x02000054 RID: 84
	public class Application
	{
		// Token: 0x0600022A RID: 554 RVA: 0x0000D5F0 File Offset: 0x0000B7F0
		public static double GetWeight(Player player)
		{
			int num;
			bool flag = Application._luckDic.TryGetValue(player.UserId, out num);
			double num2;
			if (flag)
			{
				num2 = (double)num;
			}
			else
			{
				int num3 = 10;
				Application._luckDic.Add(player.UserId, num3);
				num2 = (double)num3;
			}
			return num2;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000D634 File Offset: 0x0000B834
		private static void WaitingRound()
		{
			Application.ApplicationModels.Clear();
			Application._roleCoins.Clear();
			Application._luckDic.Clear();
			DelayedTaskManager.AddTask(1.2f, delegate
			{
				Application.SpawnCoin(0, new Vector3(63.326f, 271.076f, -77.706f));
				Application.SpawnCoin(16, new Vector3(65.263f, 271.076f, -80.771f));
				Application.SpawnCoin(5, new Vector3(62.291f, 271.076f, -81.479f));
				Application.SpawnCoin(7, new Vector3(62.314f, 271.076f, -84.839f));
				Application.SpawnCoin(9, new Vector3(65.361f, 271.076f, -85.397f));
				Application.SpawnCoin(3, new Vector3(63.369f, 271.076f, -88.096f));
				Application.SpawnCoin(23, new Vector3(58.002f, 271.076f, -83.147f));
			});
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D690 File Offset: 0x0000B890
		private static void SpawnCoin(RoleTypeId role, Vector3 position)
		{
			Item item = Item.Create(35, null);
			item.Scale = Vector3.one * 8f;
			Pickup pickup = item.CreatePickup(position, null, true);
			Application._roleCoins.Add(pickup.Serial, role);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		public static int ApplicationRole(Player player, RoleTypeId role, bool isForce = false)
		{
			if (isForce)
			{
				Application.ApplicationModels.RemoveAll((ApplicationModel x) => x.Player == player.UserId && x.IsForce);
				double num = Application.GetWeight(player) + (double)player.GetScpPreference(role) * 0.2;
				double num2 = 0.0;
				IEnumerable<ApplicationModel> applicationModels = Application.ApplicationModels;
				Func<ApplicationModel, bool> <>9__2;
				Func<ApplicationModel, bool> func;
				if ((func = <>9__2) == null)
				{
					func = (<>9__2 = (ApplicationModel x) => x.Role == role && x.Player != player.UserId);
				}
				foreach (ApplicationModel applicationModel in applicationModels.Where<ApplicationModel>(func))
				{
					bool isForce2 = applicationModel.IsForce;
					if (isForce2)
					{
						Player player2;
						bool flag = Player.TryGet(applicationModel.Player, ref player2);
						if (flag)
						{
							num2 += Application.GetWeight(player2) + (double)player2.GetScpPreference(role) * 0.2;
						}
					}
					else
					{
						num2 += 1.0;
					}
				}
				num2 += num;
				IEnumerable<ApplicationModel> applicationModels2 = Application.ApplicationModels;
				Func<ApplicationModel, bool> <>9__3;
				Func<ApplicationModel, bool> func2;
				if ((func2 = <>9__3) == null)
				{
					func2 = (<>9__3 = (ApplicationModel x) => x.Role == role);
				}
				foreach (ApplicationModel applicationModel2 in applicationModels2.Where<ApplicationModel>(func2))
				{
					Player player3;
					bool flag2 = Player.TryGet(applicationModel2.Player, ref player3);
					if (flag2)
					{
						applicationModel2.LuckValue = (Application.GetWeight(player3) + (double)player3.GetScpPreference(role)) / num2;
					}
					else
					{
						applicationModel2.LuckValue = 0.0;
					}
				}
				Application.ApplicationModels.Add(new ApplicationModel
				{
					Player = player.UserId,
					IsForce = true,
					Role = role,
					LuckValue = num / num2
				});
			}
			else
			{
				int num3 = 1;
				double num4 = 0.0;
				IEnumerable<ApplicationModel> applicationModels3 = Application.ApplicationModels;
				Func<ApplicationModel, bool> <>9__4;
				Func<ApplicationModel, bool> func3;
				if ((func3 = <>9__4) == null)
				{
					func3 = (<>9__4 = (ApplicationModel x) => x.Role == role && x.Player != player.UserId);
				}
				foreach (ApplicationModel applicationModel3 in applicationModels3.Where<ApplicationModel>(func3))
				{
					bool isForce3 = applicationModel3.IsForce;
					if (isForce3)
					{
						Player player4;
						bool flag3 = Player.TryGet(applicationModel3.Player, ref player4);
						if (flag3)
						{
							num4 += Application.GetWeight(player4) + (double)player4.GetScpPreference(role) * 0.2;
						}
					}
					else
					{
						num4 += 1.0;
					}
				}
				num4 += (double)num3;
				IEnumerable<ApplicationModel> applicationModels4 = Application.ApplicationModels;
				Func<ApplicationModel, bool> <>9__5;
				Func<ApplicationModel, bool> func4;
				if ((func4 = <>9__5) == null)
				{
					func4 = (<>9__5 = (ApplicationModel x) => x.Role == role);
				}
				foreach (ApplicationModel applicationModel4 in applicationModels4.Where<ApplicationModel>(func4))
				{
					Player player5;
					bool flag4 = Player.TryGet(applicationModel4.Player, ref player5);
					if (flag4)
					{
						applicationModel4.LuckValue = (Application.GetWeight(player5) + (double)player5.GetScpPreference(role)) / num4;
					}
					else
					{
						applicationModel4.LuckValue = 0.0;
					}
				}
				Application.ApplicationModels.Add(new ApplicationModel
				{
					Player = player.UserId,
					IsForce = false,
					Role = role,
					LuckValue = (double)num3 / num4
				});
			}
			return Application.ApplicationModels.Count<ApplicationModel>((ApplicationModel x) => x.IsForce && x.Role == role);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000DADC File Offset: 0x0000BCDC
		private static void OnPlayerPickupCoins(PickingUpItemEventArgs ev)
		{
			bool flag = ev.Pickup.Type != 35 || Round.InProgress;
			if (!flag)
			{
				RoleTypeId roleTypeId;
				bool flag2 = !Application._roleCoins.TryGetValue(ev.Pickup.Serial, out roleTypeId);
				if (!flag2)
				{
					ev.IsAllowed = false;
					int num = Application.ApplicationRole(ev.Player, roleTypeId, true);
					ev.Player.SendMsg(string.Format("当前有 {0} 个玩家选择这个角色", num), 3.0, false, 5);
				}
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000DB64 File Offset: 0x0000BD64
		private static void OnPlayerLeftServer(DestroyingEventArgs ev)
		{
			Application.ApplicationModels.RemoveAll((ApplicationModel x) => x.Player == ev.Player.UserId);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000DB98 File Offset: 0x0000BD98
		public static void Register()
		{
			Event<DestroyingEventArgs> destroying = Player.Destroying;
			CustomEventHandler<DestroyingEventArgs> customEventHandler;
			if ((customEventHandler = Application.<>O.<0>__OnPlayerLeftServer) == null)
			{
				customEventHandler = (Application.<>O.<0>__OnPlayerLeftServer = new CustomEventHandler<DestroyingEventArgs>(Application.OnPlayerLeftServer));
			}
			Player.Destroying = destroying + customEventHandler;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler2;
			if ((customEventHandler2 = Application.<>O.<1>__WaitingRound) == null)
			{
				customEventHandler2 = (Application.<>O.<1>__WaitingRound = new CustomEventHandler(Application.WaitingRound));
			}
			Server.WaitingForPlayers = waitingForPlayers + customEventHandler2;
			Event<PickingUpItemEventArgs> pickingUpItem = Player.PickingUpItem;
			CustomEventHandler<PickingUpItemEventArgs> customEventHandler3;
			if ((customEventHandler3 = Application.<>O.<2>__OnPlayerPickupCoins) == null)
			{
				customEventHandler3 = (Application.<>O.<2>__OnPlayerPickupCoins = new CustomEventHandler<PickingUpItemEventArgs>(Application.OnPlayerPickupCoins));
			}
			Player.PickingUpItem = pickingUpItem + customEventHandler3;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000DC28 File Offset: 0x0000BE28
		public static void Unregister()
		{
			Event<DestroyingEventArgs> destroying = Player.Destroying;
			CustomEventHandler<DestroyingEventArgs> customEventHandler;
			if ((customEventHandler = Application.<>O.<0>__OnPlayerLeftServer) == null)
			{
				customEventHandler = (Application.<>O.<0>__OnPlayerLeftServer = new CustomEventHandler<DestroyingEventArgs>(Application.OnPlayerLeftServer));
			}
			Player.Destroying = destroying - customEventHandler;
			Event waitingForPlayers = Server.WaitingForPlayers;
			CustomEventHandler customEventHandler2;
			if ((customEventHandler2 = Application.<>O.<1>__WaitingRound) == null)
			{
				customEventHandler2 = (Application.<>O.<1>__WaitingRound = new CustomEventHandler(Application.WaitingRound));
			}
			Server.WaitingForPlayers = waitingForPlayers - customEventHandler2;
			Event<PickingUpItemEventArgs> pickingUpItem = Player.PickingUpItem;
			CustomEventHandler<PickingUpItemEventArgs> customEventHandler3;
			if ((customEventHandler3 = Application.<>O.<2>__OnPlayerPickupCoins) == null)
			{
				customEventHandler3 = (Application.<>O.<2>__OnPlayerPickupCoins = new CustomEventHandler<PickingUpItemEventArgs>(Application.OnPlayerPickupCoins));
			}
			Player.PickingUpItem = pickingUpItem - customEventHandler3;
		}

		// Token: 0x04000110 RID: 272
		public static List<ApplicationModel> ApplicationModels = new List<ApplicationModel>();

		// Token: 0x04000111 RID: 273
		private static readonly Dictionary<ushort, RoleTypeId> _roleCoins = new Dictionary<ushort, RoleTypeId>();

		// Token: 0x04000112 RID: 274
		private static readonly Dictionary<string, int> _luckDic = new Dictionary<string, int>();

		// Token: 0x02000098 RID: 152
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400022B RID: 555
			public static CustomEventHandler<DestroyingEventArgs> <0>__OnPlayerLeftServer;

			// Token: 0x0400022C RID: 556
			public static CustomEventHandler <1>__WaitingRound;

			// Token: 0x0400022D RID: 557
			public static CustomEventHandler<PickingUpItemEventArgs> <2>__OnPlayerPickupCoins;
		}
	}
}
