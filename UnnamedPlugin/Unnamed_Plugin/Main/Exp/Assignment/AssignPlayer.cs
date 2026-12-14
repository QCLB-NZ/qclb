using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Main.Function;
using Main.Function.BroadCast;
using PlayerRoles;
using UnityEngine;

namespace Main.Exp.Assignment
{
	// Token: 0x02000055 RID: 85
	public class AssignPlayer
	{
		// Token: 0x06000234 RID: 564 RVA: 0x0000DCE0 File Offset: 0x0000BEE0
		private static void GetCounts(int n)
		{
			AssignPlayer._scpCount = 0;
			AssignPlayer._ddCount = 0;
			AssignPlayer._fgCount = 0;
			AssignPlayer._drCount = 0;
			bool flag = n <= 0;
			if (!flag)
			{
				bool flag2 = n >= 40;
				if (flag2)
				{
					AssignPlayer._scpCount = 7;
				}
				else
				{
					bool flag3 = n >= 35;
					if (flag3)
					{
						AssignPlayer._scpCount = 6;
					}
					else
					{
						bool flag4 = n >= 30;
						if (flag4)
						{
							AssignPlayer._scpCount = 5;
						}
						else
						{
							bool flag5 = n >= 23;
							if (flag5)
							{
								AssignPlayer._scpCount = 4;
							}
							else
							{
								bool flag6 = n >= 14;
								if (flag6)
								{
									AssignPlayer._scpCount = 3;
								}
								else
								{
									bool flag7 = n >= 7;
									if (flag7)
									{
										AssignPlayer._scpCount = 2;
									}
									else
									{
										bool flag8 = n >= 2;
										if (!flag8)
										{
											AssignPlayer._ddCount = 1;
											return;
										}
										AssignPlayer._scpCount = 1;
									}
								}
							}
						}
					}
				}
				int num = n - AssignPlayer._scpCount;
				bool flag9 = num <= 0;
				if (!flag9)
				{
					int num2 = (int)Math.Floor((double)num * 0.55);
					int num3 = (int)Math.Floor((double)num * 0.3);
					int num4 = (int)Math.Floor((double)num * 0.15);
					int num5 = num2 + num3 + num4;
					int num6 = num - num5;
					AssignPlayer._ddCount = num2;
					AssignPlayer._drCount = num3;
					AssignPlayer._fgCount = num4;
					bool flag10 = num6 > 0;
					if (flag10)
					{
						double[] array = new double[] { 0.55, 0.3, 0.15 };
						double[] array2 = new double[]
						{
							(double)num * 0.55 - (double)num2,
							(double)num * 0.3 - (double)num3,
							(double)num * 0.15 - (double)num4
						};
						for (int i = 0; i < num6; i++)
						{
							int num7 = 0;
							double num8 = array2[0];
							for (int j = 1; j < 3; j++)
							{
								bool flag11 = array2[j] > num8;
								if (flag11)
								{
									num8 = array2[j];
									num7 = j;
								}
							}
							switch (num7)
							{
							case 0:
								AssignPlayer._ddCount++;
								break;
							case 1:
								AssignPlayer._drCount++;
								break;
							case 2:
								AssignPlayer._fgCount++;
								break;
							}
							array2[num7] = 0.0;
						}
					}
				}
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000DF44 File Offset: 0x0000C144
		public static void Start()
		{
			int num = Player.List.Count<Player>((Player x) => x.Role.Type == 14);
			AssignPlayer.GetCounts(num);
			AssignPlayer.ResetQueue(num);
			using (List<RoleTypeId>.Enumerator enumerator = AssignPlayer._roleTypeIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RoleTypeId roleType = enumerator.Current;
					bool flag = AssignPlayer._applicationmodels.Count<ApplicationModel>((ApplicationModel x) => x.Role == roleType && x.IsForce) > 0;
					if (!flag)
					{
						using (IEnumerator<Player> enumerator2 = Player.List.Where<Player>((Player x) => x.Role.Type == 14).GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Player player = enumerator2.Current;
								bool flag2 = AssignPlayer._applicationmodels.Count<ApplicationModel>((ApplicationModel x) => x.Player == player.UserId && x.IsForce) > 0;
								if (!flag2)
								{
									Application.ApplicationRole(player, roleType, false);
								}
							}
						}
					}
				}
			}
			using (List<RoleTypeId>.Enumerator enumerator3 = AssignPlayer._roleTypeIds.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					RoleTypeId role2 = enumerator3.Current;
					List<ApplicationModel> list = AssignPlayer._applicationmodels.Where<ApplicationModel>((ApplicationModel x) => x.Role == role2).ToList<ApplicationModel>();
					double num2 = 0.0;
					foreach (ApplicationModel applicationModel in list)
					{
						Player player10;
						bool flag3 = Player.TryGet(applicationModel.Player, ref player10);
						if (flag3)
						{
							num2 += Application.GetWeight(player10);
						}
					}
					foreach (ApplicationModel applicationModel2 in list)
					{
						Player player2;
						bool flag4 = Player.TryGet(applicationModel2.Player, ref player2);
						if (flag4)
						{
							applicationModel2.LuckValue = Application.GetWeight(player2) / num2;
						}
					}
				}
			}
			using (List<RoleTypeId>.Enumerator enumerator6 = AssignPlayer._roleTypeIds.GetEnumerator())
			{
				while (enumerator6.MoveNext())
				{
					RoleTypeId role = enumerator6.Current;
					bool flag5 = AssignPlayer._scpCount <= 0;
					if (!flag5)
					{
						AssignPlayer._scpCount--;
						try
						{
							bool flag6 = AssignPlayer._applicationmodels.Count<ApplicationModel>((ApplicationModel x) => x.Role == role && x.IsForce) < 1;
							if (flag6)
							{
								Log.Info(string.Format("role now ={0} No player choice this role.", role));
								List<ApplicationModel> list2 = AssignPlayer._applicationmodels.Where<ApplicationModel>((ApplicationModel x) => x.Role == role && !AssignPlayer._rolePlayers.Contains(x.Player)).ToList<ApplicationModel>();
								bool flag7 = !list2.Any<ApplicationModel>();
								if (!flag7)
								{
									ApplicationModel applicationModel3 = new ApplicationModel();
									try
									{
										applicationModel3 = CommonExtensions.GetRandomValue<ApplicationModel>(list2);
									}
									catch (Exception ex)
									{
										Log.Info(ex);
									}
									bool flag8 = applicationModel3 == null;
									if (!flag8)
									{
										AssignPlayer._rolePlayers.Add(applicationModel3.Player);
										Player player3;
										bool flag9 = Player.TryGet(applicationModel3.Player, ref player3);
										if (flag9)
										{
											player3.Role.Set(role, 1);
										}
										foreach (ApplicationModel applicationModel4 in list2)
										{
											Player player4;
											bool flag10 = Player.TryGet(applicationModel4.Player, ref player4);
											if (flag10)
											{
												Log.Info(string.Format("role={0}丨player={1}丨luck={2} weight = {3}", new object[]
												{
													role,
													player4.Nickname,
													applicationModel4.LuckValue,
													Application.GetWeight(player4)
												}));
											}
										}
										Log.Info(string.Format("role player = {0}丨luck = {1}  weight = {2}", player3.Nickname, applicationModel3.LuckValue, Application.GetWeight(player3)));
									}
								}
							}
							else
							{
								List<ApplicationModel> list3 = AssignPlayer._applicationmodels.Where<ApplicationModel>((ApplicationModel x) => x.Role == role && x.IsForce && !AssignPlayer._rolePlayers.Contains(x.Player)).ToList<ApplicationModel>();
								double max = list3.Max<ApplicationModel>((ApplicationModel x) => x.LuckValue);
								List<ApplicationModel> list4 = list3.Where<ApplicationModel>((ApplicationModel x) => Math.Abs(x.LuckValue - max) < 0.0005).ToList<ApplicationModel>();
								Log.Info(string.Format("role now ={0} {1} player choice this role.", role, list3.Count<ApplicationModel>()));
								bool flag11 = list4.Any<ApplicationModel>();
								if (flag11)
								{
									ApplicationModel target = CommonExtensions.GetRandomValue<ApplicationModel>(list4);
									AssignPlayer._rolePlayers.Add(target.Player);
									Player player5;
									bool flag12 = Player.TryGet(target.Player, ref player5);
									if (flag12)
									{
										player5.Role.Set(role, 1);
									}
									foreach (ApplicationModel applicationModel5 in list3)
									{
										Player player6;
										bool flag13 = Player.TryGet(applicationModel5.Player, ref player6);
										if (flag13)
										{
											Log.Info(string.Format("role={0}丨player={1}丨luck={2} weight = {3}", new object[]
											{
												role,
												player6.Nickname,
												applicationModel5.LuckValue,
												Application.GetWeight(player6)
											}));
										}
									}
									Log.Info(string.Format("role player = {0}丨luck = {1} weight = {2}", player5.Nickname, target.LuckValue, Application.GetWeight(player5)));
									IEnumerable<ApplicationModel> enumerable = AssignPlayer._applicationmodels.Where<ApplicationModel>((ApplicationModel x) => x.Role == role && !AssignPlayer._rolePlayers.Contains(x.Player) && x.Player != target.Player && x.IsForce);
								}
							}
						}
						catch (Exception ex2)
						{
							Console.WriteLine(ex2);
							throw;
						}
					}
				}
			}
			Log.Info("特殊角色分配完毕");
			List<Player> normalPlayers = Player.List.Where<Player>((Player x) => x.Role.Type == 14).ToList<Player>();
			CollectionExtensions.ShuffleList<Player>(normalPlayers, null);
			foreach (Player player7 in normalPlayers.Take<Player>(AssignPlayer._ddCount))
			{
				player7.Role.Set(1, 1);
			}
			normalPlayers = normalPlayers.Where<Player>((Player x) => x.Role.Type == 14).ToList<Player>();
			CollectionExtensions.ShuffleList<Player>(normalPlayers, null);
			foreach (Player player8 in normalPlayers.Take<Player>(AssignPlayer._drCount))
			{
				player8.Role.Set(6, 1);
			}
			normalPlayers = normalPlayers.Where<Player>((Player x) => x.Role.Type == 14).ToList<Player>();
			CollectionExtensions.ShuffleList<Player>(normalPlayers, null);
			foreach (Player player9 in normalPlayers.Take<Player>(AssignPlayer._fgCount))
			{
				player9.Role.Set(15, 1);
			}
			Log.Info("分配完成");
			Round.IsLocked = false;
			DelayedTaskManager.AddTask(3f, delegate
			{
				normalPlayers = normalPlayers.Where<Player>((Player x) => x.Role.Type == 14).ToList<Player>();
				CollectionExtensions.ShuffleList<Player>(normalPlayers, null);
				foreach (Player player11 in normalPlayers)
				{
					player11.Role.Set(1, 1);
				}
			});
			RoundBroadCast.BroadCastScPs();
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		private static void AddRoles(RoleTypeId roleType)
		{
			bool flag = AssignPlayer._scpTargets > 0;
			if (flag)
			{
				AssignPlayer._roleTypeIds.Add(roleType);
				AssignPlayer._scpTargets--;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000E928 File Offset: 0x0000CB28
		private static void ResetQueue(int cnt)
		{
			AssignPlayer._scpTargets = AssignPlayer._scpCount;
			AssignPlayer._rolePlayers.Clear();
			AssignPlayer._roleTypeIds.Clear();
			bool flag = cnt <= 15;
			if (flag)
			{
				List<RoleTypeId> list = new List<RoleTypeId> { 9, 5, 7, 3, 0, 16 };
				bool is3114Spawned = MainPlugin.PluginConfig.Is3114Spawned;
				if (is3114Spawned)
				{
					list.Add(23);
				}
				CollectionExtensions.ShuffleList<RoleTypeId>(list, null);
				List<RoleTypeId> targets = list.Take<RoleTypeId>(AssignPlayer._scpCount).ToList<RoleTypeId>();
				bool flag2 = false;
				foreach (RoleTypeId roleTypeId in targets)
				{
					bool flag3 = AssignPlayer._roleTypeIds.Contains(9) && roleTypeId == 7;
					if (flag3)
					{
						flag2 = true;
					}
					else
					{
						bool flag4 = AssignPlayer._roleTypeIds.Contains(7) && roleTypeId == 9;
						if (flag4)
						{
							flag2 = true;
						}
						else
						{
							AssignPlayer.AddRoles(roleTypeId);
						}
					}
				}
				bool flag5 = flag2;
				if (flag5)
				{
					list.Remove(7);
					list.Remove(9);
					list.RemoveAll((RoleTypeId x) => targets.Contains(x));
					AssignPlayer.AddRoles(RandomElement.RandomItem<RoleTypeId>(list));
				}
				bool flag6 = AssignPlayer._roleTypeIds.Count == 1 && AssignPlayer._roleTypeIds.Contains(7);
				if (flag6)
				{
					AssignPlayer._roleTypeIds.Remove(7);
					list = new List<RoleTypeId> { 9, 5, 3, 0, 16 };
					bool is3114Spawned2 = MainPlugin.PluginConfig.Is3114Spawned;
					if (is3114Spawned2)
					{
						list.Add(23);
					}
					AssignPlayer.AddRoles(RandomElement.RandomItem<RoleTypeId>(list));
				}
			}
			else
			{
				bool flag7 = cnt <= 40;
				if (flag7)
				{
					bool flag8 = Random.Range(0, 100) <= 50;
					if (flag8)
					{
						AssignPlayer.AddRoles(9);
					}
					else
					{
						AssignPlayer.AddRoles(7);
					}
					List<RoleTypeId> list2 = new List<RoleTypeId> { 5, 3, 0, 16 };
					bool is3114Spawned3 = MainPlugin.PluginConfig.Is3114Spawned;
					if (is3114Spawned3)
					{
						list2.Add(23);
					}
					CollectionExtensions.ShuffleList<RoleTypeId>(list2, null);
					foreach (RoleTypeId roleTypeId2 in list2.Take<RoleTypeId>(AssignPlayer._scpCount))
					{
						AssignPlayer.AddRoles(roleTypeId2);
					}
				}
				else
				{
					AssignPlayer.AddRoles(7);
					AssignPlayer.AddRoles(9);
					List<RoleTypeId> list3 = new List<RoleTypeId> { 5, 3, 0, 16 };
					bool is3114Spawned4 = MainPlugin.PluginConfig.Is3114Spawned;
					if (is3114Spawned4)
					{
						list3.Add(23);
					}
					CollectionExtensions.ShuffleList<RoleTypeId>(list3, null);
					foreach (RoleTypeId roleTypeId3 in list3.Take<RoleTypeId>(AssignPlayer._scpCount))
					{
						AssignPlayer.AddRoles(roleTypeId3);
					}
				}
			}
		}

		// Token: 0x04000113 RID: 275
		private static readonly List<ApplicationModel> _applicationmodels = Application.ApplicationModels;

		// Token: 0x04000114 RID: 276
		private static int _scpCount;

		// Token: 0x04000115 RID: 277
		private static int _ddCount;

		// Token: 0x04000116 RID: 278
		private static int _drCount;

		// Token: 0x04000117 RID: 279
		private static int _fgCount;

		// Token: 0x04000118 RID: 280
		private static readonly List<string> _rolePlayers = new List<string>();

		// Token: 0x04000119 RID: 281
		private static int _scpTargets;

		// Token: 0x0400011A RID: 282
		private static readonly List<RoleTypeId> _roleTypeIds = new List<RoleTypeId>();
	}
}
