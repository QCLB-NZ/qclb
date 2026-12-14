using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using GameCore;
using Main.Exp.Assignment;
using Main.UI.Entities;
using Main.UI.Enum;
using UnityEngine;

namespace Main.UI.Component
{
	// Token: 0x0200001A RID: 26
	public class Component : MonoBehaviour
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000058F6 File Offset: 0x00003AF6
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000058FE File Offset: 0x00003AFE
		public Player Player { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005907 File Offset: 0x00003B07
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x0000590F File Offset: 0x00003B0F
		private float Counter { get; set; }

		// Token: 0x060000B4 RID: 180 RVA: 0x00005918 File Offset: 0x00003B18
		public void Add(Entity entity)
		{
			bool flag = entity == null;
			if (!flag)
			{
				this._msgList.Add(entity);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005940 File Offset: 0x00003B40
		public void Add(ICollection<Entity> entities)
		{
			bool flag = entities == null;
			if (!flag)
			{
				this._msgList.AddRange(entities);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005968 File Offset: 0x00003B68
		public bool Del(Guid guid)
		{
			return this._msgList.RemoveAll((Entity x) => x.Id == guid) >= 1;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000059A4 File Offset: 0x00003BA4
		public void Del(Predicate<Entity> match)
		{
			this._msgList.RemoveAll(match);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000059B4 File Offset: 0x00003BB4
		public void ClearAll()
		{
			this._msgList.Clear();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000059C4 File Offset: 0x00003BC4
		public void ClearByPosition(PositionEnum position)
		{
			this._msgList.RemoveAll((Entity x) => x.Position == position);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000059F8 File Offset: 0x00003BF8
		private void Update()
		{
			bool flag = this.Player == null || this.Player == Server.Host;
			if (!flag)
			{
				this.Counter += Time.deltaTime;
				bool flag2 = this.Counter < 1f;
				if (!flag2)
				{
					this.Counter = 0f;
					bool flag3 = Round.IsLobby && Component._config.LobbyHint;
					if (flag3)
					{
						string text = "";
						for (int i = 0; i < 17; i++)
						{
							text += "\n";
						}
						short networkTimer = RoundStart.singleton.NetworkTimer;
						ApplicationModel applicationModel = Application.ApplicationModels.FirstOrDefault<ApplicationModel>((ApplicationModel x) => x.Player == this.Player.UserId);
						bool flag4 = applicationModel != null;
						if (flag4)
						{
							text += string.Format("<size=33><color=#ffea41>当前回合已进入人数</color> [{0}] ，<color=#ffea41>距离回合开始还有 [{1}] 秒</color>\n你目前已申请 [ <color=#ff0000>{2}</color> ]  ｜ \n已申请该SCP的玩家数量 [{3}]</size>\n<size=28><color=#3fcbff>拾取某个SCP模型前方的硬币即可自选该SCP\n未自选成功可获1000经验</color></size>", new object[]
							{
								Player.List.Count,
								networkTimer,
								applicationModel.Role.ToString(),
								Application.ApplicationModels.Count<ApplicationModel>((ApplicationModel x) => x.Role == applicationModel.Role)
							});
						}
						else
						{
							text += string.Format("<size=33><color=#ffea41>当前回合已进入人数</color> [{0}] ，<color=#ffea41>距离回合开始还有</color> [{1}] 秒\n你目前 [ <color=#ff0000>未申请SCP</color> ]  ｜ \n<size=28><color=#3fcbff>拾取某个SCP模型前方的硬币即可自选该SCP\n未自选成功可获1000经验</color></size>", Player.List.Count, networkTimer);
						}
						for (int j = 0; j < 10; j++)
						{
							text += "\n";
						}
						this.Player.ShowHint("<voffset=8em><size=70%><line-height=100%>" + text + "</voffset></size>", 1.5f);
					}
					else
					{
						this._msgList.RemoveAll((Entity x) => x.ExistType != ExistType.Neverexpire && x.Endtime <= DateTime.Now);
						try
						{
							string text2 = UiUtility.GenerateRichText(this.Player, this._msgList);
							this.Player.ShowHint(text2, 1.5f);
						}
						catch (Exception ex)
						{
							Log.Error(string.Format("[UI] Component.Update 异常: {0}", ex));
						}
					}
				}
			}
		}

		// Token: 0x0400003F RID: 63
		private static Config _config = MainPlugin.PluginConfig;

		// Token: 0x04000042 RID: 66
		private List<Entity> _msgList = new List<Entity>();
	}
}
