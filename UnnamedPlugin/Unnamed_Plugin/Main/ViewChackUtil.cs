using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CustomPlayerEffects;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using PlayerRoles;
using UnityEngine;

namespace Main
{
	// Token: 0x0200000A RID: 10
	public class ViewChackUtil
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00002EE4 File Offset: 0x000010E4
		public static Player GetPlayerInView(Player player, float maxDistance = 100f, float maxAngle = 60f)
		{
			Player player2 = player;
			bool flag = ((player2 != null) ? player2.CameraTransform : null) == null;
			Player player3;
			if (flag)
			{
				player3 = null;
			}
			else
			{
				Transform cameraTransform = player.CameraTransform;
				Vector3 position = cameraTransform.position;
				Vector3 forward = cameraTransform.forward;
				float num = Mathf.Cos(maxAngle * 0.017453292f);
				Player player4 = null;
				float num2 = float.MaxValue;
				Side side = player.Role.Side;
				IEnumerable<Player> list = Player.List;
				Func<Player, bool> <>9__0;
				Func<Player, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = (Player x) => x != null && x != player && x.IsAlive);
				}
				foreach (Player player5 in list.Where<Player>(func))
				{
					Side side2 = player5.Role.Side;
					RoleTypeId type = player5.Role.Type;
					bool flag2 = type == 7 || type == -1 || side2 == side;
					if (!flag2)
					{
						Vector3 vector = player5.Position + Vector3.up * 0.5f;
						Vector3 vector2 = vector - position;
						float magnitude = vector2.magnitude;
						bool flag3 = magnitude > maxDistance;
						if (!flag3)
						{
							float num3 = Vector3.Dot(forward, vector2.normalized);
							bool flag4 = num3 < num;
							if (!flag4)
							{
								bool flag5 = ViewChackUtil.HasClearLineOfSight(position, vector2, magnitude, player, player5);
								if (flag5)
								{
									float num4 = Mathf.Acos(num3) * 57.29578f;
									bool flag6 = num4 < num2;
									if (flag6)
									{
										num2 = num4;
										player4 = player5;
									}
								}
							}
						}
					}
				}
				player3 = player4;
			}
			return player3;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000030B4 File Offset: 0x000012B4
		private static bool HasClearLineOfSight(Vector3 origin, Vector3 direction, float distance, Player sourcePlayer, Player targetPlayer)
		{
			RaycastHit raycastHit;
			bool flag = Physics.Raycast(origin, direction, ref raycastHit, distance, LayerMask.GetMask(new string[] { "Default", "Player", "Hitbox", "Glass", "Door" }));
			bool flag4;
			if (flag)
			{
				Player player = Player.Get(raycastHit.collider);
				bool flag2 = player == sourcePlayer;
				if (flag2)
				{
					Vector3 vector = raycastHit.point + direction * 0.1f;
					float num = distance - raycastHit.distance - 0.1f;
					bool flag3 = num > 0f;
					flag4 = flag3 && ViewChackUtil.HasClearLineOfSight(vector, direction, num, sourcePlayer, targetPlayer);
				}
				else
				{
					bool flag5 = player == targetPlayer;
					flag4 = flag5;
				}
			}
			else
			{
				flag4 = true;
			}
			return flag4;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003190 File Offset: 0x00001390
		public static Player GetPlayerInViewBatch(Player player, float maxDistance = 100f, float maxAngle = 60f, bool checkInvisible = true, bool checkFpcInvisible = true)
		{
			Player player2 = player;
			bool flag = ((player2 != null) ? player2.CameraTransform : null) == null;
			Player player3;
			if (flag)
			{
				player3 = null;
			}
			else
			{
				Transform cameraTransform = player.CameraTransform;
				Vector3 position = cameraTransform.position;
				Vector3 forward = cameraTransform.forward;
				float num = Mathf.Cos(maxAngle * 0.017453292f);
				List<ValueTuple<Player, float, float>> list = new List<ValueTuple<Player, float, float>>();
				Side side = player.Role.Side;
				IEnumerable<Player> list2 = Player.List;
				Func<Player, bool> <>9__1;
				Func<Player, bool> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (Player x) => x != null && x != player && x.IsAlive);
				}
				foreach (Player player4 in list2.Where<Player>(func))
				{
					bool flag2 = !checkInvisible && player4.IsEffectActive<Invisible>();
					if (!flag2)
					{
						FpcRole fpcRole = player4.Role as FpcRole;
						bool flag3 = fpcRole != null && !checkFpcInvisible && fpcRole.IsInvisible;
						if (!flag3)
						{
							Side side2 = player4.Role.Side;
							RoleTypeId type = player4.Role.Type;
							bool flag4 = type == 7 || type == -1 || side2 == side;
							if (!flag4)
							{
								Vector3 vector = player4.Position + Vector3.up * 0.5f - position;
								float magnitude = vector.magnitude;
								bool flag5 = magnitude <= maxDistance;
								if (flag5)
								{
									float num2 = Vector3.Dot(forward, vector.normalized);
									bool flag6 = num2 >= num;
									if (flag6)
									{
										list.Add(new ValueTuple<Player, float, float>(player4, num2, magnitude));
									}
								}
							}
						}
					}
				}
				list.Sort(([TupleElementNames(new string[] { "player", "dotProduct", "distance" })] ValueTuple<Player, float, float> a, [TupleElementNames(new string[] { "player", "dotProduct", "distance" })] ValueTuple<Player, float, float> b) => b.Item2.CompareTo(a.Item2));
				foreach (ValueTuple<Player, float, float> valueTuple in list)
				{
					Vector3 vector2 = valueTuple.Item1.Position + Vector3.up * 0.5f - position;
					bool flag7 = ViewChackUtil.HasClearLineOfSight(position, vector2, valueTuple.Item3, player, valueTuple.Item1);
					if (flag7)
					{
						return valueTuple.Item1;
					}
				}
				player3 = null;
			}
			return player3;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003444 File Offset: 0x00001644
		public static Player GetPlayerBehindBatch(Player player, float maxDistance = 100f, float backAngle = 120f, bool checkInvisible = true, bool checkFpcInvisible = true)
		{
			Player player2 = player;
			bool flag = ((player2 != null) ? player2.CameraTransform : null) == null;
			Player player3;
			if (flag)
			{
				player3 = null;
			}
			else
			{
				Transform cameraTransform = player.CameraTransform;
				Vector3 position = cameraTransform.position;
				Vector3 forward = cameraTransform.forward;
				float num = Mathf.Cos(backAngle * 0.017453292f);
				List<ValueTuple<Player, float, float>> list = new List<ValueTuple<Player, float, float>>();
				Side side = player.Role.Side;
				IEnumerable<Player> list2 = Player.List;
				Func<Player, bool> <>9__1;
				Func<Player, bool> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (Player x) => x != null && x != player && x.IsAlive);
				}
				foreach (Player player4 in list2.Where<Player>(func))
				{
					bool flag2 = !checkInvisible && player4.IsEffectActive<Invisible>();
					if (!flag2)
					{
						FpcRole fpcRole = player4.Role as FpcRole;
						bool flag3 = fpcRole != null && !checkFpcInvisible && fpcRole.IsInvisible;
						if (!flag3)
						{
							Side side2 = player4.Role.Side;
							RoleTypeId type = player4.Role.Type;
							bool flag4 = type == 7 || type == -1 || side2 == side;
							if (!flag4)
							{
								Vector3 vector = player4.Position + Vector3.up * 0.5f - position;
								float magnitude = vector.magnitude;
								bool flag5 = magnitude <= maxDistance;
								if (flag5)
								{
									float num2 = Vector3.Dot(forward, vector.normalized);
									bool flag6 = num2 <= num;
									if (flag6)
									{
										list.Add(new ValueTuple<Player, float, float>(player4, num2, magnitude));
									}
								}
							}
						}
					}
				}
				list.Sort(([TupleElementNames(new string[] { "player", "dotProduct", "distance" })] ValueTuple<Player, float, float> a, [TupleElementNames(new string[] { "player", "dotProduct", "distance" })] ValueTuple<Player, float, float> b) => a.Item2.CompareTo(b.Item2));
				foreach (ValueTuple<Player, float, float> valueTuple in list)
				{
					Vector3 vector2 = valueTuple.Item1.Position + Vector3.up * 0.5f - position;
					bool flag7 = ViewChackUtil.HasClearLineOfSight(position, vector2, valueTuple.Item3, player, valueTuple.Item1);
					if (flag7)
					{
						return valueTuple.Item1;
					}
				}
				player3 = null;
			}
			return player3;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000036F8 File Offset: 0x000018F8
		public static Player GetPlayerInAngleRange(Player player, float maxDistance = 100f, float minAngle = 0f, float maxAngle = 60f, bool checkFront = true, bool checkBack = false, bool checkInvisible = true, bool checkFpcInvisible = true)
		{
			Player player2 = player;
			bool flag = ((player2 != null) ? player2.CameraTransform : null) == null;
			Player player3;
			if (flag)
			{
				player3 = null;
			}
			else
			{
				Transform cameraTransform = player.CameraTransform;
				Vector3 position = cameraTransform.position;
				Vector3 forward = cameraTransform.forward;
				float num = Mathf.Cos(minAngle * 0.017453292f);
				float num2 = Mathf.Cos(maxAngle * 0.017453292f);
				List<ValueTuple<Player, float, float, bool>> list = new List<ValueTuple<Player, float, float, bool>>();
				Side side = player.Role.Side;
				IEnumerable<Player> list2 = Player.List;
				Func<Player, bool> <>9__1;
				Func<Player, bool> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (Player x) => x != null && x != player && x.IsAlive);
				}
				foreach (Player player4 in list2.Where<Player>(func))
				{
					bool flag2 = !checkInvisible && player4.IsEffectActive<Invisible>();
					if (!flag2)
					{
						FpcRole fpcRole = player4.Role as FpcRole;
						bool flag3 = fpcRole != null && !checkFpcInvisible && fpcRole.IsInvisible;
						if (!flag3)
						{
							Side side2 = player4.Role.Side;
							RoleTypeId type = player4.Role.Type;
							bool flag4 = type == 7 || type == -1 || side2 == side;
							if (!flag4)
							{
								Vector3 vector = player4.Position + Vector3.up * 0.5f - position;
								float magnitude = vector.magnitude;
								bool flag5 = magnitude <= maxDistance;
								if (flag5)
								{
									float num3 = Vector3.Dot(forward, vector.normalized);
									bool flag6 = num3 > 0f;
									bool flag7 = (checkFront && flag6 && num3 >= num2 && num3 <= num) || (checkBack && !flag6 && num3 <= -num && num3 >= -num2);
									bool flag8 = checkBack && !flag6 && num3 <= -num && num3 >= -num2;
									if (flag8)
									{
										flag7 = true;
									}
									bool flag9 = flag7;
									if (flag9)
									{
										list.Add(new ValueTuple<Player, float, float, bool>(player4, num3, magnitude, !flag6));
									}
								}
							}
						}
					}
				}
				list.Sort(delegate([TupleElementNames(new string[] { "player", "dotProduct", "distance", "isBehind" })] ValueTuple<Player, float, float, bool> a, [TupleElementNames(new string[] { "player", "dotProduct", "distance", "isBehind" })] ValueTuple<Player, float, float, bool> b)
				{
					bool flag11 = a.Item4 != b.Item4;
					int num4;
					if (flag11)
					{
						num4 = a.Item4.CompareTo(b.Item4);
					}
					else
					{
						num4 = Math.Abs(b.Item2).CompareTo(Math.Abs(a.Item2));
					}
					return num4;
				});
				foreach (ValueTuple<Player, float, float, bool> valueTuple in list)
				{
					Vector3 vector2 = valueTuple.Item1.Position + Vector3.up * 0.5f - position;
					bool flag10 = ViewChackUtil.HasClearLineOfSight(position, vector2, valueTuple.Item3, player, valueTuple.Item1);
					if (flag10)
					{
						return valueTuple.Item1;
					}
				}
				player3 = null;
			}
			return player3;
		}
	}
}
