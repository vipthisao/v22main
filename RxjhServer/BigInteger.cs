using System;
namespace RxjhServer
{
    // Token: 0x02000036 RID: 54
    public class BigInteger
    {
        // Token: 0x060002B3 RID: 691 RVA: 0x00003184 File Offset: 0x00001384
        public BigInteger()
        {
            this.data = new uint[70];
            this.dataLength = 1;
        }

        // Token: 0x060002B4 RID: 692 RVA: 0x00017344 File Offset: 0x00015544
        public BigInteger(long long_0)
        {
            this.data = new uint[70];
            long num = long_0;
            this.dataLength = 0;

            // Phần này chia giá trị long thành các phần 32 bit và lưu vào mảng data
            while (long_0 != 0L && this.dataLength < 70)
            {
                this.data[this.dataLength] = (uint)(long_0 & uint.MaxValue); // Lấy 32 bit thấp nhất
                long_0 >>= 32;
                this.dataLength++;
            }

            // Kiểm tra dấu của long_0
            if (num > 0L)
            {
                if (long_0 != 0L || (this.data[69] & 0x80000000U) > 0U)
                {
                    throw new ArithmeticException("Positive overflow in constructor.");
                }
            }
            else if (num < 0L)
            {
                if (long_0 != -1L || (this.data[this.dataLength - 1] & 0x80000000U) == 0U)
                {
                    throw new ArithmeticException("Negative underflow in constructor.");
                }
            }

            // Đảm bảo dataLength không bị 0
            if (this.dataLength == 0)
            {
                this.dataLength = 1;
            }
        }


        // Token: 0x060002B5 RID: 693 RVA: 0x00017434 File Offset: 0x00015634
        public BigInteger(ulong ulong_0)
        {
            this.data = new uint[70];
            this.dataLength = 0;

            // Phần này chia giá trị ulong thành các phần 32 bit và lưu vào mảng data
            while (ulong_0 != 0UL && this.dataLength < 70)
            {
                this.data[this.dataLength] = (uint)(ulong_0 & uint.MaxValue); // Lấy 32 bit thấp nhất
                ulong_0 >>= 32;
                this.dataLength++;
            }

            // Kiểm tra dấu của ulong_0
            if (ulong_0 == 0UL && (this.data[this.dataLength - 1] & 0x80000000U) == 0U)
            {
                // Đảm bảo dataLength không bị 0
                if (this.dataLength == 0)
                {
                    this.dataLength = 1;
                }
            }
            else
            {
                throw new ArithmeticException("Positive overflow in constructor.");
            }
        }


        // Token: 0x060002B6 RID: 694 RVA: 0x000174DC File Offset: 0x000156DC
        public BigInteger(BigInteger bigInteger_0)
        {
            this.data = new uint[70];
            this.dataLength = bigInteger_0.dataLength;
            for (int i = 0; i < this.dataLength; i++)
            {
                this.data[i] = bigInteger_0.data[i];
            }
        }

        // Token: 0x060002B7 RID: 695 RVA: 0x00017534 File Offset: 0x00015734
        public BigInteger(string string_0, int int_0)
        {
            BigInteger bigInteger_ = new BigInteger(1L);
            BigInteger bigInteger = new BigInteger();
            string_0 = string_0.ToUpper().Trim();
            int num = 0;
            bool flag = string_0[0] == '-';
            if (flag)
            {
                num = 1;
            }
            for (int i = string_0.Length - 1; i >= num; i--)
            {
                int num2 = (int)string_0[i];
                num2 = ((num2 < 48 || num2 > 57) ? ((num2 < 65 || num2 > 90) ? 9999999 : (num2 - 65 + 10)) : (num2 - 48));
                bool flag2 = num2 >= int_0;
                if (flag2)
                {
                    throw new ArithmeticException("Invalid string in constructor.");
                }
                bool flag3 = string_0[0] == '-';
                if (flag3)
                {
                    num2 = -num2;
                }
                bigInteger += bigInteger_ * num2;
                bool flag4 = i - 1 >= num;
                if (flag4)
                {
                    bigInteger_ *= int_0;
                }
            }
            bool flag5 = string_0[0] == '-';
            if (flag5)
            {
                bool flag6 = (bigInteger.data[69] & 2147483648U) == 0U;
                if (flag6)
                {
                    throw new ArithmeticException("Negative underflow in constructor.");
                }
            }
            else
            {
                bool flag7 = (bigInteger.data[69] & 2147483648U) > 0U;
                if (flag7)
                {
                    throw new ArithmeticException("Positive overflow in constructor.");
                }
            }
            this.data = new uint[70];
            for (int j = 0; j < bigInteger.dataLength; j++)
            {
                this.data[j] = bigInteger.data[j];
            }
            this.dataLength = bigInteger.dataLength;
        }

        // Token: 0x060002B8 RID: 696 RVA: 0x000176E8 File Offset: 0x000158E8
        public BigInteger(byte[] byte_0)
        {
            this.dataLength = byte_0.Length >> 2;
            int num = byte_0.Length & 3;
            bool flag = num != 0;
            if (flag)
            {
                this.dataLength++;
            }
            bool flag2 = this.dataLength > 70;
            if (flag2)
            {
                throw new ArithmeticException("Byte overflow in constructor.");
            }
            this.data = new uint[70];
            int i = byte_0.Length - 1;
            int num2 = 0;
            while (i >= 3)
            {
                this.data[num2] = (uint)(((int)byte_0[i - 3] << 24) + ((int)byte_0[i - 2] << 16) + ((int)byte_0[i - 1] << 8) + (int)byte_0[i]);
                i -= 4;
                num2++;
            }
            switch (num)
            {
                case 1:
                    this.data[this.dataLength - 1] = (uint)byte_0[0];
                    break;
                case 2:
                    this.data[this.dataLength - 1] = (uint)(((int)byte_0[0] << 8) + (int)byte_0[1]);
                    break;
                case 3:
                    this.data[this.dataLength - 1] = (uint)(((int)byte_0[0] << 16) + ((int)byte_0[1] << 8) + (int)byte_0[2]);
                    break;
            }
            while (this.dataLength > 1 && this.data[this.dataLength - 1] == 0U)
            {
                this.dataLength--;
            }
        }

        // Token: 0x060002B9 RID: 697 RVA: 0x00017838 File Offset: 0x00015A38
        public BigInteger(byte[] byte_0, int int_0)
        {
            this.dataLength = int_0 >> 2;
            int num = int_0 & 3;
            bool flag = num != 0;
            if (flag)
            {
                this.dataLength++;
            }
            bool flag2 = this.dataLength <= 70 && int_0 <= byte_0.Length;
            if (flag2)
            {
                this.data = new uint[70];
                int i = int_0 - 1;
                int num2 = 0;
                while (i >= 3)
                {
                    this.data[num2] = (uint)(((int)byte_0[i - 3] << 24) + ((int)byte_0[i - 2] << 16) + ((int)byte_0[i - 1] << 8) + (int)byte_0[i]);
                    i -= 4;
                    num2++;
                }
                switch (num)
                {
                    case 1:
                        this.data[this.dataLength - 1] = (uint)byte_0[0];
                        break;
                    case 2:
                        this.data[this.dataLength - 1] = (uint)(((int)byte_0[0] << 8) + (int)byte_0[1]);
                        break;
                    case 3:
                        this.data[this.dataLength - 1] = (uint)(((int)byte_0[0] << 16) + ((int)byte_0[1] << 8) + (int)byte_0[2]);
                        break;
                }
                bool flag3 = this.dataLength == 0;
                if (flag3)
                {
                    this.dataLength = 1;
                }
                while (this.dataLength > 1 && this.data[this.dataLength - 1] == 0U)
                {
                    this.dataLength--;
                }
                return;
            }
            throw new ArithmeticException("Byte overflow in constructor.");
        }

        // Token: 0x060002BA RID: 698 RVA: 0x000179B0 File Offset: 0x00015BB0
        public BigInteger(uint[] uint_0)
        {
            this.dataLength = uint_0.Length;
            bool flag = this.dataLength > 70;
            if (flag)
            {
                throw new ArithmeticException("Byte overflow in constructor.");
            }
            this.data = new uint[70];
            int i = this.dataLength - 1;
            int num = 0;
            while (i >= 0)
            {
                this.data[num] = uint_0[i];
                i--;
                num++;
            }
            while (this.dataLength > 1 && this.data[this.dataLength - 1] == 0U)
            {
                this.dataLength--;
            }
        }

        // Token: 0x060002BB RID: 699 RVA: 0x00017A58 File Offset: 0x00015C58
        public static implicit operator BigInteger(long long_0)
        {
            return new BigInteger(long_0);
        }

        // Token: 0x060002BC RID: 700 RVA: 0x00017A70 File Offset: 0x00015C70
        public static implicit operator BigInteger(ulong ulong_0)
        {
            return new BigInteger(ulong_0);
        }

        // Token: 0x060002BD RID: 701 RVA: 0x00017A88 File Offset: 0x00015C88
        public static implicit operator BigInteger(int int_0)
        {
            return new BigInteger((long)int_0);
        }

        // Token: 0x060002BE RID: 702 RVA: 0x00017AA4 File Offset: 0x00015CA4
        public static implicit operator BigInteger(uint uint_0)
        {
            return new BigInteger((ulong)uint_0);
        }

        // Token: 0x060002BF RID: 703 RVA: 0x00017AC0 File Offset: 0x00015CC0
        public static BigInteger operator +(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger = new BigInteger();
            bigInteger.dataLength = Math.Max(bigInteger_0.dataLength, bigInteger_1.dataLength);
            ulong carry = 0UL;

            for (int i = 0; i < bigInteger.dataLength; i++)
            {
                ulong sum = (ulong)bigInteger_0.data[i] + (ulong)bigInteger_1.data[i] + carry;
                bigInteger.data[i] = (uint)(sum & uint.MaxValue);
                carry = sum >> 32;
            }

            if (carry != 0UL && bigInteger.dataLength < 70)
            {
                bigInteger.data[bigInteger.dataLength] = (uint)carry;
                bigInteger.dataLength++;
            }

            // Loại bỏ các số 0 không cần thiết từ phía sau
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }

            return bigInteger;
        }


        // Token: 0x060002C0 RID: 704 RVA: 0x00017C04 File Offset: 0x00015E04
        public static BigInteger operator ++(BigInteger bigInteger_0)
        {
            BigInteger bigInteger = new BigInteger(bigInteger_0);
            ulong carry = 1UL;

            for (int i = 0; i < bigInteger.dataLength; i++)
            {
                ulong sum = (ulong)bigInteger.data[i] + carry;
                bigInteger.data[i] = (uint)(sum & uint.MaxValue);
                carry = sum >> 32;
            }

            if (carry != 0UL && bigInteger.dataLength < 70)
            {
                bigInteger.data[bigInteger.dataLength] = (uint)carry;
                bigInteger.dataLength++;
            }

            // Loại bỏ các số 0 không cần thiết từ phía sau
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }

            // Kiểm tra tràn số dương
            if ((bigInteger_0.data[69] & 2147483648U) == 0U && (bigInteger.data[69] & 2147483648U) != (bigInteger_0.data[69] & 2147483648U))
            {
                throw new ArithmeticException("Overflow in ++.");
            }

