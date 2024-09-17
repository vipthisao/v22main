using System;

namespace loader
{
    // Token: 0x02000167 RID: 359
    internal class Class8
    {
        // Token: 0x06001DC1 RID: 7617 RVA: 0x0021FE8C File Offset: 0x0021E08C
        public static void smethod_0(ref Class8.Struct8 struct8_0, byte[] byte_0, int int_0)
        {
            struct8_0.int_0 = 0;
            struct8_0.int_1 = 0;
            struct8_0.m = new byte[256];
            for (int i = 0; i < 256; i++)
            {
                struct8_0.m[i] = (byte)i;
            }
            int num = 0;
            int num2 = 0;
            for (int j = 0; j < 256; j++)
            {
                byte b = struct8_0.m[j];
                num2 = (int)((byte)(num2 + (int)b + (int)byte_0[num]));
                struct8_0.m[j] = struct8_0.m[num2];
                struct8_0.m[num2] = b;
                bool flag = ++num >= int_0;
                if (flag)
                {
                    num = 0;
                }
            }
        }

        // Token: 0x06001DC2 RID: 7618 RVA: 0x0021FF40 File Offset: 0x0021E140
        public static int smethod_1(ref Class8.Struct8 struct8_0, byte[] byte_0, ref byte[] byte_1, int int_0)
        {
            int num = struct8_0.int_0;
            int num2 = struct8_0.int_1;

            // Iterate over each byte in the input byte array
            for (int i = 0; i < int_0; i++)
            {
                // Increment num and num2
                num = (num + 1) & 0xFF;
                num2 = (num2 + struct8_0.m[num]) & 0xFF;

                // Swap values in struct8_0.m array
                byte temp = struct8_0.m[num];
                struct8_0.m[num] = struct8_0.m[num2];
                struct8_0.m[num2] = temp;

                // Calculate the encryption byte and store it in byte_1
                byte_1[i] = (byte)(byte_0[i] ^ struct8_0.m[(struct8_0.m[num] + struct8_0.m[num2]) & 0xFF]);
            }

            // Update the struct8_0 fields
            struct8_0.int_0 = num;
            struct8_0.int_1 = num2;

            return int_0;
        }


        // Token: 0x02000168 RID: 360
        public struct Struct8
        {
            // Token: 0x0400158E RID: 5518
            public int int_0;

            // Token: 0x0400158F RID: 5519
            public int int_1;

            // Token: 0x04001590 RID: 5520
            public byte[] m;
        }
    }
}
