using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using CommandSystem;
using HarmonyLib;

namespace InfinityPatch
{
	// Token: 0x02000005 RID: 5
	[CommandHandler(typeof(ClientCommandHandler))]
	public class AcCommand : ICommand
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000026B4 File Offset: 0x000008B4
		public string Command
		{
			get
			{
				return "ac";
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000026CC File Offset: 0x000008CC
		public string[] Aliases
		{
			get
			{
				return new string[0];
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000026E4 File Offset: 0x000008E4
		public string Description
		{
			get
			{
				return ".ac <消息> 转发到QQ群";
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000026FC File Offset: 0x000008FC
		public bool Execute(ArraySegment<string> args, ICommandSender sender, out string r)
		{
			bool flag;
			if (args.Count < 1)
			{
				r = "用法: .ac <消息>";
				flag = false;
			}
			else
			{
				string text = string.Join(" ", args);
				string text2 = "?";
				string steamid = "";
				string roleStr = "Unknown";
				try
				{
					Type type = AccessTools.TypeByName("Exiled.API.Features.Player");
					MethodInfo method = type.GetMethod("Get", new Type[] { typeof(ICommandSender) });
					if (method != null)
					{
						object obj = method.Invoke(null, new object[] { sender });
						if (obj != null)
						{
							PropertyInfo pNick = type.GetProperty("Nickname");
							if (pNick != null)
							{
								object v = pNick.GetValue(obj, null);
								if (v != null) text2 = v as string;
							}
							PropertyInfo pUid = type.GetProperty("UserId");
							if (pUid != null)
							{
								object v = pUid.GetValue(obj, null);
								if (v != null) steamid = v as string;
							}
							PropertyInfo pRole = type.GetProperty("Role");
							if (pRole != null)
							{
								object roleObj = pRole.GetValue(obj, null);
								if (roleObj != null)
								{
									Type roleType = roleObj.GetType();
									PropertyInfo pType = roleType.GetProperty("Type");
									if (pType != null)
									{
										object rt = pType.GetValue(roleObj, null);
										if (rt != null) roleStr = rt.ToString();
									}
								}
							}
						}
					}
				}
				catch
				{
				}
				try
				{
					byte[] bytes = Encoding.UTF8.GetBytes(string.Concat(new string[]
					{
						"{\"player\":\"",
						AcCommand.E(text2),
						"\",\"message\":\"",
						AcCommand.E(text),
						"\",\"steamid\":\"",
						AcCommand.E(steamid),
						"\",\"role\":\"",
						AcCommand.E(roleStr),
						"\"}"
					}));
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:8899/ac/queue");
					httpWebRequest.Method = "POST";
					httpWebRequest.ContentType = "application/json";
					httpWebRequest.Timeout = 5000;
					httpWebRequest.ContentLength = (long)bytes.Length;
					using (Stream requestStream = httpWebRequest.GetRequestStream())
					{
						requestStream.Write(bytes, 0, bytes.Length);
					}
					using (HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse())
					{
						int status = (int)response.StatusCode;
						if (status == 200)
						{
							// Read response
							using (System.IO.StreamReader reader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8))
							{
								string respText = reader.ReadToEnd();
							}
							ServerConsole.AddLog("[AC] " + text2 + ": " + text, ConsoleColor.Cyan);
							r = "已发送到转发队列";
						}
						else
						{
							ServerConsole.AddLog("[AC] " + text2 + " 发送失败 HTTP " + status, ConsoleColor.Red);
							r = "转发服务异常 (HTTP " + status + ")";
							return false;
						}
					}
				}
				catch (WebException ex)
				{
					string errMsg;
					if (ex.Status == WebExceptionStatus.Timeout)
					    errMsg = "连接转发服务超时";
					else if (ex.Status == WebExceptionStatus.ConnectFailure)
					    errMsg = "转发服务未运行(端口8899)";
					else
					    errMsg = "转发失败: " + ex.Status.ToString();
					ServerConsole.AddLog("[AC] " + text2 + " " + errMsg, ConsoleColor.Yellow);
					r = errMsg;
					return false;
				}
				catch (Exception ex2)
				{
					ServerConsole.AddLog("[AC] " + text2 + " 转发异常: " + ex2.Message, ConsoleColor.Yellow);
					r = "转发失败: " + ex2.Message;
					return false;
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002930 File Offset: 0x00000B30
		private static string E(string s)
		{
			return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");
		}
	}
}
