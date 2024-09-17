using System;
using System.Collections.Generic;

namespace RxjhServer
{
	// Token: 0x02000085 RID: 133
	public class MapClass
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0005384C File Offset: 0x00051A4C
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x000046A1 File Offset: 0x000028A1
		public int MapID
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00053864 File Offset: 0x00051A64
		public static int GetNpcConn()
		{
			int num = 0;
			foreach (MapClass mapClass in World.Map.Values)
			{
				num += mapClass.npcTemplate.Count;
			}
			return num;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000538D0 File Offset: 0x00051AD0
		public static Dictionary<int, NpcClass> GetnpcTemplate(int int_1)
		{
			MapClass mapClass;
			bool flag = World.Map.TryGetValue(int_1, out mapClass);
			Dictionary<int, NpcClass> dictionary;
			if (flag)
			{
				dictionary = mapClass.npcTemplate;
			}
			else
			{
				dictionary = new Dictionary<int, NpcClass>();
			}
			return dictionary;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00053908 File Offset: 0x00051B08
		public static NpcClass GetNpc(int int_1, int int_2)
		{
			MapClass mapClass;
			bool flag = !World.Map.TryGetValue(int_1, out mapClass);
			NpcClass npcClass;
			if (flag)
			{
				npcClass = null;
			}
			else
			{
				NpcClass npcClass2;
				bool flag2 = mapClass.npcTemplate.TryGetValue(int_2, out npcClass2);
				if (flag2)
				{
					npcClass = npcClass2;
				}
				else
				{
					npcClass = null;
				}
			}
			return npcClass;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00053958 File Offset: 0x00051B58
		public static void delnpc(int int_1, int int_2)
		{
			MapClass mapClass;
			bool flag = World.Map.TryGetValue(int_1, out mapClass);
			if (flag)
			{
				mapClass.del(int_2);
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00053984 File Offset: 0x00051B84
		public void del(int int_1)
		{
			using (new Lock(this.npcTemplate, "MapClass-del"))
			{
				this.npcTemplate.Remove(int_1);
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x000539D0 File Offset: 0x00051BD0
		public void add(NpcClass npcClass_0)
		{
			int i = 10001;
			while (i < 30000)
			{
				bool flag = this.npcTemplate.ContainsKey(i);
				if (flag)
				{
					i++;
				}
				else
				{
					npcClass_0.FLD_INDEX = i;
					bool flag2 = !this.npcTemplate.ContainsKey(npcClass_0.FLD_INDEX);
					if (flag2)
					{
						this.npcTemplate.Add(npcClass_0.FLD_INDEX, npcClass_0);
						break;
					}
					break;
				}
			}
		}

		// Token: 0x04000582 RID: 1410
		public Dictionary<int, NpcClass> npcTemplate = new Dictionary<int, NpcClass>();

		// Token: 0x04000583 RID: 1411
		private int int_0;
	}
}
