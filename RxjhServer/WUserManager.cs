using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace RxjhServer
{
	// Token: 0x020000EB RID: 235
	public class WUserManager<TUser> where TUser : IWUser<string>, new()
	{
		// Token: 0x0600148C RID: 5260 RVA: 0x001E6FD4 File Offset: 0x001E51D4
		public static void Init(int maxUsers)
		{
			bool initialized = WUserManager<TUser>._initialized;
			if (initialized)
			{
				throw new ApplicationException("alread inited");
			}
			WUserManager<TUser>._userManager = new WUserManager<TUser>();
			WUserManager<TUser>._userManager._maxUsers = maxUsers;
			WUserManager<TUser>._userManager._users = new Dictionary<int, TUser>(maxUsers);
			for (int i = 0; i < maxUsers; i++)
			{
				Dictionary<int, TUser> users = WUserManager<TUser>._userManager._users;
				int num = i;
				TUser tuser = new TUser();
				tuser.Index = i;
				users[num] = tuser;
			}
			new Thread(new ParameterizedThreadStart(WUserManager<TUser>.threadProce))
			{
				Name = "user manager clearner",
				IsBackground = true,
				Priority = ThreadPriority.Highest
			}.Start();
			WUserManager<TUser>._initialized = true;
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x001E709C File Offset: 0x001E529C
		private static void threadProce(object State)
		{
			try
			{
				for (;;)
				{
					foreach (TUser tuser in WUserManager<TUser>._userManager._users.Values)
					{
						TUser tuser2 = tuser;
						using (tuser2.ReadLock)
						{
							bool flag = !tuser2.Invalid;
							if (flag)
							{
								using (tuser2.UpdateLock)
								{
									bool flag2 = DateTime.Now - tuser2.Timestamp > TimeSpan.FromMinutes(3.0);
									if (flag2)
									{
										using (tuser2.WriteLock)
										{
											tuser2.Invalid = true;
										}
									}
								}
							}
						}
					}
					Thread.Sleep(TimeSpan.FromMinutes(1.0));
				}
			}
			catch (Exception ex)
			{
				Trace.TraceError(string.Format("user manager clear error:", ex));
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x001E725C File Offset: 0x001E545C
		public static WUserManager<TUser> GetInstance()
		{
			bool flag = !WUserManager<TUser>._initialized;
			if (flag)
			{
				throw new ApplicationException("no init");
			}
			return WUserManager<TUser>._userManager;
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x001E7290 File Offset: 0x001E5490
		public TUser GetUser(int index, string credentials)
		{
			bool flag = index >= 0 && index < this._maxUsers;
			TUser tuser;
			if (flag)
			{
				bool flag2 = string.IsNullOrEmpty(credentials);
				if (flag2)
				{
					tuser = default(TUser);
				}
				else
				{
					TUser tuser2 = this._users[index];
					using (tuser2.UpdateLock)
					{
						bool flag3 = !tuser2.Authentication(credentials);
						if (flag3)
						{
							throw new ApplicationException("Authentication failed");
						}
						bool flag4 = !tuser2.Invalid;
						if (flag4)
						{
							using (tuser2.WriteLock)
							{
								ref TUser ptr = ref tuser2;
								if (default(TUser) == null)
								{
									TUser tuser3 = tuser2;
									ptr =  tuser3;
								}
								ptr.Timestamp = DateTime.Now;
								return tuser2;
							}
						}
					}
					tuser = default(TUser);
				}
			}
			else
			{
				tuser = default(TUser);
			}
			return tuser;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x001E73C0 File Offset: 0x001E55C0
		public TUser AddUser()
		{
			for (int i = 0; i < this._maxUsers; i++)
			{
				TUser tuser = this._users[i];
				using (tuser.UpdateLock)
				{
					bool invalid = tuser.Invalid;
					if (invalid)
					{
						using (tuser.WriteLock)
						{
							tuser.Reset();
							tuser.Invalid = false;
							ref TUser ptr = ref tuser;
							if (default(TUser) == null)
							{
								TUser tuser2 = tuser;
								ptr =  tuser2;
							}
							ptr.Timestamp = DateTime.Now;
							return tuser;
						}
					}
				}
			}
			return default(TUser);
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x001E74C4 File Offset: 0x001E56C4
		public bool RemoveUser(int index, string credentials)
		{
			bool flag = index >= 0 && index < this._maxUsers && !string.IsNullOrEmpty(credentials);
			bool flag3;
			if (flag)
			{
				TUser tuser = this._users[index];
				bool flag2 = tuser == null;
				if (flag2)
				{
					flag3 = false;
				}
				else
				{
					using (tuser.WriteLock)
					{
						tuser.Invalid = true;
					}
					flag3 = true;
				}
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x040010AF RID: 4271
		private static volatile bool _initialized;

		// Token: 0x040010B0 RID: 4272
		private static WUserManager<TUser> _userManager;

		// Token: 0x040010B1 RID: 4273
		private Dictionary<int, TUser> _users;

		// Token: 0x040010B2 RID: 4274
		private int _maxUsers;
	}
}
