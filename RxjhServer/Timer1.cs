using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000C8 RID: 200
	public class Timer1
	{
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x001B5288 File Offset: 0x001B3488
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x001B52A0 File Offset: 0x001B34A0
		public TimerPriority Priority
		{
			get
			{
				return this.timerPriority_0;
			}
			set
			{
				bool flag = this.timerPriority_0 != value;
				if (flag)
				{
					this.timerPriority_0 = value;
					bool flag2 = this.bool_0;
					if (flag2)
					{
						Timer1.TimerThread.PriorityChange(this, (int)this.timerPriority_0);
					}
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x001B52E0 File Offset: 0x001B34E0
		public DateTime Next
		{
			get
			{
				return this.dateTime_0;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x001B52F8 File Offset: 0x001B34F8
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x00006686 File Offset: 0x00004886
		public TimeSpan Delay
		{
			get
			{
				return this.timeSpan_0;
			}
			set
			{
				this.timeSpan_0 = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x001B5310 File Offset: 0x001B3510
		// (set) Token: 0x06001272 RID: 4722 RVA: 0x00006690 File Offset: 0x00004890
		public TimeSpan Interval
		{
			get
			{
				return this.timeSpan_1;
			}
			set
			{
				this.timeSpan_1 = value;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x001B5328 File Offset: 0x001B3528
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x001B5340 File Offset: 0x001B3540
		public bool Running
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				if (value)
				{
					this.Start();
				}
				else
				{
					this.Stop();
				}
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x001B5368 File Offset: 0x001B3568
		public static Dictionary<string, TimerProfile> Profiles
		{
			get
			{
				return Timer1.m_Profiles;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x001B5380 File Offset: 0x001B3580
		// (set) Token: 0x06001277 RID: 4727 RVA: 0x0000669A File Offset: 0x0000489A
		public static int BreakCount
		{
			get
			{
				return Timer1.int_2;
			}
			set
			{
				Timer1.int_2 = value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x0000C808 File Offset: 0x0000AA08
		public virtual bool DefRegCreation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x001B5398 File Offset: 0x001B3598
		private static string smethod_0(Delegate delegate_0)
		{
			bool flag = delegate_0 == null;
			string text;
			if (flag)
			{
				text = "null";
			}
			else
			{
				text = string.Format("{0}.{1}", delegate_0.Method.DeclaringType.FullName, delegate_0.Method.Name);
			}
			return text;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x000066A3 File Offset: 0x000048A3
		public static void DumpInfo(TextWriter textWriter_0)
		{
			Timer1.TimerThread.DumpInfo(textWriter_0);
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x001B53E8 File Offset: 0x001B35E8
		public TimerProfile GetProfile()
		{
			string text = this.ToString();
			bool flag = text == null;
			if (flag)
			{
				text = "null";
			}
			TimerProfile timerProfile = null;
			Timer1.m_Profiles.TryGetValue(text, out timerProfile);
			bool flag2 = timerProfile == null;
			if (flag2)
			{
				timerProfile = (Timer1.m_Profiles[text] = new TimerProfile());
			}
			return timerProfile;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x001B5448 File Offset: 0x001B3648
		public static void Slice()
		{
			Queue<Timer1> queue = Timer1.m_Queue;
			Queue<Timer1> queue2 = queue;
			lock (queue2)
			{
				Timer1.int_3 = Timer1.m_Queue.Count;
				int num = 0;
				Stopwatch stopwatch = null;
				while (num < Timer1.int_2 && Timer1.m_Queue.Count != 0)
				{
					Timer1 timer = Timer1.m_Queue.Dequeue();
					TimerProfile profile = timer.GetProfile();
					bool flag = profile != null;
					if (flag)
					{
						bool flag2 = stopwatch == null;
						if (flag2)
						{
							stopwatch = Stopwatch.StartNew();
						}
						else
						{
							stopwatch.Start();
						}
					}
					timer.OnTick();
					timer.bool_1 = false;
					num++;
					bool flag3 = profile != null;
					if (flag3)
					{
						profile.RegTicked(stopwatch.Elapsed);
						stopwatch.Reset();
					}
				}
			}
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x000066AD File Offset: 0x000048AD
		public Timer1(TimeSpan timeSpan_2)
			: this(timeSpan_2, TimeSpan.Zero, 1)
		{
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000066BE File Offset: 0x000048BE
		public Timer1(TimeSpan timeSpan_2, TimeSpan timeSpan_3)
			: this(timeSpan_2, timeSpan_3, 0)
		{
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x001B5530 File Offset: 0x001B3730
		public virtual void RegCreation()
		{
			TimerProfile profile = this.GetProfile();
			bool flag = profile != null;
			if (flag)
			{
				profile.RegCreation();
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x001B5558 File Offset: 0x001B3758
		public Timer1(TimeSpan timeSpan_2, TimeSpan timeSpan_3, int int_4)
		{
			this.timeSpan_0 = timeSpan_2;
			this.timeSpan_1 = timeSpan_3;
			this.int_1 = int_4;
			bool defRegCreation = this.DefRegCreation;
			if (defRegCreation)
			{
				this.RegCreation();
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x001B5598 File Offset: 0x001B3798
		public override string ToString()
		{
			return base.GetType().FullName;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x001B55B8 File Offset: 0x001B37B8
		public static TimerPriority ComputePriority(TimeSpan timeSpan_2)
		{
			bool flag = timeSpan_2 >= TimeSpan.FromMinutes(1.0);
			TimerPriority timerPriority;
			if (flag)
			{
				timerPriority = TimerPriority.FiveSeconds;
			}
			else
			{
				bool flag2 = timeSpan_2 >= TimeSpan.FromSeconds(10.0);
				if (flag2)
				{
					timerPriority = TimerPriority.OneSecond;
				}
				else
				{
					bool flag3 = timeSpan_2 >= TimeSpan.FromSeconds(5.0);
					if (flag3)
					{
						timerPriority = TimerPriority.TwoFiftyMS;
					}
					else
					{
						bool flag4 = timeSpan_2 >= TimeSpan.FromSeconds(2.5);
						if (flag4)
						{
							timerPriority = TimerPriority.FiftyMS;
						}
						else
						{
							bool flag5 = timeSpan_2 >= TimeSpan.FromSeconds(1.0);
							if (flag5)
							{
								timerPriority = TimerPriority.TwentyFiveMS;
							}
							else
							{
								bool flag6 = timeSpan_2 >= TimeSpan.FromSeconds(0.5);
								if (flag6)
								{
									timerPriority = TimerPriority.TenMS;
								}
								else
								{
									timerPriority = TimerPriority.EveryTick;
								}
							}
						}
					}
				}
			}
			return timerPriority;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x001B5694 File Offset: 0x001B3894
		public static Timer1 DelayCall(TimeSpan timeSpan_2, TimerCallback timerCallback_0)
		{
			return Timer1.DelayCall(timeSpan_2, TimeSpan.Zero, 1, timerCallback_0);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x001B56B4 File Offset: 0x001B38B4
		public static Timer1 DelayCall(TimeSpan timeSpan_2, TimeSpan timeSpan_3, TimerCallback timerCallback_0)
		{
			return Timer1.DelayCall(timeSpan_2, timeSpan_3, 0, timerCallback_0);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x001B56D0 File Offset: 0x001B38D0
		public static Timer1 DelayCall(TimeSpan timeSpan_2, TimeSpan timeSpan_3, int int_4, TimerCallback timerCallback_0)
		{
			Timer1 timer = new Timer1.DelayCallTimer(timeSpan_2, timeSpan_3, int_4, timerCallback_0);
			bool flag = int_4 == 1;
			if (flag)
			{
				timer.Priority = Timer1.ComputePriority(timeSpan_2);
			}
			else
			{
				timer.Priority = Timer1.ComputePriority(timeSpan_3);
			}
			timer.Start();
			return timer;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x001B571C File Offset: 0x001B391C
		public static Timer1 DelayCall(TimeSpan timeSpan_2, TimerStateCallback timerStateCallback_0, object object_0)
		{
			return Timer1.DelayCall(timeSpan_2, TimeSpan.Zero, 1, timerStateCallback_0, object_0);
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x001B573C File Offset: 0x001B393C
		public static Timer1 DelayCall(TimeSpan timeSpan_2, TimeSpan timeSpan_3, TimerStateCallback timerStateCallback_0, object object_0)
		{
			return Timer1.DelayCall(timeSpan_2, timeSpan_3, 0, timerStateCallback_0, object_0);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x001B5758 File Offset: 0x001B3958
		public static Timer1 DelayCall(TimeSpan timeSpan_2, TimeSpan timeSpan_3, int int_4, TimerStateCallback timerStateCallback_0, object object_0)
		{
			Timer1 timer = new Timer1.DelayStateCallTimer(timeSpan_2, timeSpan_3, int_4, timerStateCallback_0, object_0);
			bool flag = int_4 == 1;
			if (flag)
			{
				timer.Priority = Timer1.ComputePriority(timeSpan_2);
			}
			else
			{
				timer.Priority = Timer1.ComputePriority(timeSpan_3);
			}
			timer.Start();
			return timer;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x001B57A8 File Offset: 0x001B39A8
		public void Start()
		{
			bool flag = !this.bool_0;
			if (flag)
			{
				this.bool_0 = true;
				Timer1.TimerThread.AddTimer(this);
				TimerProfile profile = this.GetProfile();
				bool flag2 = profile != null;
				if (flag2)
				{
					profile.RegStart();
				}
			}
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x001B57EC File Offset: 0x001B39EC
		public void Stop()
		{
			bool flag = this.bool_0;
			if (flag)
			{
				this.bool_0 = false;
				Timer1.TimerThread.RemoveTimer(this);
				TimerProfile profile = this.GetProfile();
				bool flag2 = profile != null;
				if (flag2)
				{
					profile.RegStopped();
				}
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00002F6D File Offset: 0x0000116D
		protected virtual void OnTick()
		{
		}

		// Token: 0x04000BD5 RID: 3029
		private DateTime dateTime_0;

		// Token: 0x04000BD6 RID: 3030
		private TimeSpan timeSpan_0;

		// Token: 0x04000BD7 RID: 3031
		private TimeSpan timeSpan_1;

		// Token: 0x04000BD8 RID: 3032
		private bool bool_0;

		// Token: 0x04000BD9 RID: 3033
		private int int_0;

		// Token: 0x04000BDA RID: 3034
		private int int_1;

		// Token: 0x04000BDB RID: 3035
		private TimerPriority timerPriority_0;

		// Token: 0x04000BDC RID: 3036
		private List<Timer1> m_List;

		// Token: 0x04000BDD RID: 3037
		private static Dictionary<string, TimerProfile> m_Profiles = new Dictionary<string, TimerProfile>();

		// Token: 0x04000BDE RID: 3038
		private static Queue<Timer1> m_Queue = new Queue<Timer1>();

		// Token: 0x04000BDF RID: 3039
		private static int int_2 = 20000;

		// Token: 0x04000BE0 RID: 3040
		private static int int_3;

		// Token: 0x04000BE1 RID: 3041
		private bool bool_1;

		// Token: 0x020000C9 RID: 201
		public class TimerThread
		{
			// Token: 0x0600128D RID: 4749 RVA: 0x001B582C File Offset: 0x001B3A2C
			public static void DumpInfo(TextWriter textWriter_0)
			{
				for (int i = 0; i < 8; i++)
				{
					textWriter_0.WriteLine("Priority: {0}", (TimerPriority)i);
					textWriter_0.WriteLine();
					Dictionary<string, List<Timer1>> dictionary = new Dictionary<string, List<Timer1>>();
					for (int j = 0; j < Timer1.TimerThread.m_Timers[i].Count; j++)
					{
						Timer1 timer = Timer1.TimerThread.m_Timers[i][j];
						string text = timer.ToString();
						List<Timer1> list;
						dictionary.TryGetValue(text, out list);
						bool flag = list == null;
						if (flag)
						{
							list = (dictionary[text] = new List<Timer1>());
						}
						list.Add(timer);
					}
					foreach (KeyValuePair<string, List<Timer1>> keyValuePair in dictionary)
					{
						string key = keyValuePair.Key;
						List<Timer1> value = keyValuePair.Value;
						textWriter_0.WriteLine("Type: {0}; Count: {1}; Percent: {2}%", key, value.Count, (int)(100.0 * ((double)value.Count / (double)Timer1.TimerThread.m_Timers[i].Count)));
					}
					textWriter_0.WriteLine();
					textWriter_0.WriteLine();
				}
			}

			// Token: 0x0600128E RID: 4750 RVA: 0x000066EB File Offset: 0x000048EB
			public static void Change(Timer1 timer_0, int int_0, bool bool_0)
			{
				Timer1.TimerThread.queue_0.Enqueue(Timer1.TimerThread.TimerChangeEntry.GetInstance(timer_0, int_0, bool_0));
			}

			// Token: 0x0600128F RID: 4751 RVA: 0x00006701 File Offset: 0x00004901
			public static void AddTimer(Timer1 timer_0)
			{
				Timer1.TimerThread.Change(timer_0, (int)timer_0.Priority, true);
			}

			// Token: 0x06001290 RID: 4752 RVA: 0x00006712 File Offset: 0x00004912
			public static void PriorityChange(Timer1 timer_0, int int_0)
			{
				Timer1.TimerThread.Change(timer_0, int_0, false);
			}

			// Token: 0x06001291 RID: 4753 RVA: 0x0000671E File Offset: 0x0000491E
			public static void RemoveTimer(Timer1 timer_0)
			{
				Timer1.TimerThread.Change(timer_0, -1, false);
			}

			// Token: 0x06001292 RID: 4754 RVA: 0x001B5980 File Offset: 0x001B3B80
			private static void smethod_0()
			{
				while (Timer1.TimerThread.queue_0.Count > 0)
				{
					Timer1.TimerThread.TimerChangeEntry timerChangeEntry = (Timer1.TimerThread.TimerChangeEntry)Timer1.TimerThread.queue_0.Dequeue();
					Timer1 timer = timerChangeEntry.m_Timer;
					int newIndex = timerChangeEntry.m_NewIndex;
					bool flag = timer.m_List != null;
					if (flag)
					{
						timer.m_List.Remove(timer);
					}
					bool isAdd = timerChangeEntry.m_IsAdd;
					if (isAdd)
					{
						timer.dateTime_0 = DateTime.Now + timer.timeSpan_0;
						timer.int_0 = 0;
					}
					bool flag2 = newIndex >= 0;
					if (flag2)
					{
						timer.m_List = Timer1.TimerThread.m_Timers[newIndex];
						timer.m_List.Add(timer);
					}
					else
					{
						timer.m_List = null;
					}
					timerChangeEntry.Free();
				}
			}

			// Token: 0x06001293 RID: 4755 RVA: 0x001B5A4C File Offset: 0x001B3C4C
			public void TimerMain()
			{
				for (;;)
				{
					Thread.Sleep(10);
					Timer1.TimerThread.smethod_0();
					for (int i = 0; i < Timer1.TimerThread.m_Timers.Length; i++)
					{
						DateTime now = DateTime.Now;
						bool flag = now < Timer1.TimerThread.m_NextPriorities[i];
						if (flag)
						{
							break;
						}
						Timer1.TimerThread.m_NextPriorities[i] = now + Timer1.TimerThread.m_PriorityDelays[i];
						for (int j = 0; j < Timer1.TimerThread.m_Timers[i].Count; j++)
						{
							Timer1 timer = Timer1.TimerThread.m_Timers[i][j];
							bool flag2 = !timer.bool_1 && now > timer.dateTime_0;
							if (flag2)
							{
								timer.bool_1 = true;
								Queue<Timer1> queue = Timer1.m_Queue;
								Queue<Timer1> queue2 = queue;
								lock (queue2)
								{
									Timer1.m_Queue.Enqueue(timer);
								}
								bool flag3 = timer.int_1 != 0;
								bool flag4;
								if (flag3)
								{
									Timer1 timer2 = timer;
									int num = timer2.int_0 + 1;
									timer2.int_0 = num;
									flag4 = num >= timer.int_1;
								}
								else
								{
									flag4 = false;
								}
								bool flag5 = flag4;
								if (flag5)
								{
									timer.Stop();
								}
								else
								{
									timer.dateTime_0 = now + timer.timeSpan_1;
								}
							}
						}
					}
				}
			}

			// Token: 0x04000BE2 RID: 3042
			private static Queue queue_0 = Queue.Synchronized(new Queue());

			// Token: 0x04000BE3 RID: 3043
			private static DateTime[] m_NextPriorities = new DateTime[8];

			// Token: 0x04000BE4 RID: 3044
			private static TimeSpan[] m_PriorityDelays = new TimeSpan[]
			{
				TimeSpan.Zero,
				TimeSpan.FromMilliseconds(10.0),
				TimeSpan.FromMilliseconds(25.0),
				TimeSpan.FromMilliseconds(50.0),
				TimeSpan.FromMilliseconds(250.0),
				TimeSpan.FromSeconds(1.0),
				TimeSpan.FromSeconds(5.0),
				TimeSpan.FromMinutes(1.0)
			};

			// Token: 0x04000BE5 RID: 3045
			private static List<Timer1>[] m_Timers = new List<Timer1>[]
			{
				new List<Timer1>(),
				new List<Timer1>(),
				new List<Timer1>(),
				new List<Timer1>(),
				new List<Timer1>(),
				new List<Timer1>(),
				new List<Timer1>(),
				new List<Timer1>()
			};

			// Token: 0x020000CA RID: 202
			private class TimerChangeEntry
			{
				// Token: 0x06001296 RID: 4758 RVA: 0x0000672A File Offset: 0x0000492A
				private TimerChangeEntry(Timer1 timer_0, int int_0, bool bool_0)
				{
					this.m_Timer = timer_0;
					this.m_NewIndex = int_0;
					this.m_IsAdd = bool_0;
				}

				// Token: 0x06001297 RID: 4759 RVA: 0x00002F6D File Offset: 0x0000116D
				public void Free()
				{
				}

				// Token: 0x06001298 RID: 4760 RVA: 0x001B5CF4 File Offset: 0x001B3EF4
				public static Timer1.TimerThread.TimerChangeEntry GetInstance(Timer1 timer_0, int int_0, bool bool_0)
				{
					bool flag = Timer1.TimerThread.TimerChangeEntry.m_InstancePool.Count > 0;
					Timer1.TimerThread.TimerChangeEntry timerChangeEntry;
					if (flag)
					{
						timerChangeEntry = Timer1.TimerThread.TimerChangeEntry.m_InstancePool.Dequeue();
						bool flag2 = timerChangeEntry == null;
						if (flag2)
						{
							timerChangeEntry = new Timer1.TimerThread.TimerChangeEntry(timer_0, int_0, bool_0);
						}
						else
						{
							timerChangeEntry.m_Timer = timer_0;
							timerChangeEntry.m_NewIndex = int_0;
							timerChangeEntry.m_IsAdd = bool_0;
						}
					}
					else
					{
						timerChangeEntry = new Timer1.TimerThread.TimerChangeEntry(timer_0, int_0, bool_0);
					}
					return timerChangeEntry;
				}

				// Token: 0x04000BE6 RID: 3046
				public Timer1 m_Timer;

				// Token: 0x04000BE7 RID: 3047
				public int m_NewIndex;

				// Token: 0x04000BE8 RID: 3048
				public bool m_IsAdd;

				// Token: 0x04000BE9 RID: 3049
				private static Queue<Timer1.TimerThread.TimerChangeEntry> m_InstancePool = new Queue<Timer1.TimerThread.TimerChangeEntry>();
			}
		}

		// Token: 0x020000CB RID: 203
		private class DelayCallTimer : Timer1
		{
			// Token: 0x17000486 RID: 1158
			// (get) Token: 0x0600129A RID: 4762 RVA: 0x001B5D60 File Offset: 0x001B3F60
			public TimerCallback Callback
			{
				get
				{
					return this.timerCallback_0;
				}
			}

			// Token: 0x17000487 RID: 1159
			// (get) Token: 0x0600129B RID: 4763 RVA: 0x001B5D78 File Offset: 0x001B3F78
			public override bool DefRegCreation
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600129C RID: 4764 RVA: 0x00006755 File Offset: 0x00004955
			public DelayCallTimer(TimeSpan timeSpan_2, TimeSpan timeSpan_3, int int_4, TimerCallback timerCallback_1)
				: base(timeSpan_2, timeSpan_3, int_4)
			{
				this.timerCallback_0 = timerCallback_1;
				this.RegCreation();
			}

			// Token: 0x0600129D RID: 4765 RVA: 0x001B5D8C File Offset: 0x001B3F8C
			protected override void OnTick()
			{
				bool flag = this.timerCallback_0 != null;
				if (flag)
				{
					this.timerCallback_0();
				}
			}

			// Token: 0x0600129E RID: 4766 RVA: 0x001B5DB8 File Offset: 0x001B3FB8
			public override string ToString()
			{
				return string.Format("DelayCallTimer[{0}]", Timer1.smethod_0(this.timerCallback_0));
			}

			// Token: 0x04000BEA RID: 3050
			private TimerCallback timerCallback_0;
		}

		// Token: 0x020000CC RID: 204
		private class DelayStateCallTimer : Timer1
		{
			// Token: 0x17000488 RID: 1160
			// (get) Token: 0x0600129F RID: 4767 RVA: 0x001B5DE0 File Offset: 0x001B3FE0
			public TimerStateCallback Callback
			{
				get
				{
					return this.timerStateCallback_0;
				}
			}

			// Token: 0x17000489 RID: 1161
			// (get) Token: 0x060012A0 RID: 4768 RVA: 0x001B5D78 File Offset: 0x001B3F78
			public override bool DefRegCreation
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060012A1 RID: 4769 RVA: 0x00006771 File Offset: 0x00004971
			public DelayStateCallTimer(TimeSpan timeSpan_2, TimeSpan timeSpan_3, int int_4, TimerStateCallback timerStateCallback_1, object object_0)
				: base(timeSpan_2, timeSpan_3, int_4)
			{
				this.timerStateCallback_0 = timerStateCallback_1;
				this.m_State = object_0;
				this.RegCreation();
			}

			// Token: 0x060012A2 RID: 4770 RVA: 0x001B5DF8 File Offset: 0x001B3FF8
			protected override void OnTick()
			{
				bool flag = this.timerStateCallback_0 != null;
				if (flag)
				{
					this.timerStateCallback_0(this.m_State);
				}
			}

			// Token: 0x060012A3 RID: 4771 RVA: 0x001B5E28 File Offset: 0x001B4028
			public override string ToString()
			{
				return string.Format("DelayStateCall[{0}]", Timer1.smethod_0(this.timerStateCallback_0));
			}

			// Token: 0x04000BEB RID: 3051
			private TimerStateCallback timerStateCallback_0;

			// Token: 0x04000BEC RID: 3052
			private object m_State;
		}
	}
}
