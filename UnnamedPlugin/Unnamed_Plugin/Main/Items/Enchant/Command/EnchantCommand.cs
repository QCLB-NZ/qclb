using System;
using CommandSystem;
using Exiled.API.Features;
using Main.Items.Interface.Enchant;

namespace Main.Items.Enchant.Command
{
	// Token: 0x02000047 RID: 71
	[CommandHandler(typeof(RemoteAdminCommandHandler))]
	public class EnchantCommand : ParentCommand
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000B986 File Offset: 0x00009B86
		public override string Command
		{
			get
			{
				return "enchant";
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000B98D File Offset: 0x00009B8D
		public override string[] Aliases
		{
			get
			{
				return Array.Empty<string>();
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000B994 File Offset: 0x00009B94
		public override string Description
		{
			get
			{
				return "为指定玩家的手持物品添加附魔 用法：enchant <附魔名称> [等级] 或 enchant <玩家 ID/名称> <附魔名称> <等级>";
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000B99B File Offset: 0x00009B9B
		public override void LoadGeneratedCommands()
		{
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		protected override bool ExecuteParent(ArraySegment<string> arguments, ICommandSender sender, out string response)
		{
			bool flag = arguments.Count < 1 || arguments.Count > 3;
			bool flag2;
			if (flag)
			{
				response = this.GetHelpMessage();
				flag2 = false;
			}
			else
			{
				int num = 1;
				bool flag3 = arguments.Count <= 2;
				Player player;
				EnchantEnum enchantEnum;
				if (flag3)
				{
					player = Player.Get(sender);
					bool flag4 = player == null;
					if (flag4)
					{
						response = "无法获取命令发送者玩家实体！";
						return false;
					}
					bool flag5 = player.CurrentItem == null;
					if (flag5)
					{
						response = "你必须手持一个物品！";
						return false;
					}
					bool flag6 = !Enum.TryParse<EnchantEnum>(CollectionExtensions.At<string>(arguments, 0), true, out enchantEnum);
					if (flag6)
					{
						response = "无效的附魔名称！可用的附魔：" + this.GetAvailableEnchants();
						return false;
					}
					bool flag7 = arguments.Count == 2 && !int.TryParse(CollectionExtensions.At<string>(arguments, 1), out num);
					if (flag7)
					{
						response = "无效的附魔等级！必须是一个整数！";
						return false;
					}
				}
				else
				{
					player = Player.Get(CollectionExtensions.At<string>(arguments, 0));
					bool flag8 = player == null;
					if (flag8)
					{
						response = "无法找到指定玩家！";
						return false;
					}
					bool flag9 = player.CurrentItem == null;
					if (flag9)
					{
						response = "该玩家没有手持任何物品！";
						return false;
					}
					bool flag10 = !Enum.TryParse<EnchantEnum>(CollectionExtensions.At<string>(arguments, 1), true, out enchantEnum);
					if (flag10)
					{
						response = "无效的附魔名称！可用的附魔：" + this.GetAvailableEnchants();
						return false;
					}
					bool flag11 = !int.TryParse(CollectionExtensions.At<string>(arguments, 2), out num);
					if (flag11)
					{
						response = "无效的附魔等级！必须是一个正整数！";
						return false;
					}
				}
				EnchantBase enchantBase = CustomItemMap.CreateEnchant(enchantEnum, 1);
				bool flag12 = num > enchantBase.MaxLevel;
				if (flag12)
				{
					response = string.Format("附魔等级过大！该附魔等级的最高上限为{0}", enchantBase.MaxLevel);
					flag2 = false;
				}
				else
				{
					bool flag13 = num < enchantBase.MinLevel;
					if (flag13)
					{
						response = string.Format("附魔等级过小！该附魔等级的最高上限为{0}", enchantBase.MinLevel);
						flag2 = false;
					}
					else
					{
						enchantBase.Level = num;
						try
						{
							player.CurrentItem.Enchant(enchantBase, "#FFFFFF");
							response = string.Format("成功为玩家 {0} 的 {1} 添加附魔 [{2}] Lv.{3}！", new object[]
							{
								player.Nickname,
								player.CurrentItem.Type.GetChineseName(),
								enchantBase.Name,
								num
							});
						}
						catch (Exception ex)
						{
							response = "附魔失败：" + ex.Message;
						}
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000BC3C File Offset: 0x00009E3C
		private string GetAvailableEnchants()
		{
			string[] names = Enum.GetNames(typeof(EnchantEnum));
			return string.Join(", ", names);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000BC6C File Offset: 0x00009E6C
		private string GetHelpMessage()
		{
			return "<color=yellow>附魔命令用法：</color>\n1. <color=#00FFFF>enchant <附魔名称> [等级]</color> - 为当前手持物品附魔\n2. <color=#00FFFF>enchant <玩家 ID/名称> <附魔名称> <等级></color> - 为指定玩家的手持物品附魔\n\n<color=yellow>可用附魔：</color>" + this.GetAvailableEnchants() + "\n<color=yellow>示例：</color>\n  enchant 截断 3\n  enchant 2 截断 3";
		}
	}
}
