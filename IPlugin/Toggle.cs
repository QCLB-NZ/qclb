using System;
using System.Collections;
using System.Reflection;
using Exiled.API.Features;

namespace InfinityPatch
{
	// Token: 0x02000003 RID: 3
	public static class Toggle
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000022B0 File Offset: 0x000004B0
		public static void All(bool enable)
		{
			try
			{
				object obj = null;
				foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
				{
					if (assembly.GetName().Name == "Exiled.Loader")
					{
						Type type = assembly.GetType("Exiled.Loader.Loader");
						if (type != null)
						{
							PropertyInfo property = type.GetProperty("Plugins", BindingFlags.Static | BindingFlags.Public);
							if (property != null)
							{
								obj = property.GetValue(null);
							}
						}
						break;
					}
				}
				if (obj != null)
				{
					IDictionary dictionary = obj as IDictionary;
					if (dictionary != null)
					{
						foreach (object obj2 in dictionary)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
							try
							{
								object value = dictionaryEntry.Value;
								Type type2 = value.GetType();
								PropertyInfo property2 = type2.GetProperty("Name");
								if (!(property2 == null))
								{
									string text = property2.GetValue(value) as string;
									if (text != null)
									{
										bool flag = false;
										foreach (string text2 in Toggle.TARGETS)
										{
											if (text == text2)
											{
												flag = true;
												break;
											}
										}
										if (flag)
										{
											if (enable)
											{
												// IsEnabled is on Config, not Plugin directly
												PropertyInfo pConfig = type2.GetProperty("Config");
												if (pConfig != null)
												{
													object cfg = pConfig.GetValue(value, null);
													if (cfg != null)
													{
														PropertyInfo pEnabled = cfg.GetType().GetProperty("IsEnabled");
														if (pEnabled != null && pEnabled.CanWrite)
															pEnabled.SetValue(cfg, true, null);
													}
												}
												MethodInfo on = type2.GetMethod("OnEnabled");
												if (on != null) on.Invoke(value, null);
											}
											else
											{
												MethodInfo methodInfo = type2.GetMethod("OnDisabled");
												if (methodInfo != null)
												{
													methodInfo.Invoke(value, null);
												}
											}
											Log.Info("[nzcj] " + (enable ? "ON: " : "OFF: ") + text);
										}
									}
								}
							}
							catch
							{
							}
						}
						// nzcj close 后恢复 UI (AvartaHUD 关闭会连 UI 一起关，这里补回来)
						if (!enable)
						{
							try
							{
								foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
								{
									if (asm.GetName().Name == "NewUI")
									{
										Type uiType = asm.GetType("Avarta.UI.Ui");
										if (uiType != null)
										{
											MethodInfo reg = uiType.GetMethod("Register");
											if (reg != null) reg.Invoke(null, null);
										}
										Type pdmType = asm.GetType("Avarta.UI.Data.PlayerDataManager");
										if (pdmType != null)
										{
											MethodInfo pdmReg = pdmType.GetMethod("Register");
											if (pdmReg != null) pdmReg.Invoke(null, null);
										}
										break;
									}
								}
							}
							catch { }
						}
						Toggle._closed = !enable;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("[nzcj] " + ex.Message);
			}
		}

		// Token: 0x04000003 RID: 3
		public static bool _closed = false;

		// Token: 0x04000004 RID: 4
		// AvartaHUD 在列表中 — close 后立即恢复 UI，只关出生逻辑
		private static readonly string[] TARGETS = new string[] { "AvartaHUD", "Xiuer'sPlugin", "RainbowTags", "Admin Tools", "RoundStartCommand" };
	}
}
