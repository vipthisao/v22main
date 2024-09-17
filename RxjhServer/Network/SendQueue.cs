using System;
using System.Collections.Generic;

namespace RxjhServer.Network
{
	// Token: 0x02000142 RID: 322
	public class SendQueue : IDisposable
	{
		// Token: 0x06001C26 RID: 7206 RVA: 0x00009128 File Offset: 0x00007328
		static SendQueue()
		{
			SendQueue.old_acctor_mc();
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x00217C60 File Offset: 0x00215E60
		public static byte[] AcquireBuffer()
		{
			return SendQueue.m_UnusedBuffers.eval_c();
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00217C7C File Offset: 0x00215E7C
		public SendQueue.Gram CheckFlushReady()
		{
			SendQueue.Gram gram = null;
			bool flag = this._pending.Count == 0 && this._buffered != null;
			if (flag)
			{
				gram = this._buffered;
				this._pending.Enqueue(this._buffered);
				this._buffered = null;
			}
			return gram;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00217CD0 File Offset: 0x00215ED0
		public void Clear()
		{
			bool flag = this._buffered != null;
			if (flag)
			{
				this._buffered.Release();
				this._buffered = null;
			}
			while (this._pending.Count > 0)
			{
				bool flag2 = World.jlMsg == 1;
				if (flag2)
				{
					Form1.WriteLine(0, "Clear");
				}
				this._pending.Dequeue().Release();
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00217D44 File Offset: 0x00215F44
		public SendQueue.Gram Dequeue()
		{
			SendQueue.Gram gram = null;
			bool flag = this._pending.Count > 0;
			if (flag)
			{
				this._pending.Dequeue().Release();
				bool flag2 = this._pending.Count > 0;
				if (flag2)
				{
					gram = this._pending.Peek();
				}
			}
			return gram;
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x00009131 File Offset: 0x00007331
		public void Dispose()
		{
			this._pending.Clear();
			this._pending = null;
			this._buffered = null;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x00217DA0 File Offset: 0x00215FA0
		public SendQueue.Gram Enqueue(byte[] buffer, int length)
		{
			return this.Enqueue(buffer, 0, length);
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00217DBC File Offset: 0x00215FBC
		public SendQueue.Gram Enqueue(byte[] buffer, int offset, int length)
		{
			bool flag = buffer == null;
			if (flag)
			{
				throw new ArgumentNullException("buffer");
			}
			bool flag2 = offset < 0 || offset >= buffer.Length;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("offset", offset, "Offset must be greater than or equal to zero and less than the size of the buffer.");
			}
			bool flag3 = length < 0 || length > buffer.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("length", length, "Length cannot be less than zero or greater than the size of the buffer.");
			}
			bool flag4 = buffer.Length - offset < length;
			if (flag4)
			{
				throw new ArgumentException("Offset and length do not point to a valid segment within the buffer.");
			}
			int num = this._pending.Count * SendQueue.m_CoalesceBufferSize + ((this._buffered == null) ? 0 : this._buffered.Length);
			bool flag5 = num + length > 3072000;
			if (flag5)
			{
				throw new CapacityExceededException();
			}
			SendQueue.Gram gram = null;
			while (length > 0)
			{
				bool flag6 = World.jlMsg == 1;
				if (flag6)
				{
				}
				bool flag7 = this._buffered == null;
				if (flag7)
				{
					this._buffered = SendQueue.Gram.Acquire();
				}
				int num2 = this._buffered.Write(buffer, offset, length);
				offset += num2;
				length -= num2;
				bool isFull = this._buffered.IsFull;
				if (isFull)
				{
					bool flag8 = this._pending.Count == 0;
					if (flag8)
					{
						gram = this._buffered;
					}
					this._pending.Enqueue(this._buffered);
					this._buffered = null;
				}
			}
			return gram;
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00217F3C File Offset: 0x0021613C
		public int getpendingCount()
		{
			int num = 0;
			foreach (SendQueue.Gram gram in this._pending)
			{
				num += gram.Length;
			}
			return num;
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0000914E File Offset: 0x0000734E
		private static void old_acctor_mc()
		{
			SendQueue.m_CoalesceBufferSize = 1024;
			SendQueue.m_UnusedBuffers = new BufferPool("Coalesced", 2048, SendQueue.m_CoalesceBufferSize);
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00217FA0 File Offset: 0x002161A0
		public static void ReleaseBuffer(byte[] buffer)
		{
			bool flag = buffer != null && buffer.Length == SendQueue.m_CoalesceBufferSize;
			if (flag)
			{
				SendQueue.m_UnusedBuffers.ReleaseBuffer(buffer);
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x00217FD0 File Offset: 0x002161D0
		// (set) Token: 0x06001C32 RID: 7218 RVA: 0x00217FE8 File Offset: 0x002161E8
		public static int CoalesceBufferSize
		{
			get
			{
				return SendQueue.m_CoalesceBufferSize;
			}
			set
			{
				bool flag = SendQueue.m_CoalesceBufferSize != value;
				if (flag)
				{
					bool flag2 = SendQueue.m_UnusedBuffers != null;
					if (flag2)
					{
						SendQueue.m_UnusedBuffers.Free();
					}
					SendQueue.m_CoalesceBufferSize = value;
					SendQueue.m_UnusedBuffers = new BufferPool("Coalesced", 2048, SendQueue.m_CoalesceBufferSize);
				}
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001C33 RID: 7219 RVA: 0x00218040 File Offset: 0x00216240
		public int GetpendingConn
		{
			get
			{
				return this._pending.Count;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x00218060 File Offset: 0x00216260
		public bool IsEmpty
		{
			get
			{
				return this._pending.Count == 0 && this._buffered == null;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001C35 RID: 7221 RVA: 0x0021808C File Offset: 0x0021628C
		public bool IsFlushReady
		{
			get
			{
				return this._pending.Count == 0 && this._buffered != null;
			}
		}

		// Token: 0x040014CE RID: 5326
		private const int PendingCap = 3072000;

		// Token: 0x040014CF RID: 5327
		private static int m_CoalesceBufferSize;

		// Token: 0x040014D0 RID: 5328
		private static BufferPool m_UnusedBuffers;

		// Token: 0x040014D1 RID: 5329
		private Queue<SendQueue.Gram> _pending = new Queue<SendQueue.Gram>();

		// Token: 0x040014D2 RID: 5330
		private SendQueue.Gram _buffered;

		// Token: 0x02000143 RID: 323
		public class Gram
		{
			// Token: 0x06001C37 RID: 7223 RVA: 0x00009188 File Offset: 0x00007388
			static Gram()
			{
				SendQueue.Gram.old_acctor_mc();
			}

			// Token: 0x06001C38 RID: 7224 RVA: 0x0000344D File Offset: 0x0000164D
			private Gram()
			{
			}

			// Token: 0x06001C39 RID: 7225 RVA: 0x002180B8 File Offset: 0x002162B8
			public static SendQueue.Gram Acquire()
			{
				Stack<SendQueue.Gram> pool = SendQueue.Gram._pool;
				Stack<SendQueue.Gram> stack = pool;
				SendQueue.Gram gram2;
				lock (stack)
				{
					bool flag = SendQueue.Gram._pool.Count > 0;
					SendQueue.Gram gram;
					if (flag)
					{
						gram = SendQueue.Gram._pool.Pop();
					}
					else
					{
						gram = new SendQueue.Gram();
					}
					gram._buffer = SendQueue.AcquireBuffer();
					gram._length = 0;
					gram2 = gram;
				}
				return gram2;
			}

			// Token: 0x06001C3A RID: 7226 RVA: 0x00009191 File Offset: 0x00007391
			private static void old_acctor_mc()
			{
				SendQueue.Gram._pool = new Stack<SendQueue.Gram>();
			}

			// Token: 0x06001C3B RID: 7227 RVA: 0x00218138 File Offset: 0x00216338
			public void Release()
			{
				Stack<SendQueue.Gram> pool = SendQueue.Gram._pool;
				Stack<SendQueue.Gram> stack = pool;
				lock (stack)
				{
					SendQueue.Gram._pool.Push(this);
					SendQueue.ReleaseBuffer(this._buffer);
				}
			}

			// Token: 0x06001C3C RID: 7228 RVA: 0x0021818C File Offset: 0x0021638C
			public int Write(byte[] buffer, int offset, int length)
			{
				int num = Math.Min(length, this.Available);
				global::System.Buffer.BlockCopy(buffer, offset, this._buffer, this._length, num);
				this._length += num;
				return num;
			}

			// Token: 0x17000809 RID: 2057
			// (get) Token: 0x06001C3D RID: 7229 RVA: 0x002181D0 File Offset: 0x002163D0
			public int Available
			{
				get
				{
					return this._buffer.Length - this._length;
				}
			}

			// Token: 0x1700080A RID: 2058
			// (get) Token: 0x06001C3E RID: 7230 RVA: 0x002181F4 File Offset: 0x002163F4
			public byte[] Buffer
			{
				get
				{
					return this._buffer;
				}
			}

			// Token: 0x1700080B RID: 2059
			// (get) Token: 0x06001C3F RID: 7231 RVA: 0x0021820C File Offset: 0x0021640C
			public bool IsFull
			{
				get
				{
					return this._length <= this._buffer.Length;
				}
			}

			// Token: 0x1700080C RID: 2060
			// (get) Token: 0x06001C40 RID: 7232 RVA: 0x00218234 File Offset: 0x00216434
			public int Length
			{
				get
				{
					return this._length;
				}
			}

			// Token: 0x040014D3 RID: 5331
			private static Stack<SendQueue.Gram> _pool;

			// Token: 0x040014D4 RID: 5332
			private byte[] _buffer;

			// Token: 0x040014D5 RID: 5333
			private int _length;
		}
	}
}
