using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using MEC;

namespace Main.Function
{
	// Token: 0x02000048 RID: 72
	internal static class DelayedTaskManager
	{
		// Token: 0x060001DC RID: 476 RVA: 0x0000BC9C File Offset: 0x00009E9C
		public static void AddTask(float delay, Action action)
		{
			CoroutineHandle handle = default(CoroutineHandle);
			handle = Timing.CallDelayed(delay, delegate
			{
				try
				{
					action();
				}
				catch (Exception ex)
				{
					Log.Error(string.Format("执行延迟任务时发生错误: {0}", ex));
				}
				finally
				{
					HashSet<CoroutineHandle> hashSet2 = DelayedTaskManager.activeDelayedCalls;
					lock (hashSet2)
					{
						DelayedTaskManager.activeDelayedCalls.Remove(handle);
					}
				}
			});
			HashSet<CoroutineHandle> hashSet = DelayedTaskManager.activeDelayedCalls;
			lock (hashSet)
			{
				DelayedTaskManager.activeDelayedCalls.Add(handle);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000BD1C File Offset: 0x00009F1C
		public static void AddCoroutine(CoroutineHandle coroutine)
		{
			HashSet<CoroutineHandle> hashSet = DelayedTaskManager.activeCoroutines;
			lock (hashSet)
			{
				DelayedTaskManager.activeCoroutines.Add(coroutine);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000BD68 File Offset: 0x00009F68
		public static void RemoveCoroutine(CoroutineHandle coroutine)
		{
			HashSet<CoroutineHandle> hashSet = DelayedTaskManager.activeCoroutines;
			lock (hashSet)
			{
				DelayedTaskManager.activeCoroutines.Remove(coroutine);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		public static void CancelAllTasks()
		{
			HashSet<CoroutineHandle> hashSet = DelayedTaskManager.activeDelayedCalls;
			lock (hashSet)
			{
				foreach (CoroutineHandle coroutineHandle in DelayedTaskManager.activeDelayedCalls)
				{
					bool flag2 = Timing.IsRunning(coroutineHandle);
					if (flag2)
					{
						Timing.KillCoroutines(new CoroutineHandle[] { coroutineHandle });
					}
				}
				DelayedTaskManager.activeDelayedCalls.Clear();
			}
			HashSet<CoroutineHandle> hashSet2 = DelayedTaskManager.activeCoroutines;
			lock (hashSet2)
			{
				foreach (CoroutineHandle coroutineHandle2 in DelayedTaskManager.activeCoroutines)
				{
					bool flag4 = Timing.IsRunning(coroutineHandle2);
					if (flag4)
					{
						Timing.KillCoroutines(new CoroutineHandle[] { coroutineHandle2 });
					}
				}
				DelayedTaskManager.activeCoroutines.Clear();
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000BEFC File Offset: 0x0000A0FC
		public static int ActiveTaskCount
		{
			get
			{
				HashSet<CoroutineHandle> hashSet = DelayedTaskManager.activeDelayedCalls;
				int num;
				lock (hashSet)
				{
					HashSet<CoroutineHandle> hashSet2 = DelayedTaskManager.activeCoroutines;
					lock (hashSet2)
					{
						num = DelayedTaskManager.activeDelayedCalls.Count + DelayedTaskManager.activeCoroutines.Count;
					}
				}
				return num;
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000BF7C File Offset: 0x0000A17C
		private static void OnRoundEnded(RoundEndedEventArgs ev)
		{
			DelayedTaskManager.CancelAllTasks();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000BF85 File Offset: 0x0000A185
		public static void Register()
		{
			Event<RoundEndedEventArgs> roundEnded = Server.RoundEnded;
			CustomEventHandler<RoundEndedEventArgs> customEventHandler;
			if ((customEventHandler = DelayedTaskManager.<>O.<0>__OnRoundEnded) == null)
			{
				customEventHandler = (DelayedTaskManager.<>O.<0>__OnRoundEnded = new CustomEventHandler<RoundEndedEventArgs>(DelayedTaskManager.OnRoundEnded));
			}
			Server.RoundEnded = roundEnded + customEventHandler;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000BFB3 File Offset: 0x0000A1B3
		public static void Unregister()
		{
			Event<RoundEndedEventArgs> roundEnded = Server.RoundEnded;
			CustomEventHandler<RoundEndedEventArgs> customEventHandler;
			if ((customEventHandler = DelayedTaskManager.<>O.<0>__OnRoundEnded) == null)
			{
				customEventHandler = (DelayedTaskManager.<>O.<0>__OnRoundEnded = new CustomEventHandler<RoundEndedEventArgs>(DelayedTaskManager.OnRoundEnded));
			}
			Server.RoundEnded = roundEnded - customEventHandler;
		}

		// Token: 0x040000EB RID: 235
		private static readonly HashSet<CoroutineHandle> activeDelayedCalls = new HashSet<CoroutineHandle>();

		// Token: 0x040000EC RID: 236
		private static readonly HashSet<CoroutineHandle> activeCoroutines = new HashSet<CoroutineHandle>();

		// Token: 0x02000084 RID: 132
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040001D2 RID: 466
			public static CustomEventHandler<RoundEndedEventArgs> <0>__OnRoundEnded;
		}
	}
}
