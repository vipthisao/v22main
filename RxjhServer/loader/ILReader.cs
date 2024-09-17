using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
	// Token: 0x02000191 RID: 401
	public sealed class ILReader : IEnumerable<GClass1>, IEnumerable
	{
		// Token: 0x06001E96 RID: 7830 RVA: 0x00223878 File Offset: 0x00221A78
		static ILReader()
		{
			FieldInfo[] fields = typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				OpCode opCode = (OpCode)fieldInfo.GetValue(null);
				ushort num = (ushort)opCode.Value;
				bool flag = num < 256;
				if (flag)
				{
					ILReader.s_OneByteOpCodes[(int)num] = opCode;
				}
				else
				{
					bool flag2 = (num & 65280) == 65024;
					if (flag2)
					{
						ILReader.s_TwoByteOpCodes[(int)(num & 255)] = opCode;
					}
				}
			}
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x00223950 File Offset: 0x00221B50
		public ILReader(MethodBase method, byte[] code)
		{
			bool flag = method == null;
			if (flag)
			{
				throw new ArgumentNullException("method");
			}
			Type type = method.GetType();
			bool flag2 = type != ILReader.s_runtimeMethodInfoType && type != ILReader.s_runtimeConstructorInfoType;
			if (flag2)
			{
				throw new ArgumentException("method must be RuntimeMethodInfo or RuntimeConstructorInfo for this constructor.");
			}
			this.m_ilProvider = new MethodBaseILProvider(method);
			this.m_resolver = new ModuleScopeTokenResolver(method);
			this.m_byteArray = new byte[code.Length];
			Array.Copy(code, this.m_byteArray, code.Length);
			this.m_position = 0;
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x002239E4 File Offset: 0x00221BE4
		public ILReader(GInterface1 ilProvider, GInterface2 tokenResolver)
		{
			bool flag = ilProvider == null;
			if (flag)
			{
				throw new ArgumentNullException("ilProvider");
			}
			this.m_resolver = tokenResolver;
			this.m_ilProvider = ilProvider;
			this.m_position = 0;
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x00009B0A File Offset: 0x00007D0A
		public IEnumerator<GClass1> GetEnumerator()
		{
			while (this.m_position < this.m_byteArray.Length)
			{
				yield return this.Next();
			}
			this.m_position = 0;
			yield break;
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x00223A24 File Offset: 0x00221C24
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x00223A3C File Offset: 0x00221C3C
		private GClass1 Next()
		{
			int position = this.m_position;
			OpCode opCode = OpCodes.Nop;
			byte b = this.ReadByte();
			bool flag = b != 254;
			if (flag)
			{
				opCode = ILReader.s_OneByteOpCodes[(int)b];
			}
			else
			{
				b = this.ReadByte();
				opCode = ILReader.s_TwoByteOpCodes[(int)b];
			}
			switch (opCode.OperandType)
			{
			case OperandType.InlineBrTarget:
			{
				int num = this.ReadInt32();
				return new GClass3(position, opCode, num);
			}
			case OperandType.InlineField:
			{
				int num2 = this.ReadInt32();
				return new GClass11(this.m_resolver, position, opCode, num2);
			}
			case OperandType.InlineI:
			{
				int num3 = this.ReadInt32();
				return new GClass6(position, opCode, num3);
			}
			case OperandType.InlineI8:
			{
				long num4 = this.ReadInt64();
				return new GClass7(position, opCode, num4);
			}
			case OperandType.InlineMethod:
			{
				int num5 = this.ReadInt32();
				return new GClass12(position, opCode, num5, this.m_resolver);
			}
			case OperandType.InlineNone:
				return new GClass2(position, opCode);
			case OperandType.InlineR:
			{
				double num6 = this.ReadDouble();
				return new GClass9(position, opCode, num6);
			}
			case OperandType.InlineSig:
			{
				int num7 = this.ReadInt32();
				return new GClass14(position, opCode, num7, this.m_resolver);
			}
			case OperandType.InlineString:
			{
				int num8 = this.ReadInt32();
				return new GClass16(position, opCode, num8, this.m_resolver);
			}
			case OperandType.InlineSwitch:
			{
				int num9 = this.ReadInt32();
				int[] array = new int[num9];
				for (int i = 0; i < num9; i++)
				{
					array[i] = this.ReadInt32();
				}
				return new GClass5(position, opCode, array);
			}
			case OperandType.InlineTok:
			{
				int num10 = this.ReadInt32();
				return new GClass15(position, opCode, num10, this.m_resolver);
			}
			case OperandType.InlineType:
			{
				int num11 = this.ReadInt32();
				return new GClass13(position, opCode, num11, this.m_resolver);
			}
			case OperandType.InlineVar:
			{
				ushort num12 = this.ReadUInt16();
				return new GClass17(position, opCode, num12);
			}
			case OperandType.ShortInlineBrTarget:
			{
				sbyte b2 = this.ReadSByte();
				return new GClass4(position, opCode, b2);
			}
			case OperandType.ShortInlineI:
			{
				byte b3 = this.ReadByte();
				return new GClass8(position, opCode, b3);
			}
			case OperandType.ShortInlineR:
			{
				float num13 = this.ReadSingle();
				return new GClass10(position, opCode, num13);
			}
			case OperandType.ShortInlineVar:
			{
				byte b4 = this.ReadByte();
				return new GClass18(position, opCode, b4);
			}
			}
			throw new BadImageFormatException("unexpected OperandType " + opCode.OperandType.ToString());
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x00223D00 File Offset: 0x00221F00
		public void Accept(GClass0 visitor)
		{
			bool flag = visitor == null;
			if (flag)
			{
				throw new ArgumentNullException("argument 'visitor' can not be null");
			}
			foreach (GClass1 gclass in this)
			{
				gclass.Accept(visitor);
			}
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x00223D64 File Offset: 0x00221F64
		private byte ReadByte()
		{
			byte[] byteArray = this.m_byteArray;
			int position = this.m_position;
			this.m_position = position + 1;
			return byteArray[position];
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x00223D90 File Offset: 0x00221F90
		private sbyte ReadSByte()
		{
			return (sbyte)this.ReadByte();
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x00223DAC File Offset: 0x00221FAC
		private ushort ReadUInt16()
		{
			int position = this.m_position;
			this.m_position += 2;
			return BitConverter.ToUInt16(this.m_byteArray, position);
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x00223DE0 File Offset: 0x00221FE0
		private uint ReadUInt32()
		{
			int position = this.m_position;
			this.m_position += 4;
			return BitConverter.ToUInt32(this.m_byteArray, position);
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x00223E14 File Offset: 0x00222014
		private ulong ReadUInt64()
		{
			int position = this.m_position;
			this.m_position += 8;
			return BitConverter.ToUInt64(this.m_byteArray, position);
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x00223E48 File Offset: 0x00222048
		private int ReadInt32()
		{
			int position = this.m_position;
			this.m_position += 4;
			return BitConverter.ToInt32(this.m_byteArray, position);
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00223E7C File Offset: 0x0022207C
		private long ReadInt64()
		{
			int position = this.m_position;
			this.m_position += 8;
			return BitConverter.ToInt64(this.m_byteArray, position);
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x00223EB0 File Offset: 0x002220B0
		private float ReadSingle()
		{
			int position = this.m_position;
			this.m_position += 4;
			return BitConverter.ToSingle(this.m_byteArray, position);
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x00223EE4 File Offset: 0x002220E4
		private double ReadDouble()
		{
			int position = this.m_position;
			this.m_position += 8;
			return BitConverter.ToDouble(this.m_byteArray, position);
		}

		// Token: 0x040015F6 RID: 5622
		private static Type s_runtimeMethodInfoType = Type.GetType("System.Reflection.RuntimeMethodInfo");

		// Token: 0x040015F7 RID: 5623
		private static Type s_runtimeConstructorInfoType = Type.GetType("System.Reflection.RuntimeConstructorInfo");

		// Token: 0x040015F8 RID: 5624
		private static OpCode[] s_OneByteOpCodes = new OpCode[256];

		// Token: 0x040015F9 RID: 5625
		private static OpCode[] s_TwoByteOpCodes = new OpCode[256];

		// Token: 0x040015FA RID: 5626
		private int m_position;

		// Token: 0x040015FB RID: 5627
		private GInterface2 m_resolver;

		// Token: 0x040015FC RID: 5628
		private GInterface1 m_ilProvider;

		// Token: 0x040015FD RID: 5629
		private byte[] m_byteArray;
	}
}
