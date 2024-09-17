using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace RxjhServer
{
	// Token: 0x020000AC RID: 172
	public class Reverser<T> : IComparer<T>
	{
		// Token: 0x060010F3 RID: 4339 RVA: 0x001AB458 File Offset: 0x001A9658
		public Reverser(Type type, string name, ReverserInfo.Direction direction)
		{
			this.type = type;
			this.info.name = name;
			bool flag = direction > ReverserInfo.Direction.ASC;
			if (flag)
			{
				this.info.direction = direction;
			}
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x001AB498 File Offset: 0x001A9698
		public Reverser(string className, string name, ReverserInfo.Direction direction)
		{
			try
			{
				this.type = Type.GetType(className, true);
				this.info.name = name;
				this.info.direction = direction;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x000060A2 File Offset: 0x000042A2
		public Reverser(T t, string name, ReverserInfo.Direction direction)
		{
			this.type = t.GetType();
			this.info.name = name;
			this.info.direction = direction;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x001AB4F4 File Offset: 0x001A96F4
		int IComparer<T>.Compare(T t1, T t2)
		{
			object obj = this.type.InvokeMember(this.info.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, t1, null);
			object obj2 = this.type.InvokeMember(this.info.name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, t2, null);
			bool flag = this.info.direction > ReverserInfo.Direction.ASC;
			if (flag)
			{
				this.Swap(ref obj, ref obj2);
			}
			return new CaseInsensitiveComparer().Compare(obj, obj2);
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x001AB57C File Offset: 0x001A977C
		private void Swap(ref object x, ref object y)
		{
			object obj = x;
			x = y;
			y = obj;
		}

		// Token: 0x04000A9A RID: 2714
		private Type type;

		// Token: 0x04000A9B RID: 2715
		private ReverserInfo info;
	}
}