            return bigInteger;
        }


        // Token: 0x060002C1 RID: 705 RVA: 0x00017D00 File Offset: 0x00015F00
        public static BigInteger operator -(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger = new BigInteger();
            bigInteger.dataLength = Math.Max(bigInteger_0.dataLength, bigInteger_1.dataLength);
            long borrow = 0L;

            for (int i = 0; i < bigInteger.dataLength; i++)
            {
                long diff = (long)bigInteger_0.data[i] - (long)bigInteger_1.data[i] - borrow;
                bigInteger.data[i] = (uint)(diff & uint.MaxValue);
                borrow = (diff < 0L) ? 1L : 0L;
            }

            if (borrow != 0L)
            {
                // Trường hợp số âm
                for (int j = bigInteger.dataLength; j < 70; j++)
                {
                    bigInteger.data[j] = uint.MaxValue;
                }
                bigInteger.dataLength = 70;
            }

            // Loại bỏ các số 0 không cần thiết từ phía sau
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }

            // Kiểm tra tràn số
            if ((bigInteger_0.data[69] & 2147483648U) != (bigInteger_1.data[69] & 2147483648U) && (bigInteger.data[69] & 2147483648U) != (bigInteger_0.data[69] & 2147483648U))
            {
                throw new ArithmeticException("Overflow in -.");
            }

            return bigInteger;
        }


        // Token: 0x060002C2 RID: 706 RVA: 0x00017E54 File Offset: 0x00016054
        public static BigInteger operator --(BigInteger bigInteger_0)
        {
            BigInteger bigInteger = new BigInteger(bigInteger_0);
            bool borrow = true;
            int num = 0;

            while (borrow && num < 70)
            {
                long value = (long)bigInteger.data[num];
                value -= 1L;
                bigInteger.data[num] = (uint)(value & uint.MaxValue);
                borrow = (value < 0L);
                num++;
            }

            if (num > bigInteger.dataLength)
            {
                bigInteger.dataLength = num;
            }

            // Loại bỏ các số 0 không cần thiết từ phía sau
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }

            // Kiểm tra tràn số
            if ((bigInteger_0.data[69] & 2147483648U) != 0U && (bigInteger.data[69] & 2147483648U) != (bigInteger_0.data[69] & 2147483648U))
            {
                throw new ArithmeticException("Underflow in --.");
            }

            return bigInteger;
        }

        // Token: 0x060002C3 RID: 707 RVA: 0x00017F58 File Offset: 0x00016158
        public static BigInteger operator *(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            int num = 69;
            bool flag = false;
            bool flag2 = false;
            try
            {
                bool flag3 = (bigInteger_0.data[num] & 2147483648U) > 0U;
                if (flag3)
                {
                    flag = true;
                    bigInteger_0 = -bigInteger_0;
                }
                bool flag4 = (bigInteger_1.data[num] & 2147483648U) > 0U;
                if (flag4)
                {
                    flag2 = true;
                    bigInteger_1 = -bigInteger_1;
                }
            }
            catch (Exception)
            {
            }
            BigInteger bigInteger = new BigInteger();
            try
            {
                for (int i = 0; i < bigInteger_0.dataLength; i++)
                {
                    if (bigInteger_0.data[i] > 0U)
                    {
                        ulong carry = 0UL;
                        int j = 0;
                        int k = i;
                        while (j < bigInteger_1.dataLength)
                        {
                            ulong product = (ulong)bigInteger_0.data[i] * (ulong)bigInteger_1.data[j] + (ulong)bigInteger.data[k] + carry;
                            bigInteger.data[k] = (uint)(product & uint.MaxValue);
                            carry = product >> 32;
                            j++;
                            k++;
                        }
                        if (carry > 0UL)
                        {
                            bigInteger.data[i + bigInteger_1.dataLength] = (uint)carry;
                        }
                    }
                }
            }

            catch (Exception)
            {
                throw new ArithmeticException("Multiplication overflow.");
            }
            bigInteger.dataLength = bigInteger_0.dataLength + bigInteger_1.dataLength;
            bool flag7 = bigInteger.dataLength > 70;
            if (flag7)
            {
                bigInteger.dataLength = 70;
            }
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }
            bool flag8 = (bigInteger.data[num] & 2147483648U) > 0U;
            if (flag8)
            {
                bool flag9 = flag != flag2 && bigInteger.data[num] == 2147483648U;
                if (flag9)
                {
                    bool flag10 = bigInteger.dataLength == 1;
                    if (flag10)
                    {
                        return bigInteger;
                    }
                    bool flag11 = true;
                    int num5 = 0;
                    while (num5 < bigInteger.dataLength - 1 && flag11)
                    {
                        bool flag12 = bigInteger.data[num5] > 0U;
                        if (flag12)
                        {
                            flag11 = false;
                        }
                        num5++;
                    }
                    bool flag13 = flag11;
                    if (flag13)
                    {
                        return bigInteger;
                    }
                }
                throw new ArithmeticException("Multiplication overflow.");
            }
            bool flag14 = flag != flag2;
            BigInteger result;
            if (flag14)
            {
                result = -bigInteger;
            }
            else
            {
                result = bigInteger;
            }
            return result;
        }

        // Token: 0x060002C4 RID: 708 RVA: 0x000181DC File Offset: 0x000163DC
        public static BigInteger operator <<(BigInteger bigInteger_0, int int_0)
        {
            BigInteger bigInteger = new BigInteger(bigInteger_0);
            bigInteger.dataLength = BigInteger.smethod_0(bigInteger.data, int_0);
            return bigInteger;
        }

        // Token: 0x060002C5 RID: 709 RVA: 0x00018208 File Offset: 0x00016408
        private static int smethod_0(uint[] uint_0, int int_0)
        {
            int num = 32;
            int num2 = uint_0.Length;

            // Trim leading zero elements
            while (num2 > 1 && uint_0[num2 - 1] == 0U)
            {
                num2--;
            }

            for (int i = int_0; i > 0; i -= num)
            {
                // Adjust the shift amount if it's less than the default bit shift
                if (i < num)
                {
                    num = i;
                }

                ulong carry = 0UL;

                // Perform left shift by the specified amount
                for (int j = 0; j < num2; j++)
                {
                    ulong product = (ulong)uint_0[j] << num;
                    product |= carry;
                    uint_0[j] = (uint)(product & (ulong)uint.MaxValue);
                    carry = product >> 32;
                }

                // Add the carry if present and there's space in the array
                if (carry != 0UL && num2 + 1 <= uint_0.Length)
                {
                    uint_0[num2] = (uint)carry;
                    num2++;
                }
            }

            return num2;
        }


        // Token: 0x060002C6 RID: 710 RVA: 0x000182C8 File Offset: 0x000164C8
        public static BigInteger operator >>(BigInteger bigInteger_0, int int_0)
        {
            BigInteger bigInteger = new BigInteger(bigInteger_0);
            bigInteger.dataLength = BigInteger.smethod_1(bigInteger.data, int_0);
            bool flag = (bigInteger_0.data[69] & 2147483648U) > 0U;
            if (flag)
            {
                for (int i = 69; i >= bigInteger.dataLength; i--)
                {
                    bigInteger.data[i] = uint.MaxValue;
                }
                uint num = 2147483648U;
                int num2 = 0;
                while (num2 < 32 && (bigInteger.data[bigInteger.dataLength - 1] & num) <= 0U)
                {
                    bigInteger.data[bigInteger.dataLength - 1] |= num;
                    num >>= 1;
                    num2++;
                }
                bigInteger.dataLength = 70;
            }
            return bigInteger;
        }

        // Token: 0x060002C7 RID: 711 RVA: 0x00018398 File Offset: 0x00016598
        private static int smethod_1(uint[] uint_0, int int_0)
        {
            int num = 32;
            int num2 = 0;
            int num3 = uint_0.Length;
            while (num3 > 1 && uint_0[num3 - 1] == 0U)
            {
                num3--;
            }
            for (int i = int_0; i > 0; i -= num)
            {
                bool flag = i < num;
                if (flag)
                {
                    num = i;
                    num2 = 32 - num;
                }
                ulong num4 = 0UL;
                for (int j = num3 - 1; j >= 0; j--)
                {
                    ulong num5 = (ulong)uint_0[j] >> num;
                    num5 |= num4;
                    num4 = (ulong)uint_0[j] << num2;
                    uint_0[j] = (uint)num5;
                }
            }
            while (num3 > 1 && uint_0[num3 - 1] == 0U)
            {
                num3--;
            }
            return num3;
        }

        // Token: 0x060002C8 RID: 712 RVA: 0x00018464 File Offset: 0x00016664
        public static BigInteger operator ~(BigInteger bigInteger_0)
        {
            BigInteger bigInteger = new BigInteger(bigInteger_0);
            for (int i = 0; i < 70; i++)
            {
                bigInteger.data[i] = ~bigInteger_0.data[i];
            }
            bigInteger.dataLength = 70;
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }
            return bigInteger;
        }

        // Token: 0x060002C9 RID: 713 RVA: 0x000184E0 File Offset: 0x000166E0
        public static BigInteger operator -(BigInteger bigInteger_0)
        {
            // Kiểm tra xem bigInteger_0 có phải là số 0 không
            bool isZero = bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 0U;

            if (isZero)
            {
                // Nếu là số 0, trả về một BigInteger mới có giá trị 0
                return new BigInteger();
            }
            else
            {
                // Khởi tạo một BigInteger mới từ bigInteger_0
                BigInteger bigInteger = new BigInteger(bigInteger_0);

                // Thực hiện phép đảo bit (bitwise NOT) trên từng phần tử của data
                for (int i = 0; i < 70; i++)
                {
                    bigInteger.data[i] = ~bigInteger_0.data[i];
                }

                // Thêm 1 vào kết quả
                long carry = 1L;
                int index = 0;

                while (carry != 0L && index < 70)
                {
                    long sum = (long)((ulong)bigInteger.data[index]) + carry;
                    bigInteger.data[index] = (uint)(sum & (long)((ulong)uint.MaxValue));
                    carry = sum >> 32;
                    index++;
                }

                // Kiểm tra tràn số
                bool overflow = (bigInteger_0.data[69] & 2147483648U) == (bigInteger.data[69] & 2147483648U);
                if (overflow)
                {
                    throw new ArithmeticException("Overflow in negation.\n");
                }

                // Đặt dataLength cho BigInteger mới
                bigInteger.dataLength = 70;

                // Loại bỏ các phần tử không cần thiết có giá trị là 0
                while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
                {
                    bigInteger.dataLength--;
                }

                return bigInteger;
            }
        }


        // Token: 0x060002CA RID: 714 RVA: 0x00018610 File Offset: 0x00016810
        public static bool operator ==(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            return bigInteger_0.Equals(bigInteger_1);
        }

        // Token: 0x060002CB RID: 715 RVA: 0x0001862C File Offset: 0x0001682C
        public static bool operator !=(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            return !bigInteger_0.Equals(bigInteger_1);
        }

        // Token: 0x060002CC RID: 716 RVA: 0x00018648 File Offset: 0x00016848
        public override bool Equals(object obj)
        {
            BigInteger bigInteger = (BigInteger)obj;
            bool flag = this.dataLength != bigInteger.dataLength;
            bool result;
            if (flag)
            {
                result = false;
            }
            else
            {
                for (int i = 0; i < this.dataLength; i++)
                {
                    bool flag2 = this.data[i] != bigInteger.data[i];
                    if (flag2)
                    {
                        return false;
                    }
                }
                result = true;
            }
            return result;
        }

        // Token: 0x060002CD RID: 717 RVA: 0x000186C0 File Offset: 0x000168C0
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        // Token: 0x060002CE RID: 718 RVA: 0x000186E0 File Offset: 0x000168E0
        public static bool operator >(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            int num = 69;
            bool flag = (bigInteger_0.data[69] & 2147483648U) != 0U && (bigInteger_1.data[num] & 2147483648U) == 0U;
            bool result;
            if (flag)
            {
                result = false;
            }
            else
            {
                bool flag2 = (bigInteger_0.data[num] & 2147483648U) == 0U && (bigInteger_1.data[num] & 2147483648U) > 0U;
                if (flag2)
                {
                    result = true;
                }
                else
                {
                    num = ((bigInteger_0.dataLength > bigInteger_1.dataLength) ? bigInteger_0.dataLength : bigInteger_1.dataLength) - 1;
                    while (num >= 0 && bigInteger_0.data[num] == bigInteger_1.data[num])
                    {
                        num--;
                    }
                    result = (num >= 0 && bigInteger_0.data[num] > bigInteger_1.data[num]);
                }
            }
            return result;
        }

        // Token: 0x060002CF RID: 719 RVA: 0x000187BC File Offset: 0x000169BC
        public static bool operator <(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            int num = 69;
            bool flag = (bigInteger_0.data[69] & 2147483648U) != 0U && (bigInteger_1.data[num] & 2147483648U) == 0U;
            bool result;
            if (flag)
            {
                result = true;
            }
            else
            {
                bool flag2 = (bigInteger_0.data[num] & 2147483648U) == 0U && (bigInteger_1.data[num] & 2147483648U) > 0U;
                if (flag2)
                {
                    result = false;
                }
                else
                {
                    num = ((bigInteger_0.dataLength > bigInteger_1.dataLength) ? bigInteger_0.dataLength : bigInteger_1.dataLength) - 1;
                    while (num >= 0 && bigInteger_0.data[num] == bigInteger_1.data[num])
                    {
                        num--;
                    }
                    result = (num >= 0 && bigInteger_0.data[num] < bigInteger_1.data[num]);
                }
            }
            return result;
        }

        // Token: 0x060002D0 RID: 720 RVA: 0x00018898 File Offset: 0x00016A98
        public static bool operator >=(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            return bigInteger_0.Equals(bigInteger_1) || bigInteger_0 > bigInteger_1;
        }

        // Token: 0x060002D1 RID: 721 RVA: 0x000188C0 File Offset: 0x00016AC0
        public static bool operator <=(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            return bigInteger_0.Equals(bigInteger_1) || bigInteger_0 < bigInteger_1;
        }

        // Token: 0x060002D2 RID: 722 RVA: 0x000188E8 File Offset: 0x00016AE8
        private static void smethod_2(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3)
        {
            uint[] array = new uint[70];
            int num = bigInteger_0.dataLength + 1;
            uint[] array2 = new uint[num];
            uint num2 = 2147483648U;
            uint num3 = bigInteger_1.data[bigInteger_1.dataLength - 1];
            int num4 = 0;
            int num5 = 0;
            while (num2 != 0U && (num3 & num2) == 0U)
            {
                num4++;
                num2 >>= 1;
            }
            for (int i = 0; i < bigInteger_0.dataLength; i++)
            {
                array2[i] = bigInteger_0.data[i];
            }
            BigInteger.smethod_0(array2, num4);
            bigInteger_1 <<= num4;
            int j = num - bigInteger_1.dataLength;
            int num6 = num - 1;
            ulong num7 = (ulong)bigInteger_1.data[bigInteger_1.dataLength - 1];
            ulong num8 = (ulong)bigInteger_1.data[bigInteger_1.dataLength - 2];
            int num9 = bigInteger_1.dataLength + 1;
            uint[] array3 = new uint[num9];
            while (j > 0)
            {
                ulong num10 = ((ulong)array2[num6] << 32) + (ulong)array2[num6 - 1];
                ulong num11 = num10 / num7;
                ulong num12 = num10 % num7;
                bool flag = false;
                while (!flag)
                {
                    flag = true;
                    bool flag2 = num11 == 4294967296UL || num11 * num8 > (num12 << 32) + (ulong)array2[num6 - 2];
                    if (flag2)
                    {
                        num11 -= 1UL;
                        num12 += num7;
                        bool flag3 = num12 < 4294967296UL;
                        if (flag3)
                        {
                            flag = false;
                        }
                    }
                }
                for (int k = 0; k < num9; k++)
                {
                    array3[k] = array2[num6 - k];
                }
                BigInteger bigInteger = new BigInteger(array3);
                BigInteger bigInteger2 = bigInteger_1 * (long)num11;
                while (bigInteger2 > bigInteger)
                {
                    num11 -= 1UL;
                    bigInteger2 -= bigInteger_1;
                }
                BigInteger bigInteger3 = bigInteger - bigInteger2;
                for (int l = 0; l < num9; l++)
                {
                    array2[num6 - l] = bigInteger3.data[bigInteger_1.dataLength - l];
                }
                array[num5++] = (uint)num11;
                num6--;
                j--;
            }
            bigInteger_2.dataLength = num5;
            int m = 0;
            int n = bigInteger_2.dataLength - 1;
            while (n >= 0)
            {
                bigInteger_2.data[m] = array[n];
                n--;
                m++;
            }
            while (m < 70)
            {
                bigInteger_2.data[m] = 0U;
                m++;
            }
            while (bigInteger_2.dataLength > 1 && bigInteger_2.data[bigInteger_2.dataLength - 1] == 0U)
            {
                bigInteger_2.dataLength--;
            }
            bool flag4 = bigInteger_2.dataLength == 0;
            if (flag4)
            {
                bigInteger_2.dataLength = 1;
            }
            bigInteger_3.dataLength = BigInteger.smethod_1(array2, num4);
            for (m = 0; m < bigInteger_3.dataLength; m++)
            {
                bigInteger_3.data[m] = array2[m];
            }
            while (m < 70)
            {
                bigInteger_3.data[m] = 0U;
                m++;
            }
        }

        // Token: 0x060002D3 RID: 723 RVA: 0x00018C28 File Offset: 0x00016E28
        private static void smethod_3(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3)
        {
            uint[] array = new uint[70];
            int num = 0;
            for (int i = 0; i < 70; i++)
            {
                bigInteger_3.data[i] = bigInteger_0.data[i];
            }
            bigInteger_3.dataLength = bigInteger_0.dataLength;
            while (bigInteger_3.dataLength > 1 && bigInteger_3.data[bigInteger_3.dataLength - 1] == 0U)
            {
                bigInteger_3.dataLength--;
            }
            ulong num2 = (ulong)bigInteger_1.data[0];
            int j = bigInteger_3.dataLength - 1;
            ulong num3 = (ulong)bigInteger_3.data[j];
            bool flag = num3 >= num2;
            if (flag)
            {
                ulong num4 = num3 / num2;
                array[num++] = (uint)num4;
                bigInteger_3.data[j] = (uint)(num3 % num2);
            }
            j--;
            while (j >= 0)
            {
                num3 = ((ulong)bigInteger_3.data[j + 1] << 32) + (ulong)bigInteger_3.data[j];
                ulong num5 = num3 / num2;
                array[num++] = (uint)num5;
                bigInteger_3.data[j + 1] = 0U;
                bigInteger_3.data[j--] = (uint)(num3 % num2);
            }
            bigInteger_2.dataLength = num;
            int k = 0;
            int l = bigInteger_2.dataLength - 1;
            while (l >= 0)
            {
                bigInteger_2.data[k] = array[l];
                l--;
                k++;
            }
            while (k < 70)
            {
                bigInteger_2.data[k] = 0U;
                k++;
            }
            while (bigInteger_2.dataLength > 1 && bigInteger_2.data[bigInteger_2.dataLength - 1] == 0U)
            {
                bigInteger_2.dataLength--;
            }
            bool flag2 = bigInteger_2.dataLength == 0;
            if (flag2)
            {
                bigInteger_2.dataLength = 1;
            }
            while (bigInteger_3.dataLength > 1 && bigInteger_3.data[bigInteger_3.dataLength - 1] == 0U)
            {
                bigInteger_3.dataLength--;
            }
        }

        // Token: 0x060002D4 RID: 724 RVA: 0x00018E38 File Offset: 0x00017038
        public static BigInteger operator /(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger = new BigInteger();
            BigInteger bigInteger_2 = new BigInteger();
            int num = 69;
            bool flag = false;
            bool flag2 = false;
            bool flag3 = (bigInteger_0.data[69] & 2147483648U) > 0U;
            if (flag3)
            {
                bigInteger_0 = -bigInteger_0;
                flag2 = true;
            }
            bool flag4 = (bigInteger_1.data[num] & 2147483648U) > 0U;
            if (flag4)
            {
                bigInteger_1 = -bigInteger_1;
                flag = true;
            }
            bool flag5 = bigInteger_0 < bigInteger_1;
            BigInteger result;
            if (flag5)
            {
                result = bigInteger;
            }
            else
            {
                bool flag6 = bigInteger_1.dataLength == 1;
                if (flag6)
                {
                    BigInteger.smethod_3(bigInteger_0, bigInteger_1, bigInteger, bigInteger_2);
                }
                else
                {
                    BigInteger.smethod_2(bigInteger_0, bigInteger_1, bigInteger, bigInteger_2);
                }
                bool flag7 = flag2 != flag;
                if (flag7)
                {
                    result = -bigInteger;
                }
                else
                {
                    result = bigInteger;
                }
            }
            return result;
        }

        // Token: 0x060002D5 RID: 725 RVA: 0x00018F08 File Offset: 0x00017108
        public static BigInteger operator %(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger_2 = new BigInteger();
            BigInteger bigInteger = new BigInteger(bigInteger_0);
            int num = 69;
            bool flag = false;
            bool flag2 = (bigInteger_0.data[69] & 2147483648U) > 0U;
            if (flag2)
            {
                bigInteger_0 = -bigInteger_0;
                flag = true;
            }
            bool flag3 = (bigInteger_1.data[num] & 2147483648U) > 0U;
            if (flag3)
            {
                bigInteger_1 = -bigInteger_1;
            }
            bool flag4 = bigInteger_0 < bigInteger_1;
            BigInteger result;
            if (flag4)
            {
                result = bigInteger;
            }
            else
            {
                bool flag5 = bigInteger_1.dataLength == 1;
                if (flag5)
                {
                    BigInteger.smethod_3(bigInteger_0, bigInteger_1, bigInteger_2, bigInteger);
                }
                else
                {
                    BigInteger.smethod_2(bigInteger_0, bigInteger_1, bigInteger_2, bigInteger);
                }
                bool flag6 = flag;
                if (flag6)
                {
                    result = -bigInteger;
                }
                else
                {
                    result = bigInteger;
                }
            }
            return result;
        }

        // Token: 0x060002D6 RID: 726 RVA: 0x00018FCC File Offset: 0x000171CC
        public static BigInteger operator &(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger = new BigInteger();
            int num = (bigInteger_0.dataLength > bigInteger_1.dataLength) ? bigInteger_0.dataLength : bigInteger_1.dataLength;
            for (int i = 0; i < num; i++)
            {
                uint num2 = bigInteger_0.data[i] & bigInteger_1.data[i];
                bigInteger.data[i] = num2;
            }
            bigInteger.dataLength = 70;
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }
            return bigInteger;
        }

        // Token: 0x060002D7 RID: 727 RVA: 0x00019074 File Offset: 0x00017274
        public static BigInteger operator |(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger = new BigInteger();
            int num = (bigInteger_0.dataLength > bigInteger_1.dataLength) ? bigInteger_0.dataLength : bigInteger_1.dataLength;
            for (int i = 0; i < num; i++)
            {
                uint num2 = bigInteger_0.data[i] | bigInteger_1.data[i];
                bigInteger.data[i] = num2;
            }
            bigInteger.dataLength = 70;
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }
            return bigInteger;
        }

        // Token: 0x060002D8 RID: 728 RVA: 0x0001911C File Offset: 0x0001731C
        public static BigInteger operator ^(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            BigInteger bigInteger = new BigInteger();
            int num = (bigInteger_0.dataLength > bigInteger_1.dataLength) ? bigInteger_0.dataLength : bigInteger_1.dataLength;
            for (int i = 0; i < num; i++)
            {
                uint num2 = bigInteger_0.data[i] ^ bigInteger_1.data[i];
                bigInteger.data[i] = num2;
            }
            bigInteger.dataLength = 70;
            while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0U)
            {
                bigInteger.dataLength--;
            }
            return bigInteger;
        }

        // Token: 0x060002D9 RID: 729 RVA: 0x000191C4 File Offset: 0x000173C4
        public BigInteger max(BigInteger bigInteger_0)
        {
            bool flag = this > bigInteger_0;
            BigInteger result;
            if (flag)
            {
                result = new BigInteger(this);
            }
            else
            {
                result = new BigInteger(bigInteger_0);
            }
            return result;
        }

        // Token: 0x060002DA RID: 730 RVA: 0x000191F8 File Offset: 0x000173F8
        public BigInteger min(BigInteger bigInteger_0)
        {
            bool flag = this < bigInteger_0;
            BigInteger result;
            if (flag)
            {
                result = new BigInteger(this);
            }
            else
            {
                result = new BigInteger(bigInteger_0);
            }
            return result;
        }

        // Token: 0x060002DB RID: 731 RVA: 0x0001922C File Offset: 0x0001742C
        public BigInteger abs()
        {
            bool flag = (this.data[69] & 2147483648U) > 0U;
            BigInteger result;
            if (flag)
            {
                result = -this;
            }
            else
            {
                result = new BigInteger(this);
            }
            return result;
        }

        // Token: 0x060002DC RID: 732 RVA: 0x0001926C File Offset: 0x0001746C
        public override string ToString()
        {
            return this.ToString(10);
        }

        // Token: 0x060002DD RID: 733 RVA: 0x00019288 File Offset: 0x00017488
        public string ToString(int int_0)
        {
            bool flag = int_0 >= 2 && int_0 <= 36;
            if (flag)
            {
                string text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                string text2 = "";
                BigInteger bigInteger = this;
                bool flag2 = false;
                bool flag3 = (bigInteger.data[69] & 2147483648U) > 0U;
                if (flag3)
                {
                    flag2 = true;
                    try
                    {
                        bigInteger = -bigInteger;
                    }
                    catch (Exception)
                    {
                    }
                }
                BigInteger bigInteger2 = new BigInteger();
                BigInteger bigInteger3 = new BigInteger();
                BigInteger bigInteger_ = new BigInteger((long)int_0);
                bool flag4 = bigInteger.dataLength == 1 && bigInteger.data[0] == 0U;
                if (flag4)
                {
                    text2 = "0";
                }
                else
                {
                    while (bigInteger.dataLength > 1 || (bigInteger.dataLength == 1 && bigInteger.data[0] > 0U))
                    {
                        BigInteger.smethod_3(bigInteger, bigInteger_, bigInteger2, bigInteger3);
                        text2 = ((bigInteger3.data[0] >= 10U) ? (text[(int)(bigInteger3.data[0] - 10U)].ToString() + text2) : (bigInteger3.data[0].ToString() + text2));
                        bigInteger = bigInteger2;
                    }
                    bool flag5 = flag2;
                    if (flag5)
                    {
                        text2 = "-" + text2;
                    }
                }
                return text2;
            }
            throw new ArgumentException("Radix must be >= 2 and <= 36");
        }

        // Token: 0x060002DE RID: 734 RVA: 0x000193F0 File Offset: 0x000175F0
        public string ToHexString()
        {
            string text = this.data[this.dataLength - 1].ToString("X");
            for (int i = this.dataLength - 2; i >= 0; i--)
            {
                text += this.data[i].ToString("X8");
            }
            return text;
        }

        // Token: 0x060002DF RID: 735 RVA: 0x0001945C File Offset: 0x0001765C
        public BigInteger modPow(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            bool flag = (bigInteger_0.data[69] & 2147483648U) > 0U;
            if (flag)
            {
                throw new ArithmeticException("Positive exponents only.");
            }
            BigInteger bigInteger = 1;
            bool flag2 = false;
            bool flag3 = (this.data[69] & 2147483648U) > 0U;
            BigInteger bigInteger2;
            if (flag3)
            {
                bigInteger2 = -this % bigInteger_1;
                flag2 = true;
            }
            else
            {
                bigInteger2 = this % bigInteger_1;
            }
            bool flag4 = (bigInteger_1.data[69] & 2147483648U) > 0U;
            if (flag4)
            {
                bigInteger_1 = -bigInteger_1;
            }
            BigInteger bigInteger3 = new BigInteger();
            int num = bigInteger_1.dataLength << 1;
            bigInteger3.data[num] = 1U;
            bigInteger3.dataLength = num + 1;
            bigInteger3 /= bigInteger_1;
            int num2 = bigInteger_0.bitCount();
            int num3 = 0;
            for (int i = 0; i < bigInteger_0.dataLength; i++)
            {
                uint num4 = 1U;
                int j = 0;
                while (j < 32)
                {
                    bool flag5 = (bigInteger_0.data[i] & num4) > 0U;
                    if (flag5)
                    {
                        bigInteger = this.method_0(bigInteger * bigInteger2, bigInteger_1, bigInteger3);
                    }
                    num4 <<= 1;
                    bigInteger2 = this.method_0(bigInteger2 * bigInteger2, bigInteger_1, bigInteger3);
                    bool flag6 = bigInteger2.dataLength != 1 || bigInteger2.data[0] != 1U;
                    if (flag6)
                    {
                        num3++;
                        bool flag7 = num3 == num2;
                        if (flag7)
                        {
                            break;
                        }
                        j++;
                    }
                    else
                    {
                        bool flag8 = flag2 && (bigInteger_0.data[0] & 1U) > 0U;
                        if (flag8)
                        {
                            return -bigInteger;
                        }
                        return bigInteger;
                    }
                }
            }
            bool flag9 = flag2 && (bigInteger_0.data[0] & 1U) > 0U;
            if (flag9)
            {
                return -bigInteger;
            }
            return bigInteger;
        }

        // Token: 0x060002E0 RID: 736 RVA: 0x00019638 File Offset: 0x00017838
        private BigInteger method_0(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2)
        {
            int num = bigInteger_1.dataLength;
            int num2 = num + 1;
            int num3 = num - 1;
            BigInteger bigInteger = new BigInteger();
            int i = num3;
            int num4 = 0;
            while (i < bigInteger_0.dataLength)
            {
                bigInteger.data[num4] = bigInteger_0.data[i];
                i++;
                num4++;
            }
            bigInteger.dataLength = bigInteger_0.dataLength - num3;
            bool flag = bigInteger.dataLength <= 0;
            if (flag)
            {
                bigInteger.dataLength = 1;
            }
            BigInteger bigInteger2 = bigInteger * bigInteger_2;
            BigInteger bigInteger3 = new BigInteger();
            int j = num2;
            int num5 = 0;
            while (j < bigInteger2.dataLength)
            {
                bigInteger3.data[num5] = bigInteger2.data[j];
                j++;
                num5++;
            }
            bigInteger3.dataLength = bigInteger2.dataLength - num2;
            bool flag2 = bigInteger3.dataLength <= 0;
            if (flag2)
            {
                bigInteger3.dataLength = 1;
            }
            BigInteger bigInteger4 = new BigInteger();
            int num6 = (bigInteger_0.dataLength > num2) ? num2 : bigInteger_0.dataLength;
            for (int k = 0; k < num6; k++)
            {
                bigInteger4.data[k] = bigInteger_0.data[k];
            }
            bigInteger4.dataLength = num6;
            BigInteger bigInteger5 = new BigInteger();
            for (int l = 0; l < bigInteger3.dataLength; l++)
            {
                bool flag3 = bigInteger3.data[l] > 0U;
                if (flag3)
                {
                    ulong num7 = 0UL;
                    int num8 = l;
                    int num9 = 0;
                    while (num9 < bigInteger_1.dataLength && num8 < num2)
                    {
                        unchecked
                        {
                            ulong num10 = (ulong)bigInteger3.data[l] * (ulong)bigInteger_1.data[num9] + (ulong)bigInteger5.data[num8] + num7;
                            bigInteger5.data[num8] = (uint)(num10 & (ulong)-1);
                            num7 = num10 >> 32;
                        }
                        num9++;
                        num8++;
                    }
                    bool flag4 = num8 < num2;
                    if (flag4)
                    {
                        bigInteger5.data[num8] = (uint)num7;
                    }
                }
            }
            bigInteger5.dataLength = num2;
            while (bigInteger5.dataLength > 1 && bigInteger5.data[bigInteger5.dataLength - 1] == 0U)
            {
                bigInteger5.dataLength--;
            }
            bigInteger4 -= bigInteger5;
            bool flag5 = (bigInteger4.data[69] & 2147483648U) > 0U;
            if (flag5)
            {
                BigInteger bigInteger6 = new BigInteger();
                bigInteger6.data[num2] = 1U;
                bigInteger6.dataLength = num2 + 1;
                bigInteger4 += bigInteger6;
            }
            while (bigInteger4 >= bigInteger_1)
            {
                bigInteger4 -= bigInteger_1;
            }
            return bigInteger4;
        }


        // Token: 0x060002E1 RID: 737 RVA: 0x00019904 File Offset: 0x00017B04
        public BigInteger gcd(BigInteger bigInteger_0)
        {
            BigInteger bigInteger = ((this.data[69] & 2147483648U) == 0U) ? this : (-this);
            BigInteger bigInteger2 = ((bigInteger_0.data[69] & 2147483648U) == 0U) ? bigInteger_0 : (-bigInteger_0);
            BigInteger bigInteger3 = bigInteger2;
            while (bigInteger.dataLength > 1 || (bigInteger.dataLength == 1 && bigInteger.data[0] > 0U))
            {
                bigInteger3 = bigInteger;
                bigInteger = bigInteger2 % bigInteger;
                bigInteger2 = bigInteger3;
            }
            return bigInteger3;
        }

        // Token: 0x060002E2 RID: 738 RVA: 0x00019988 File Offset: 0x00017B88
        public void genRandomBits(int int_0, Random random_0)
        {
            int num = int_0 >> 5;
            int num2 = int_0 & 31;
            bool flag = num2 != 0;
            if (flag)
            {
                num++;
            }
            bool flag2 = num > 70;
            if (flag2)
            {
                throw new ArithmeticException("Number of required bits > maxLength.");
            }
            for (int i = 0; i < num; i++)
            {
                this.data[i] = (uint)(random_0.NextDouble() * 4294967296.0);
            }
            for (int j = num; j < 70; j++)
            {
                this.data[j] = 0U;
            }
            bool flag3 = num2 != 0;
            if (flag3)
            {
                uint num3 = 1U << num2 - 1;
                this.data[num - 1] |= num3;
                num3 = uint.MaxValue >> 32 - num2;
                this.data[num - 1] &= num3;
            }
            else
            {
                this.data[num - 1] |= 2147483648U;
            }
            this.dataLength = num;
            bool flag4 = this.dataLength == 0;
            if (flag4)
            {
                this.dataLength = 1;
            }
        }

        // Token: 0x060002E3 RID: 739 RVA: 0x00019A9C File Offset: 0x00017C9C
        public int bitCount()
        {
            while (this.dataLength > 1 && this.data[this.dataLength - 1] == 0U)
            {
                this.dataLength--;
            }
            uint num = this.data[this.dataLength - 1];
            uint num2 = 2147483648U;
            int num3 = 32;
            while (num3 > 0 && (num & num2) == 0U)
            {
                num3--;
                num2 >>= 1;
            }
            return num3 + (this.dataLength - 1 << 5);
        }

        // Token: 0x060002E4 RID: 740 RVA: 0x00019B28 File Offset: 0x00017D28
        public bool FermatLittleTest(int int_0)
        {
            BigInteger bigInteger = ((this.data[69] & 2147483648U) == 0U) ? this : (-this);
            bool flag = bigInteger.dataLength == 1;
            if (flag)
            {
                bool flag2 = bigInteger.data[0] == 0U || bigInteger.data[0] == 1U;
                if (flag2)
                {
                    return false;
                }
                bool flag3 = bigInteger.data[0] == 2U || bigInteger.data[0] == 3U;
                if (flag3)
                {
                    return true;
                }
            }
            bool flag4 = (bigInteger.data[0] & 1U) == 0U;
            bool result;
            if (flag4)
            {
                result = false;
            }
            else
            {
                int num = bigInteger.bitCount();
                BigInteger bigInteger2 = new BigInteger();
                BigInteger bigInteger_ = bigInteger - new BigInteger(1L);
                Random random = new Random();
                for (int i = 0; i < int_0; i++)
                {
                    bool flag5 = false;
                    while (!flag5)
                    {
                        int j;
                        for (j = 0; j < 2; j = (int)(random.NextDouble() * (double)num))
                        {
                        }
                        bigInteger2.genRandomBits(j, random);
                        int num2 = bigInteger2.dataLength;
                        bool flag6 = num2 > 1 || (num2 == 1 && bigInteger2.data[0] != 1U);
                        if (flag6)
                        {
                            flag5 = true;
                        }
                    }
                    BigInteger bigInteger3 = bigInteger2.gcd(bigInteger);
                    bool flag7 = bigInteger3.dataLength == 1 && bigInteger3.data[0] != 1U;
                    if (flag7)
                    {
                        return false;
                    }
                    BigInteger bigInteger4 = bigInteger2.modPow(bigInteger_, bigInteger);
                    int num3 = bigInteger4.dataLength;
                    bool flag8 = num3 > 1 || (num3 == 1 && bigInteger4.data[0] != 1U);
                    if (flag8)
                    {
                        return false;
                    }
                }
                result = true;
            }
            return result;
        }

        // Token: 0x060002E5 RID: 741 RVA: 0x00019CFC File Offset: 0x00017EFC
        public bool RabinMillerTest(int int_0)
        {
            BigInteger bigInteger = ((this.data[69] & 2147483648U) == 0U) ? this : (-this);
            bool flag = bigInteger.dataLength == 1;
            if (flag)
            {
                bool flag2 = bigInteger.data[0] == 0U || bigInteger.data[0] == 1U;
                if (flag2)
                {
                    return false;
                }
                bool flag3 = bigInteger.data[0] == 2U || bigInteger.data[0] == 3U;
                if (flag3)
                {
                    return true;
                }
            }
            bool flag4 = (bigInteger.data[0] & 1U) == 0U;
            bool result;
            if (flag4)
            {
                result = false;
            }
            else
            {
                BigInteger bigInteger2 = bigInteger - new BigInteger(1L);
                int num = 0;
                int i = 0;
                while (i < bigInteger2.dataLength)
                {
                    uint num2 = 1U;
                    for (int j = 0; j < 32; j++)
                    {
                        bool flag5 = (bigInteger2.data[i] & num2) > 0U;
                        if (flag5)
                        {
                            i = bigInteger2.dataLength;
                            break;
                        }
                        num2 <<= 1;
                        num++;
                    }
                }
                BigInteger bigInteger_ = bigInteger2 >> num;
                int num3 = bigInteger.bitCount();
                BigInteger bigInteger3 = new BigInteger();
                Random random = new Random();
                for (int k = 0; k < int_0; k++)
                {
                    bool flag6 = false;
                    while (!flag6)
                    {
                        int l;
                        for (l = 0; l < 2; l = (int)(random.NextDouble() * (double)num3))
                        {
                        }
                        bigInteger3.genRandomBits(l, random);
                        int num4 = bigInteger3.dataLength;
                        bool flag7 = num4 > 1 || (num4 == 1 && bigInteger3.data[0] != 1U);
                        if (flag7)
                        {
                            flag6 = true;
                        }
                    }
                    BigInteger bigInteger4 = bigInteger3.gcd(bigInteger);
                    bool flag8 = bigInteger4.dataLength == 1 && bigInteger4.data[0] != 1U;
                    if (flag8)
                    {
                        return false;
                    }
                    BigInteger bigInteger5 = bigInteger3.modPow(bigInteger_, bigInteger);
                    bool flag9 = false;
                    bool flag10 = bigInteger5.dataLength == 1 && bigInteger5.data[0] == 1U;
                    if (flag10)
                    {
                        flag9 = true;
                    }
                    int num5 = 0;
                    while (!flag9 && num5 < num)
                    {
                        bool flag11 = bigInteger5.Equals(bigInteger2);
                        if (flag11)
                        {
                            flag9 = true;
                            break;
                        }
                        bigInteger5 = bigInteger5 * bigInteger5 % bigInteger;
                        num5++;
                    }
                    bool flag12 = !flag9;
                    if (flag12)
                    {
                        return false;
                    }
                }
                result = true;
            }
            return result;
        }

        // Token: 0x060002E6 RID: 742 RVA: 0x00019F8C File Offset: 0x0001818C
        public bool SolovayStrassenTest(int int_0)
        {
            BigInteger bigInteger = ((this.data[69] & 2147483648U) == 0U) ? this : (-this);
            bool flag = bigInteger.dataLength == 1;
            if (flag)
            {
                bool flag2 = bigInteger.data[0] == 0U || bigInteger.data[0] == 1U;
                if (flag2)
                {
                    return false;
                }
                bool flag3 = bigInteger.data[0] == 2U || bigInteger.data[0] == 3U;
                if (flag3)
                {
                    return true;
                }
            }
            bool flag4 = (bigInteger.data[0] & 1U) == 0U;
            bool result;
            if (flag4)
            {
                result = false;
            }
            else
            {
                int num = bigInteger.bitCount();
                BigInteger bigInteger2 = new BigInteger();
                BigInteger bigInteger3 = bigInteger - 1;
                BigInteger bigInteger_ = bigInteger3 >> 1;
                Random random = new Random();
                for (int i = 0; i < int_0; i++)
                {
                    bool flag5 = false;
                    while (!flag5)
                    {
                        int j;
                        for (j = 0; j < 2; j = (int)(random.NextDouble() * (double)num))
                        {
                        }
                        bigInteger2.genRandomBits(j, random);
                        int num2 = bigInteger2.dataLength;
                        bool flag6 = num2 > 1 || (num2 == 1 && bigInteger2.data[0] != 1U);
                        if (flag6)
                        {
                            flag5 = true;
                        }
                    }
                    BigInteger bigInteger4 = bigInteger2.gcd(bigInteger);
                    bool flag7 = bigInteger4.dataLength == 1 && bigInteger4.data[0] != 1U;
                    if (flag7)
                    {
                        return false;
                    }
                    BigInteger bigInteger5 = bigInteger2.modPow(bigInteger_, bigInteger);
                    bool flag8 = bigInteger5.Equals(bigInteger3);
                    if (flag8)
                    {
                        bigInteger5 = -1;
                    }
                    BigInteger bigInteger_2 = BigInteger.Jacobi(bigInteger2, bigInteger);
                    bool flag9 = bigInteger5 != bigInteger_2;
                    if (flag9)
                    {
                        return false;
                    }
                }
                result = true;
            }
            return result;
        }

        // Token: 0x060002E7 RID: 743 RVA: 0x0001A170 File Offset: 0x00018370
        public bool LucasStrongTest()
        {
            BigInteger bigInteger = ((this.data[69] & 2147483648U) == 0U) ? this : (-this);
            bool flag = bigInteger.dataLength == 1;
            if (flag)
            {
                bool flag2 = bigInteger.data[0] == 0U || bigInteger.data[0] == 1U;
                if (flag2)
                {
                    return false;
                }
                bool flag3 = bigInteger.data[0] == 2U || bigInteger.data[0] == 3U;
                if (flag3)
                {
                    return true;
                }
            }
            return (bigInteger.data[0] & 1U) != 0U && this.method_1(bigInteger);
        }

        // Token: 0x060002E8 RID: 744 RVA: 0x0001A208 File Offset: 0x00018408
        private bool method_1(BigInteger bigInteger_0)
        {
            long num = 5L;
            long num2 = -1L;
            long num3 = 0L;
            bool flag = false;
            while (!flag)
            {
                int num4 = BigInteger.Jacobi(num, bigInteger_0);
                bool flag2 = num4 != -1;
                if (flag2)
                {
                    bool flag3 = num4 != 0 || !(Math.Abs(num) < bigInteger_0);
                    if (flag3)
                    {
                        bool flag4 = num3 == 20L;
                        if (flag4)
                        {
                            BigInteger bigInteger = bigInteger_0.sqrt();
                            bool flag5 = (bigInteger * bigInteger).Equals(bigInteger_0);
                            if (flag5)
                            {
                                return false;
                            }
                        }
                        num = (Math.Abs(num) + 2L) * num2;
                        num2 = -num2;
                        goto IL_A0;
                    }
                    return false;
                }
                flag = true;
                IL_A0:
                num3 += 1L;
            }
            long num5 = 1L - num >> 2;
            BigInteger bigInteger2 = bigInteger_0 + 1;
            int num6 = 0;
            int i = 0;
            while (i < bigInteger2.dataLength)
            {
                uint num7 = 1U;
                for (int j = 0; j < 32; j++)
                {
                    bool flag6 = (bigInteger2.data[i] & num7) > 0U;
                    if (flag6)
                    {
                        i = bigInteger2.dataLength;
                        break;
                    }
                    num7 <<= 1;
                    num6++;
                }
            }
            BigInteger bigInteger_ = bigInteger2 >> num6;
            BigInteger bigInteger3 = new BigInteger();
            int num8 = bigInteger_0.dataLength << 1;
            bigInteger3.data[num8] = 1U;
            bigInteger3.dataLength = num8 + 1;
            bigInteger3 /= bigInteger_0;
            BigInteger[] array = BigInteger.smethod_4(1, num5, bigInteger_, bigInteger_0, bigInteger3, 0);
            bool flag7 = false;
            bool flag8 = (array[0].dataLength == 1 && array[0].data[0] == 0U) || (array[1].dataLength == 1 && array[1].data[0] == 0U);
            if (flag8)
            {
                flag7 = true;
            }
            for (int k = 1; k < num6; k++)
            {
                bool flag9 = !flag7;
                if (flag9)
                {
                    array[1] = bigInteger_0.method_0(array[1] * array[1], bigInteger_0, bigInteger3);
                    array[1] = (array[1] - (array[2] << 1)) % bigInteger_0;
                    bool flag10 = array[1].dataLength == 1 && array[1].data[0] == 0U;
                    if (flag10)
                    {
                        flag7 = true;
                    }
                }
                array[2] = bigInteger_0.method_0(array[2] * array[2], bigInteger_0, bigInteger3);
            }
            bool flag11 = flag7;
            if (flag11)
            {
                BigInteger bigInteger4 = bigInteger_0.gcd(num5);
                bool flag12 = bigInteger4.dataLength == 1 && bigInteger4.data[0] == 1U;
                if (flag12)
                {
                    bool flag13 = (array[2].data[69] & 2147483648U) > 0U;
                    if (flag13)
                    {
                        BigInteger[] array2 = array;
                        BigInteger[] array3 = array2;
                        int num9 = 2;
                        BigInteger[] array4 = array3;
                        int num10 = num9;
                        array4[num10] += bigInteger_0;
                    }
                    BigInteger bigInteger5 = num5 * (long)BigInteger.Jacobi(num5, bigInteger_0) % bigInteger_0;
                    bool flag14 = (bigInteger5.data[69] & 2147483648U) > 0U;
                    if (flag14)
                    {
                        bigInteger5 += bigInteger_0;
                    }
                    bool flag15 = array[2] != bigInteger5;
                    if (flag15)
                    {
                        flag7 = false;
                    }
                }
            }
            return flag7;
        }

        // Token: 0x060002E9 RID: 745 RVA: 0x0001A568 File Offset: 0x00018768
        public bool isProbablePrime(int int_0)
        {
            BigInteger bigInteger = ((this.data[69] & 2147483648U) == 0U) ? this : (-this);
            for (int i = 0; i < BigInteger.primesBelow2000.Length; i++)
            {
                BigInteger bigInteger2 = BigInteger.primesBelow2000[i];
                bool flag = bigInteger2 >= bigInteger;
                bool flag2 = flag;
                if (flag2)
                {
                    break;
                }
                bool flag3 = (bigInteger % bigInteger2).IntValue() == 0;
                bool flag4 = flag3;
                if (flag4)
                {
                    return false;
                }
            }
            return bigInteger.RabinMillerTest(int_0);
        }

        // Token: 0x060002EA RID: 746 RVA: 0x0001A5F8 File Offset: 0x000187F8
        public bool isProbablePrime()
        {
            BigInteger One = new BigInteger(1);
            BigInteger Two = new BigInteger(2);

            BigInteger bigInteger = (this.data[69] & 2147483648U) == 0U ? this : -this;

            if (bigInteger.dataLength == 1)
            {
                if (bigInteger.data[0] == 0U || bigInteger.data[0] == 1U || bigInteger.data[0] == 2U || bigInteger.data[0] == 3U)
                    return false;
            }
            else if ((bigInteger.data[0] & 1U) == 0U)
            {
                return false;
            }

            foreach (var prime in BigInteger.primesBelow2000)
            {
                if (prime >= bigInteger)
                    break;

                if ((bigInteger % prime) == One)
                    return false;
            }

            BigInteger bigInteger3 = bigInteger - One;
            int shiftCount = 0;
            foreach (var data in bigInteger3.data)
            {
                if (data != 0U)
                    break;
                shiftCount += 32;
            }

            BigInteger bigInteger_ = bigInteger3 >> shiftCount;
            int bitCount = bigInteger.bitCount();
            BigInteger bigInteger4 = Two.modPow(bigInteger_, bigInteger);
            bool passed = false;
            if (bigInteger4 == One)
            {
                passed = true;
            }

            int counter = 0;
            while (!passed && counter < shiftCount)
            {
                if (bigInteger4 == bigInteger3)
                {
                    passed = true;
                    break;
                }
                bigInteger4 = (bigInteger4 * bigInteger4) % bigInteger;
                counter++;
            }

            if (passed)
            {
                passed = this.method_1(bigInteger);
            }

            return passed;
        }



        // Token: 0x060002EB RID: 747 RVA: 0x0001A850 File Offset: 0x00018A50
        public int IntValue()
        {
            return (int)this.data[0];
        }

        // Token: 0x060002EC RID: 748 RVA: 0x0001A86C File Offset: 0x00018A6C
        public long LongValue()
        {
            long num = 0L;
            num = (long)((ulong)this.data[0]);
            long result;
            try
            {
                num |= (long)((long)((ulong)this.data[1]) << 32);
                result = num;
            }
            catch (Exception)
            {
                bool flag = (this.data[0] & 2147483648U) > 0U;
                if (flag)
                {
                    result = (long)((ulong)this.data[0]);
                }
                else
                {
                    result = num;
                }
            }
            return result;
        }

        // Token: 0x060002ED RID: 749 RVA: 0x0001A8E0 File Offset: 0x00018AE0
        public static int Jacobi(BigInteger bigInteger_0, BigInteger bigInteger_1)
        {
            bool flag = (bigInteger_1.data[0] & 1U) == 0U;
            bool flag2 = flag;
            if (flag2)
            {
                throw new ArgumentException("Jacobi defined only for odd integers.");
            }
            bool flag3 = bigInteger_0 >= bigInteger_1;
            bool flag4 = flag3;
            if (flag4)
            {
                bigInteger_0 %= bigInteger_1;
            }
            bool flag5 = bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 0U;
            bool flag6 = flag5;
            int result;
            if (flag6)
            {
                result = 0;
            }
            else
            {
                bool flag7 = bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 1U;
                bool flag8 = flag7;
                if (flag8)
                {
                    result = 1;
                }
                else
                {
                    bool flag9 = bigInteger_0 < 0;
                    bool flag10 = flag9;
                    if (flag10)
                    {
                        bool flag11 = ((bigInteger_1 - 1).data[0] & 2U) == 0U;
                        bool flag12 = flag11;
                        if (flag12)
                        {
                            result = BigInteger.Jacobi(-bigInteger_0, bigInteger_1);
                        }
                        else
                        {
                            result = -BigInteger.Jacobi(-bigInteger_0, bigInteger_1);
                        }
                    }
                    else
                    {
                        int num = 0;
                        for (int i = 0; i < bigInteger_0.dataLength; i++)
                        {
                            uint num2 = 1U;
                            for (int j = 0; j < 32; j++)
                            {
                                bool flag13 = (bigInteger_0.data[i] & num2) == 0U;
                                bool flag14 = !flag13;
                                if (flag14)
                                {
                                    i = bigInteger_0.dataLength;
                                    break;
                                }
                                num2 <<= 1;
                                num++;
                            }
                        }
                        BigInteger bigInteger = bigInteger_0 >> num;
                        int num3 = 1;
                        bool flag15 = (num & 1) != 0 && ((bigInteger_1.data[0] & 7U) == 3U || (bigInteger_1.data[0] & 7U) == 5U);
                        bool flag16 = flag15;
                        if (flag16)
                        {
                            num3 = -1;
                        }
                        bool flag17 = (bigInteger_1.data[0] & 3U) == 3U && (bigInteger.data[0] & 3U) == 3U;
                        bool flag18 = flag17;
                        if (flag18)
                        {
                            num3 = -num3;
                        }
                        bool flag19 = bigInteger.dataLength == 1 && bigInteger.data[0] == 1U;
                        bool flag20 = flag19;
                        if (flag20)
                        {
                            result = num3;
                        }
                        else
                        {
                            result = num3 * BigInteger.Jacobi(bigInteger_1 % bigInteger, bigInteger);
                        }
                    }
                }
            }
            return result;
        }

        // Token: 0x060002EE RID: 750 RVA: 0x0001AB08 File Offset: 0x00018D08
        public static BigInteger genPseudoPrime(int int_0, int int_1, Random random_0)
        {
            BigInteger bigInteger = new BigInteger();
            bool flag = false;
            while (!flag)
            {
                bigInteger.genRandomBits(int_0, random_0);
                bigInteger.data[0] |= 1U;
                flag = bigInteger.isProbablePrime(int_1);
            }
            return bigInteger;
        }

        // Token: 0x060002EF RID: 751 RVA: 0x0001AB54 File Offset: 0x00018D54
        public BigInteger genCoPrime(int int_0, Random random_0)
        {
            bool flag = false;
            BigInteger bigInteger = new BigInteger();
            while (!flag)
            {
                bigInteger.genRandomBits(int_0, random_0);
                BigInteger bigInteger2 = bigInteger.gcd(this);
                bool flag2 = bigInteger2.dataLength == 1 && bigInteger2.data[0] == 1U;
                if (flag2)
                {
                    flag = true;
                }
            }
            return bigInteger;
        }

        // Token: 0x060002F0 RID: 752 RVA: 0x0001ABB0 File Offset: 0x00018DB0
        public BigInteger modInverse(BigInteger bigInteger_0)
        {
            BigInteger[] array = new BigInteger[]
            {
                0,
                1
            };
            BigInteger[] array2 = new BigInteger[2];
            BigInteger[] array3 = new BigInteger[]
            {
                0,
                0
            };
            int num = 0;
            BigInteger bigInteger_ = bigInteger_0;
            BigInteger bigInteger = this;
            while (bigInteger.dataLength > 1 || (bigInteger.dataLength == 1 && bigInteger.data[0] > 0U))
            {
                BigInteger bigInteger2 = new BigInteger();
                BigInteger bigInteger3 = new BigInteger();
                bool flag = num > 1;
                if (flag)
                {
                    BigInteger bigInteger4 = (array[0] - array[1] * array2[0]) % bigInteger_0;
                    array[0] = array[1];
                    array[1] = bigInteger4;
                }
                bool flag2 = bigInteger.dataLength == 1;
                if (flag2)
                {
                    BigInteger.smethod_3(bigInteger_, bigInteger, bigInteger2, bigInteger3);
                }
                else
                {
                    BigInteger.smethod_2(bigInteger_, bigInteger, bigInteger2, bigInteger3);
                }
                array2[0] = array2[1];
                array3[0] = array3[1];
                array2[1] = bigInteger2;
                array3[1] = bigInteger3;
                bigInteger_ = bigInteger;
                bigInteger = bigInteger3;
                num++;
            }
            bool flag3 = array3[0].dataLength <= 1 && (array3[0].dataLength != 1 || array3[0].data[0] == 1U);
            if (flag3)
            {
                BigInteger bigInteger5 = (array[0] - array[1] * array2[0]) % bigInteger_0;
                bool flag4 = (bigInteger5.data[69] & 2147483648U) > 0U;
                if (flag4)
                {
                    bigInteger5 += bigInteger_0;
                }
                return bigInteger5;
            }
            throw new ArithmeticException("No inverse!");
        }

        // Token: 0x060002F1 RID: 753 RVA: 0x0001AD4C File Offset: 0x00018F4C
        public byte[] getBytes()
        {
            int num = this.bitCount();
            int num2 = num >> 3;
            bool flag = (num & 7) != 0;
            if (flag)
            {
                num2++;
            }
            byte[] array = new byte[num2];
            int num3 = 0;
            uint num4 = this.data[this.dataLength - 1];
            uint num5;
            bool flag2 = (num5 = (num4 >> 24 & 255U)) > 0U;
            if (flag2)
            {
                array[num3++] = (byte)num5;
            }
            bool flag3 = (num5 = (num4 >> 16 & 255U)) > 0U;
            if (flag3)
            {
                array[num3++] = (byte)num5;
            }
            bool flag4 = (num5 = (num4 >> 8 & 255U)) > 0U;
            if (flag4)
            {
                array[num3++] = (byte)num5;
            }
            bool flag5 = (num5 = (num4 & 255U)) > 0U;
            if (flag5)
            {
                array[num3++] = (byte)num5;
            }
            int i = this.dataLength - 2;
            while (i >= 0)
            {
                num4 = this.data[i];
                array[num3 + 3] = (byte)(num4 & 255U);
                num4 >>= 8;
                array[num3 + 2] = (byte)(num4 & 255U);
                num4 >>= 8;
                array[num3 + 1] = (byte)(num4 & 255U);
                num4 >>= 8;
                array[num3] = (byte)(num4 & 255U);
                i--;
                num3 += 4;
            }
            return array;
        }

        // Token: 0x060002F2 RID: 754 RVA: 0x0001AE9C File Offset: 0x0001909C
        public void setBit(uint uint_0)
        {
            uint num = uint_0 >> 5;
            byte b = (byte)(uint_0 & 31U);
            uint num2 = 1U << (int)b;
            this.data[(int)num] |= num2;
            bool flag = (ulong)num >= (ulong)((long)this.dataLength);
            if (flag)
            {
                this.dataLength = (int)(num + 1U);
            }
        }

        // Token: 0x060002F3 RID: 755 RVA: 0x0001AEEC File Offset: 0x000190EC
        public void unsetBit(uint uint_0)
        {
            uint num = uint_0 >> 5;
            bool flag = (ulong)num < (ulong)((long)this.dataLength);
            if (flag)
            {
                byte b = (byte)(uint_0 & 31U);
                uint num2 = 1U << (int)b;
                uint num3 = uint.MaxValue ^ num2;
                this.data[(int)num] &= num3;
                bool flag2 = this.dataLength > 1 && this.data[this.dataLength - 1] == 0U;
                if (flag2)
                {
                    this.dataLength--;
                }
            }
        }

        // Token: 0x060002F4 RID: 756 RVA: 0x0001AF68 File Offset: 0x00019168
        public BigInteger sqrt()
        {
            uint num = (uint)this.bitCount();
            num = (((num & 1U) == 0U) ? (num >> 1) : ((num >> 1) + 1U));
            uint num2 = num >> 5;
            byte b = (byte)(num & 31U);
            BigInteger bigInteger = new BigInteger();
            bool flag = b == 0;
            uint num3;
            if (flag)
            {
                num3 = 2147483648U;
            }
            else
            {
                num3 = 1U << (int)b;
                num2 += 1U;
            }
            bigInteger.dataLength = (int)num2;
            for (int i = (int)(num2 - 1U); i >= 0; i--)
            {
                while (num3 > 0U)
                {
                    bigInteger.data[i] ^= num3;
                    bool flag2 = bigInteger * bigInteger > this;
                    if (flag2)
                    {
                        bigInteger.data[i] ^= num3;
                    }
                    num3 >>= 1;
                }
                num3 = 2147483648U;
            }
            return bigInteger;
        }

        // Token: 0x060002F5 RID: 757 RVA: 0x0001B044 File Offset: 0x00019244
        public static BigInteger[] LucasSequence(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3)
        {
            bool flag = bigInteger_2.dataLength == 1 && bigInteger_2.data[0] == 0U;
            bool flag2 = flag;
            BigInteger[] result;
            if (flag2)
            {
                result = new BigInteger[]
                {
                    0,
                    2 % bigInteger_3,
                    1 % bigInteger_3
                };
            }
            else
            {
                BigInteger bigInteger = new BigInteger();
                int num = bigInteger_3.dataLength << 1;
                bigInteger.data[num] = 1U;
                bigInteger.dataLength = num + 1;
                bigInteger /= bigInteger_3;
                int num2 = 0;
                for (int i = 0; i < bigInteger_2.dataLength; i++)
                {
                    uint num3 = 1U;
                    for (int j = 0; j < 32; j++)
                    {
                        bool flag3 = (bigInteger_2.data[i] & num3) == 0U;
                        bool flag4 = !flag3;
                        if (flag4)
                        {
                            i = bigInteger_2.dataLength;
                            break;
                        }
                        num3 <<= 1;
                        num2++;
                    }
                }
                BigInteger bigInteger_4 = bigInteger_2 >> num2;
                result = BigInteger.smethod_4(bigInteger_0, bigInteger_1, bigInteger_4, bigInteger_3, bigInteger, num2);
            }
            return result;
        }

        // Token: 0x060002F6 RID: 758 RVA: 0x0001B160 File Offset: 0x00019360
        private static BigInteger[] smethod_4(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3, BigInteger bigInteger_4, int int_0)
        {
            BigInteger[] array = new BigInteger[3];
            bool flag = (bigInteger_2.data[0] & 1U) == 0U;
            if (flag)
            {
                throw new ArgumentException("Argument k must be odd.");
            }
            int num = bigInteger_2.bitCount();
            uint num2 = 1U << (num & 31) - 1;
            BigInteger bigInteger = 2 % bigInteger_3;
            BigInteger bigInteger2 = 1 % bigInteger_3;
            BigInteger bigInteger3 = bigInteger_0 % bigInteger_3;
            BigInteger bigInteger4 = bigInteger2;
            bool flag2 = true;
            for (int i = bigInteger_2.dataLength - 1; i >= 0; i--)
            {
                while (num2 != 0U && (i != 0 || num2 != 1U))
                {
                    bool flag3 = (bigInteger_2.data[i] & num2) > 0U;
                    if (flag3)
                    {
                        bigInteger4 = bigInteger4 * bigInteger3 % bigInteger_3;
                        bigInteger = (bigInteger * bigInteger3 - bigInteger_0 * bigInteger2) % bigInteger_3;
                        bigInteger3 = bigInteger_3.method_0(bigInteger3 * bigInteger3, bigInteger_3, bigInteger_4);
                        bigInteger3 = (bigInteger3 - (bigInteger2 * bigInteger_1 << 1)) % bigInteger_3;
                        bool flag4 = flag2;
                        if (flag4)
                        {
                            flag2 = false;
                        }
                        else
                        {
                            bigInteger2 = bigInteger_3.method_0(bigInteger2 * bigInteger2, bigInteger_3, bigInteger_4);
                        }
                        bigInteger2 = bigInteger2 * bigInteger_1 % bigInteger_3;
                    }
                    else
                    {
                        bigInteger4 = (bigInteger4 * bigInteger - bigInteger2) % bigInteger_3;
                        bigInteger3 = (bigInteger * bigInteger3 - bigInteger_0 * bigInteger2) % bigInteger_3;
                        bigInteger = bigInteger_3.method_0(bigInteger * bigInteger, bigInteger_3, bigInteger_4);
                        bigInteger = (bigInteger - (bigInteger2 << 1)) % bigInteger_3;
                        bool flag5 = flag2;
                        if (flag5)
                        {
                            bigInteger2 = bigInteger_1 % bigInteger_3;
                            flag2 = false;
                        }
                        else
                        {
                            bigInteger2 = bigInteger_3.method_0(bigInteger2 * bigInteger2, bigInteger_3, bigInteger_4);
                        }
                    }
                    num2 >>= 1;
                }
                num2 = 2147483648U;
            }
            bigInteger4 = (bigInteger4 * bigInteger - bigInteger2) % bigInteger_3;
            bigInteger = (bigInteger * bigInteger3 - bigInteger_0 * bigInteger2) % bigInteger_3;
            bool flag6 = flag2;
            if (flag6)
            {
                flag2 = false;
            }
            else
            {
                bigInteger2 = bigInteger_3.method_0(bigInteger2 * bigInteger2, bigInteger_3, bigInteger_4);
            }
            bigInteger2 = bigInteger2 * bigInteger_1 % bigInteger_3;
            for (int j = 0; j < int_0; j++)
            {
                bigInteger4 = bigInteger4 * bigInteger % bigInteger_3;
                bigInteger = (bigInteger * bigInteger - (bigInteger2 << 1)) % bigInteger_3;
                bool flag7 = flag2;
                if (flag7)
                {
                    bigInteger2 = bigInteger_1 % bigInteger_3;
                    flag2 = false;
                }
                else
                {
                    bigInteger2 = bigInteger_3.method_0(bigInteger2 * bigInteger2, bigInteger_3, bigInteger_4);
                }
            }
            array[0] = bigInteger4;
            array[1] = bigInteger;
            array[2] = bigInteger2;
            return array;
        }

        // Token: 0x060002F7 RID: 759 RVA: 0x0001B454 File Offset: 0x00019654
        public static void MulDivTest(int int_0)
        {
            Random random = new Random();
            byte[] array = new byte[64];
            byte[] array2 = new byte[64];
            for (int i = 0; i < int_0; i++)
            {
                int num;
                for (num = 0; num == 0; num = (int)(random.NextDouble() * 65.0))
                {
                }
                int num2;
                for (num2 = 0; num2 == 0; num2 = (int)(random.NextDouble() * 65.0))
                {
                }
                bool flag = false;
                while (!flag)
                {
                    for (int j = 0; j < 64; j++)
                    {
                        bool flag2 = j < num;
                        if (flag2)
                        {
                            array[j] = (byte)(random.NextDouble() * 256.0);
                        }
                        else
                        {
                            array[j] = 0;
                        }
                        bool flag3 = array[j] > 0;
                        if (flag3)
                        {
                            flag = true;
                        }
                    }
                }
                flag = false;
                while (!flag)
                {
                    for (int k = 0; k < 64; k++)
                    {
                        bool flag4 = k < num2;
                        if (flag4)
                        {
                            array2[k] = (byte)(random.NextDouble() * 256.0);
                        }
                        else
                        {
                            array2[k] = 0;
                        }
                        bool flag5 = array2[k] > 0;
                        if (flag5)
                        {
                            flag = true;
                        }
                    }
                }
                while (array[0] == 0)
                {
                    array[0] = (byte)(random.NextDouble() * 256.0);
                }
                while (array2[0] == 0)
                {
                    array2[0] = (byte)(random.NextDouble() * 256.0);
                }
                Console.WriteLine(i);
                BigInteger bigInteger = new BigInteger(array, num);
                BigInteger bigInteger2 = new BigInteger(array2, num2);
                BigInteger bigInteger3 = bigInteger / bigInteger2;
                BigInteger bigInteger4 = bigInteger % bigInteger2;
                BigInteger bigInteger5 = bigInteger3 * bigInteger2 + bigInteger4;
                bool flag6 = bigInteger5 != bigInteger;
                if (flag6)
                {
                    Console.WriteLine("Error at " + i.ToString());
                    Console.WriteLine(((bigInteger != null) ? bigInteger.ToString() : null) + "\n");
                    Console.WriteLine(((bigInteger2 != null) ? bigInteger2.ToString() : null) + "\n");
                    Console.WriteLine(((bigInteger3 != null) ? bigInteger3.ToString() : null) + "\n");
                    Console.WriteLine(((bigInteger4 != null) ? bigInteger4.ToString() : null) + "\n");
                    Console.WriteLine(((bigInteger5 != null) ? bigInteger5.ToString() : null) + "\n");
                    break;
                }
            }
        }

        // Token: 0x060002F8 RID: 760 RVA: 0x0001B71C File Offset: 0x0001991C
        public static void RSATest(int int_0)
        {
            Random random = new Random(1);
            byte[] array = new byte[64];
            BigInteger bigInteger = new BigInteger("a932b948feed4fb2b692609bd22164fc9edb59fae7880cc1eaff7b3c9626b7e5b241c27a974833b2622ebe09beb451917663d47232488f23a117fc97720f1e7", 16);
            BigInteger bigInteger2 = new BigInteger("4adf2f7a89da93248509347d2ae506d683dd3a16357e859a980c4f77a4e2f7a01fae289f13a851df6e9db5adaa60bfd2b162bbbe31f7c8f828261a6839311929d2cef4f864dde65e556ce43c89bbbf9f1ac5511315847ce9cc8dc92470a747b8792d6a83b0092d2e5ebaf852c85cacf34278efa99160f2f8aa7ee7214de07b7", 16);
            BigInteger bigInteger3 = new BigInteger("e8e77781f36a7b3188d711c2190b560f205a52391b3479cdb99fa010745cbeba5f2adc08e1de6bf38398a0487c4a73610d94ec36f17f3f46ad75e17bc1adfec99839589f45f95ccc94cb2a5c500b477eb3323d8cfab0c8458c96f0147a45d27e45a4d11d54d77684f65d48f15fafcc1ba208e71e921b9bd9017c16a5231af7f", 16);
            Console.WriteLine("e =\n" + bigInteger.ToString(10));
            Console.WriteLine("\nd =\n" + bigInteger2.ToString(10));
            Console.WriteLine("\nn =\n" + bigInteger3.ToString(10) + "\n");
            for (int i = 0; i < int_0; i++)
            {
                int num;
                for (num = 0; num == 0; num = (int)(random.NextDouble() * 65.0))
                {
                }
                bool flag = false;
                while (!flag)
                {
                    for (int j = 0; j < 64; j++)
                    {
                        bool flag2 = j < num;
                        if (flag2)
                        {
                            array[j] = (byte)(random.NextDouble() * 256.0);
                        }
                        else
                        {
                            array[j] = 0;
                        }
                        bool flag3 = array[j] > 0;
                        if (flag3)
                        {
                            flag = true;
                        }
                    }
                }
                while (array[0] == 0)
                {
                    array[0] = (byte)(random.NextDouble() * 256.0);
                }
                Console.Write("Round = " + i.ToString());
                BigInteger bigInteger4 = new BigInteger(array, num);
                bool flag4 = bigInteger4.modPow(bigInteger, bigInteger3).modPow(bigInteger2, bigInteger3) != bigInteger4;
                if (flag4)
                {
                    Console.WriteLine("\nError at round " + i.ToString());
                    Console.WriteLine(((bigInteger4 != null) ? bigInteger4.ToString() : null) + "\n");
                    break;
                }
                Console.WriteLine(" <PASSED>.");
            }
        }

        // Token: 0x060002F9 RID: 761 RVA: 0x0001B908 File Offset: 0x00019B08
        public static void RSATest2(int int_0)
        {
            Random random = new Random();
            byte[] array = new byte[64];
            byte[] byte_ = new byte[]
            {
                133,
                132,
                100,
                253,
                112,
                106,
                159,
                240,
                148,
                12,
                62,
                44,
                116,
                52,
                5,
                201,
                85,
                179,
                133,
                50,
                152,
                113,
                249,
                65,
                33,
                95,
                2,
                158,
                234,
                86,
                141,
                140,
                68,
                204,
                238,
                238,
                61,
                44,
                157,
                44,
                18,
                65,
                30,
                241,
                197,
                50,
                195,
                170,
                49,
                74,
                82,
                216,
                232,
                175,
                66,
                244,
                114,
                161,
                42,
                13,
                151,
                177,
                49,
                179
            };
            byte[] byte_2 = new byte[]
            {
                153,
                152,
                202,
                184,
                94,
                215,
                229,
                220,
                40,
                92,
                111,
                14,
                21,
                9,
                89,
                110,
                132,
                243,
                129,
                205,
                222,
                66,
                220,
                147,
                194,
                122,
                98,
                172,
                108,
                175,
                222,
                116,
                227,
                203,
                96,
                32,
                56,
                156,
                33,
                195,
                220,
                200,
                162,
                77,
                198,
                42,
                53,
                127,
                243,
                169,
                232,
                29,
                123,
                44,
                120,
                250,
                184,
                2,
                85,
                128,
                155,
                194,
                165,
                203
            };
            BigInteger bigInteger_ = new BigInteger(byte_);
            BigInteger bigInteger = new BigInteger(byte_2);
            BigInteger bigInteger2 = (bigInteger_ - 1) * (bigInteger - 1);
            BigInteger bigInteger3 = bigInteger_ * bigInteger;
            for (int i = 0; i < int_0; i++)
            {
                BigInteger bigInteger4 = bigInteger2.genCoPrime(512, random);
                BigInteger bigInteger5 = bigInteger4.modInverse(bigInteger2);
                Console.WriteLine("\ne =\n" + bigInteger4.ToString(10));
                Console.WriteLine("\nd =\n" + bigInteger5.ToString(10));
                Console.WriteLine("\nn =\n" + bigInteger3.ToString(10) + "\n");
                int num;
                for (num = 0; num == 0; num = (int)(random.NextDouble() * 65.0))
                {
                }
                bool flag = false;
                while (!flag)
                {
                    for (int j = 0; j < 64; j++)
                    {
                        bool flag2 = j < num;
                        if (flag2)
                        {
                            array[j] = (byte)(random.NextDouble() * 256.0);
                        }
                        else
                        {
                            array[j] = 0;
                        }
                        bool flag3 = array[j] > 0;
                        if (flag3)
                        {
                            flag = true;
                        }
                    }
                }
                while (array[0] == 0)
                {
                    array[0] = (byte)(random.NextDouble() * 256.0);
                }
                Console.Write("Round = " + i.ToString());
                BigInteger bigInteger6 = new BigInteger(array, num);
                bool flag4 = bigInteger6.modPow(bigInteger4, bigInteger3).modPow(bigInteger5, bigInteger3) != bigInteger6;
                if (flag4)
                {
                    Console.WriteLine("\nError at round " + i.ToString());
                    Console.WriteLine(((bigInteger6 != null) ? bigInteger6.ToString() : null) + "\n");
                    break;
                }
                Console.WriteLine(" <PASSED>.");
            }
        }

        // Token: 0x060002FA RID: 762 RVA: 0x0001BB4C File Offset: 0x00019D4C
        public static void SqrtTest(int int_0)
        {
            Random random = new Random();
            for (int i = 0; i < int_0; i++)
            {
                int num;
                for (num = 0; num == 0; num = (int)(random.NextDouble() * 1024.0))
                {
                }
                Console.Write("Round = " + i.ToString());
                BigInteger bigInteger = new BigInteger();
                bigInteger.genRandomBits(num, random);
                BigInteger bigInteger_ = bigInteger.sqrt();
                bool flag = (bigInteger_ + 1) * (bigInteger_ + 1) <= bigInteger;
                if (flag)
                {
                    Console.WriteLine("\nError at round " + i.ToString());
                    Console.WriteLine(((bigInteger != null) ? bigInteger.ToString() : null) + "\n");
                    break;
                }
                Console.WriteLine(" <PASSED>.");
            }
        }

        // Token: 0x04000124 RID: 292
        private const int maxLength = 70;

        // Token: 0x04000125 RID: 293
        public static readonly int[] primesBelow2000 = new int[]
        {
            2,
            3,
            5,
            7,
            11,
            13,
            17,
            19,
            23,
            29,
            31,
            37,
            41,
            43,
            47,
            53,
            59,
            61,
            67,
            71,
            73,
            79,
            83,
            89,
            97,
            101,
            103,
            107,
            109,
            113,
            127,
            131,
            137,
            139,
            149,
            151,
            157,
            163,
            167,
            173,
            179,
            181,
            191,
            193,
            197,
            199,
            211,
            223,
            227,
            229,
            233,
            239,
            241,
            251,
            257,
            263,
            269,
            271,
            277,
            281,
            283,
            293,
            307,
            311,
            313,
            317,
            331,
            337,
            347,
            349,
            353,
            359,
            367,
            373,
            379,
            383,
            389,
            397,
            401,
            409,
            419,
            421,
            431,
            433,
            439,
            443,
            449,
            457,
            461,
            463,
            467,
            479,
            487,
            491,
            499,
            503,
            509,
            521,
            523,
            541,
            547,
            557,
            563,
            569,
            571,
            577,
            587,
            593,
            599,
            601,
            607,
            613,
            617,
            619,
            631,
            641,
            643,
            647,
            653,
            659,
            661,
            673,
            677,
            683,
            691,
            701,
            709,
            719,
            727,
            733,
            739,
            743,
            751,
            757,
            761,
            769,
            773,
            787,
            797,
            809,
            811,
            821,
            823,
            827,
            829,
            839,
            853,
            857,
            859,
            863,
            877,
            881,
            883,
            887,
            907,
            911,
            919,
            929,
            937,
            941,
            947,
            953,
            967,
            971,
            977,
            983,
            991,
            997,
            1009,
            1013,
            1019,
            1021,
            1031,
            1033,
            1039,
            1049,
            1051,
            1061,
            1063,
            1069,
            1087,
            1091,
            1093,
            1097,
            1103,
            1109,
            1117,
            1123,
            1129,
            1151,
            1153,
            1163,
            1171,
            1181,
            1187,
            1193,
            1201,
            1213,
            1217,
            1223,
            1229,
            1231,
            1237,
            1249,
            1259,
            1277,
            1279,
            1283,
            1289,
            1291,
            1297,
            1301,
            1303,
            1307,
            1319,
            1321,
            1327,
            1361,
            1367,
            1373,
            1381,
            1399,
            1409,
            1423,
            1427,
            1429,
            1433,
            1439,
            1447,
            1451,
            1453,
            1459,
            1471,
            1481,
            1483,
            1487,
            1489,
            1493,
            1499,
            1511,
            1523,
            1531,
            1543,
            1549,
            1553,
            1559,
            1567,
            1571,
            1579,
            1583,
            1597,
            1601,
            1607,
            1609,
            1613,
            1619,
            1621,
            1627,
            1637,
            1657,
            1663,
            1667,
            1669,
            1693,
            1697,
            1699,
            1709,
            1721,
            1723,
            1733,
            1741,
            1747,
            1753,
            1759,
            1777,
            1783,
            1787,
            1789,
            1801,
            1811,
            1823,
            1831,
            1847,
            1861,
            1867,
            1871,
            1873,
            1877,
            1879,
            1889,
            1901,
            1907,
            1913,
            1931,
            1933,
            1949,
            1951,
            1973,
            1979,
            1987,
            1993,
            1997,
            1999
        };

        // Token: 0x04000126 RID: 294
        private uint[] data;

        // Token: 0x04000127 RID: 295
        public int dataLength;
    }
}
