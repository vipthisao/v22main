using System;

namespace RxjhServer.Network
{
	// Token: 0x02000135 RID: 309
	public class ByteQueue : IDisposable
	{
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x00213C5C File Offset: 0x00211E5C
		public int Length
		{
			get
			{
				return this.m_Size;
			}
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x00008EF9 File Offset: 0x000070F9
		public ByteQueue()
		{
			this.m_Buffer = new byte[2048];
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x00008F13 File Offset: 0x00007113
		public void Dispose()
		{
			this.m_Buffer = null;
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x00008F1D File Offset: 0x0000711D
		public void Clear()
		{
			this.m_Head = 0;
			this.m_Tail = 0;
			this.m_Size = 0;
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x00213C74 File Offset: 0x00211E74
		private void SetCapacity(int capacity)
		{
			byte[] array = new byte[capacity];
			bool flag = this.m_Size > 0;
			if (flag)
			{
				bool flag2 = this.m_Head < this.m_Tail;
				if (flag2)
				{
					Buffer.BlockCopy(this.m_Buffer, this.m_Head, array, 0, this.m_Size);
				}
				else
				{
					Buffer.BlockCopy(this.m_Buffer, this.m_Head, array, 0, this.m_Buffer.Length - this.m_Head);
					Buffer.BlockCopy(this.m_Buffer, 0, array, this.m_Buffer.Length - this.m_Head, this.m_Tail);
				}
			}
			this.m_Head = 0;
			this.m_Tail = this.m_Size;
			this.m_Buffer = array;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x00213D2C File Offset: 0x00211F2C
		public byte[] GetPacketID()
		{
			byte[] array = new byte[2];
			byte[] array2;
			try
			{
				Buffer.BlockCopy(this.m_Buffer, this.m_Head + 2, array, 0, 2);
				array2 = array;
			}
			catch (Exception)
			{
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00213D7C File Offset: 0x00211F7C
		public byte GetPacketIDd()
		{
			bool flag = this.m_Size >= 1;
			byte b;
			if (flag)
			{
				b = this.m_Buffer[this.m_Head];
			}
			else
			{
				b = byte.MaxValue;
			}
			return b;
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x00213DBC File Offset: 0x00211FBC
		public int GetPacketLength()
		{
			bool flag = this.m_Size >= 3;
			int num;
			if (flag)
			{
				num = ((int)this.m_Buffer[(this.m_Head + 1) % this.m_Buffer.Length] << 8) | (int)this.m_Buffer[(this.m_Head + 2) % this.m_Buffer.Length];
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x00213E1C File Offset: 0x0021201C
		public int Dequeue(byte[] buffer, int offset, int size)
		{
			bool flag = size > this.m_Size;
			if (flag)
			{
				size = this.m_Size;
			}
			bool flag2 = size == 0;
			int num;
			if (flag2)
			{
				num = 0;
			}
			else
			{
				bool flag3 = this.m_Head < this.m_Tail;
				if (flag3)
				{
					Buffer.BlockCopy(this.m_Buffer, this.m_Head, buffer, offset, size);
				}
				else
				{
					int num2 = this.m_Buffer.Length - this.m_Head;
					bool flag4 = num2 >= size;
					if (flag4)
					{
						Buffer.BlockCopy(this.m_Buffer, this.m_Head, buffer, offset, size);
					}
					else
					{
						Buffer.BlockCopy(this.m_Buffer, this.m_Head, buffer, offset, num2);
						Buffer.BlockCopy(this.m_Buffer, 0, buffer, offset + num2, size - num2);
					}
				}
				this.m_Head = (this.m_Head + size) % this.m_Buffer.Length;
				this.m_Size -= size;
				bool flag5 = this.m_Size == 0;
				if (flag5)
				{
					this.m_Head = 0;
					this.m_Tail = 0;
				}
				num = size;
			}
			return num;
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x00213F34 File Offset: 0x00212134
		public void Enqueue(byte[] buffer, int offset, int size)
		{
			bool flag = this.m_Size + size > this.m_Buffer.Length;
			if (flag)
			{
				this.SetCapacity((this.m_Size + size + 2047) & -2048);
			}
			bool flag2 = this.m_Head < this.m_Tail;
			if (flag2)
			{
				int num = this.m_Buffer.Length - this.m_Tail;
				bool flag3 = num >= size;
				if (flag3)
				{
					Buffer.BlockCopy(buffer, offset, this.m_Buffer, this.m_Tail, size);
				}
				else
				{
					Buffer.BlockCopy(buffer, offset, this.m_Buffer, this.m_Tail, num);
					Buffer.BlockCopy(buffer, offset + num, this.m_Buffer, 0, size - num);
				}
			}
			else
			{
				Buffer.BlockCopy(buffer, offset, this.m_Buffer, this.m_Tail, size);
			}
			this.m_Tail = (this.m_Tail + size) % this.m_Buffer.Length;
			this.m_Size += size;
		}

		// Token: 0x0400148D RID: 5261
		private int m_Head;

		// Token: 0x0400148E RID: 5262
		private int m_Tail;

		// Token: 0x0400148F RID: 5263
		private int m_Size;

		// Token: 0x04001490 RID: 5264
		public byte[] m_Buffer;
	}
}
