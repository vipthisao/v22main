using System;
using System.IO;
using System.Text;

namespace RxjhServer.Network
{
	// Token: 0x02000140 RID: 320
	public class SendingClass : IDisposable
	{
		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x00217758 File Offset: 0x00215958
		// (set) Token: 0x06001C12 RID: 7186 RVA: 0x0000905F File Offset: 0x0000725F
		public int InfoType
		{
			get
			{
				return this._InfoType;
			}
			set
			{
				this._InfoType = value;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x00217770 File Offset: 0x00215970
		public int Length
		{
			get
			{
				return (int)(this.m_Stream.Length + 6L);
			}
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00009069 File Offset: 0x00007269
		public void Dispose()
		{
			this.m_Stream = null;
			this.Z_Stream = null;
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x0000907A File Offset: 0x0000727A
		public SendingClass()
		{
			this.m_Buffer = new byte[8];
			this.m_Stream = new MemoryStream();
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x0000909B File Offset: 0x0000729B
		public void Write(byte[] value)
		{
			this.m_Stream.Write(value, 0, value.Length);
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x000090AF File Offset: 0x000072AF
		public void Write(float value)
		{
			this.m_Buffer = BitConverter.GetBytes(value);
			this.m_Stream.Write(this.m_Buffer, 0, 4);
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x000090D2 File Offset: 0x000072D2
		public void Write(int value)
		{
			this.m_Stream.WriteByte((byte)(value & 255));
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x000090D2 File Offset: 0x000072D2
		public void Write1(int value)
		{
			this.m_Stream.WriteByte((byte)(value & 255));
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x000090E9 File Offset: 0x000072E9
		public void Write2(int value)
		{
			this.m_Buffer[0] = (byte)value;
			this.m_Buffer[1] = (byte)(value >> 8);
			this.m_Stream.Write(this.m_Buffer, 0, 2);
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x00217794 File Offset: 0x00215994
		public void Write4(int value)
		{
			this.m_Buffer[0] = (byte)value;
			this.m_Buffer[1] = (byte)(value >> 8);
			this.m_Buffer[2] = (byte)(value >> 16);
			this.m_Buffer[3] = (byte)(value >> 24);
			this.m_Stream.Write(this.m_Buffer, 0, 4);
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x002177E8 File Offset: 0x002159E8
		public void Write4(uint value)
		{
			this.m_Buffer[0] = (byte)value;
			this.m_Buffer[1] = (byte)(value >> 8);
			this.m_Buffer[2] = (byte)(value >> 16);
			this.m_Buffer[3] = (byte)(value >> 24);
			this.m_Stream.Write(this.m_Buffer, 0, 4);
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0021783C File Offset: 0x00215A3C
		public void Write8(long value)
		{
			this.m_Buffer[0] = (byte)value;
			this.m_Buffer[1] = (byte)(value >> 8);
			this.m_Buffer[2] = (byte)(value >> 16);
			this.m_Buffer[3] = (byte)(value >> 24);
			this.m_Buffer[4] = (byte)(value >> 32);
			this.m_Buffer[5] = (byte)(value >> 40);
			this.m_Buffer[6] = (byte)(value >> 48);
			this.m_Buffer[7] = (byte)(value >> 56);
			this.m_Stream.Write(this.m_Buffer, 0, 8);
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0021783C File Offset: 0x00215A3C
		public void Write(long value)
		{
			this.m_Buffer[0] = (byte)value;
			this.m_Buffer[1] = (byte)(value >> 8);
			this.m_Buffer[2] = (byte)(value >> 16);
			this.m_Buffer[3] = (byte)(value >> 24);
			this.m_Buffer[4] = (byte)(value >> 32);
			this.m_Buffer[5] = (byte)(value >> 40);
			this.m_Buffer[6] = (byte)(value >> 48);
			this.m_Buffer[7] = (byte)(value >> 56);
			this.m_Stream.Write(this.m_Buffer, 0, 8);
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x00009116 File Offset: 0x00007316
		public void Write(byte[] buffer, int offset, int size)
		{
			this.m_Stream.Write(buffer, offset, size);
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x002178C4 File Offset: 0x00215AC4
		public void WriteAsciiFixed(string value)
		{
			bool flag = value == null;
			if (flag)
			{
				Console.WriteLine("Network: Attempted to WriteAsciiFixed() with null value");
				value = string.Empty;
			}
			byte[] bytes = Encoding.Default.GetBytes(value);
			this.Write2((int)((byte)bytes.Length));
			this.m_Stream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x00217918 File Offset: 0x00215B18
		public void WriteString(string value, int SoLuong)
		{
			bool flag = value == null;
			if (flag)
			{
				Console.WriteLine("Network: Attempted to WriteAsciiFixed() with null value");
				value = string.Empty;
			}
			byte[] array = new byte[SoLuong];
			byte[] bytes = Encoding.Default.GetBytes(value);
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			this.m_Stream.Write(array, 0, array.Length);
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x00217974 File Offset: 0x00215B74
		public void WriteName(string value)
		{
			bool flag = value == null;
			if (flag)
			{
				value = string.Empty;
			}
			byte[] bytes = Encoding.Default.GetBytes(value);
			byte[] array = new byte[15];
			bool flag2 = bytes.Length <= 15;
			if (flag2)
			{
				Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			}
			else
			{
				Buffer.BlockCopy(bytes, 0, array, 0, 15);
			}
			this.m_Stream.Write(array, 0, array.Length);
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x002179E8 File Offset: 0x00215BE8
		public byte[] ToArray3()
		{
			return this.m_Stream.ToArray();
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x00217A08 File Offset: 0x00215C08
		public byte[] ToArray2(int aa, int wordid)
		{
			this.Z_Stream = new MemoryStream();
			this.m_Buffer[0] = (byte)wordid;
			this.m_Buffer[1] = (byte)(wordid >> 8);
			this.m_Buffer[2] = 0;
			this.m_Buffer[3] = 0;
			this.Z_Stream.Write(this.m_Buffer, 0, 4);
			this.m_Buffer[0] = (byte)(aa >> 8);
			this.m_Buffer[1] = (byte)aa;
			this.Z_Stream.Write(this.m_Buffer, 0, 2);
			this.m_Buffer[0] = (byte)this.m_Stream.Length;
			this.m_Buffer[1] = (byte)(this.m_Stream.Length >> 8);
			this.Z_Stream.Write(this.m_Buffer, 0, 2);
			this.m_Stream.WriteTo(this.Z_Stream);
			return this.Z_Stream.ToArray();
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x00217AE8 File Offset: 0x00215CE8
		public byte[] ToArray(int aa, int wordid)
		{
			this.Z_Stream = new MemoryStream();
			this.Z_Stream.WriteByte(170);
			this.Z_Stream.WriteByte(85);
			this.m_Buffer[0] = (byte)(this.m_Stream.Length + 7L);
			this.m_Buffer[1] = (byte)(this.m_Stream.Length + 7L >> 8);
			this.Z_Stream.Write(this.m_Buffer, 0, 2);
			this.Z_Stream.WriteByte(0);
			this.m_Buffer[0] = (byte)wordid;
			this.m_Buffer[1] = (byte)(wordid >> 8);
			this.Z_Stream.Write(this.m_Buffer, 0, 2);
			this.m_Buffer[0] = (byte)(aa >> 8);
			this.m_Buffer[1] = (byte)aa;
			this.Z_Stream.Write(this.m_Buffer, 0, 2);
			this.m_Buffer[0] = (byte)(this.m_Stream.Length - 8L);
			this.m_Buffer[1] = (byte)(this.m_Stream.Length - 8L >> 8);
			this.Z_Stream.Write(this.m_Buffer, 0, 2);
			this.Z_Stream.Write(new byte[8], 0, 8);
			this.m_Stream.WriteTo(this.Z_Stream);
			this.Z_Stream.WriteByte(85);
			this.Z_Stream.WriteByte(170);
			return this.Z_Stream.ToArray();
		}

		// Token: 0x040014C6 RID: 5318
		private byte[] m_Buffer;

		// Token: 0x040014C7 RID: 5319
		private int _InfoType;

		// Token: 0x040014C8 RID: 5320
		private MemoryStream m_Stream;

		// Token: 0x040014C9 RID: 5321
		private MemoryStream Z_Stream;
	}
}
