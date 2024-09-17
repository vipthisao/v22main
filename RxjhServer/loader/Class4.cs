using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
    // Token: 0x0200015E RID: 350
    internal class Class4
    {
        // Token: 0x06001D88 RID: 7560 RVA: 0x0021E1FC File Offset: 0x0021C3FC
        public static T smethod_0<T>(ref T gparam_0)
        {
            return gparam_0;
        }

        // Token: 0x06001D89 RID: 7561 RVA: 0x0000C620 File Offset: 0x0000A820
        public static object smethod_1(object object_0)
        {
            return object_0;
        }

        // Token: 0x06001D8A RID: 7562 RVA: 0x0021E214 File Offset: 0x0021C414
        public static object[] smethod_2(object[] object_0, object object_1)
        {
            return new object[]
            {
                object_0,
                object_1
            };
        }

        // Token: 0x06001D8B RID: 7563 RVA: 0x0021E234 File Offset: 0x0021C434
        public static object[] smethod_3()
        {
            object[] array = new object[2];
            object[] array2 = array;
            array2[1] = new object();
            array2[0] = array2[1];
            return array2;
        }

        // Token: 0x06001D8C RID: 7564 RVA: 0x0021E260 File Offset: 0x0021C460
        private static int smethod_4(int int_5, byte[] byte_0)
        {
            return (int)byte_0[int_5] | (int)byte_0[int_5 + 1] << 8 | (int)byte_0[int_5 + 2] << 16 | (int)byte_0[int_5 + 3] << 24;
        }

        // Token: 0x06001D8D RID: 7565 RVA: 0x0021E290 File Offset: 0x0021C490
        private static int smethod_5(int int_5, DynamicILInfo dynamicILInfo_0, MethodBase methodBase_0, Type type_0)
        {
            Module module = Assembly.GetExecutingAssembly().GetModules()[0];
            ModuleHandle moduleHandle = module.ModuleHandle;
            Type[] array = null;
            Type[] array2 = null;
            RuntimeTypeHandle[] array3 = null;
            RuntimeTypeHandle[] array4 = null;
            bool flag = type_0 != null && type_0.IsGenericType;
            if (flag)
            {
                array = type_0.GetGenericArguments();
            }
            bool isGenericMethod = methodBase_0.IsGenericMethod;
            if (isGenericMethod)
            {
                array2 = methodBase_0.GetGenericArguments();
            }
            bool flag2 = array != null;
            if (flag2)
            {
                array3 = new RuntimeTypeHandle[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    array3[i] = array[i].TypeHandle;
                }
            }
            bool flag3 = array2 != null;
            if (flag3)
            {
                array4 = new RuntimeTypeHandle[array2.Length];
                for (int j = 0; j < array2.Length; j++)
                {
                    array4[j] = array2[j].TypeHandle;
                }
            }
            uint num = Class4.smethod_41(int_5);
            bool flag4 = num <= 100663296U;
            if (flag4)
            {
                bool flag5 = num <= 33554432U;
                if (flag5)
                {
                    bool flag6 = num != 16777216U && num != 33554432U;
                    if (flag6)
                    {
                        goto IL_3E7;
                    }
                }
                else
                {
                    bool flag7 = num == 67108864U;
                    if (flag7)
                    {
                        return dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveFieldHandle(int_5, array3, array4));
                    }
                    bool flag8 = num != 100663296U;
                    if (flag8)
                    {
                        goto IL_3E7;
                    }
                    bool flag9 = methodBase_0.DeclaringType == null || !methodBase_0.DeclaringType.IsGenericType || type_0 == null;
                    if (flag9)
                    {
                        MethodBase methodBase = module.ResolveMethod(int_5);
                        return (methodBase.DeclaringType == null) ? dynamicILInfo_0.GetTokenFor(methodBase.MethodHandle) : dynamicILInfo_0.GetTokenFor(methodBase.MethodHandle, methodBase.DeclaringType.TypeHandle);
                    }
                    MethodBase methodBase2 = module.ResolveMethod(int_5, array, array2);
                    bool flag10 = methodBase2.DeclaringType != null && methodBase_0.DeclaringType.IsGenericType;
                    if (flag10)
                    {
                        return dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveMethodHandle(int_5, array3, array4), type_0.TypeHandle);
                    }
                    methodBase2 = module.ResolveMethod(int_5);
                    return (methodBase2.DeclaringType == null) ? dynamicILInfo_0.GetTokenFor(methodBase2.MethodHandle) : dynamicILInfo_0.GetTokenFor(methodBase2.MethodHandle, methodBase2.DeclaringType.TypeHandle);
                }
            }
            else
            {
                bool flag11 = num <= 452984832U;
                if (flag11)
                {
                    bool flag12 = num != 167772160U;
                    if (flag12)
                    {
                        bool flag13 = num != 452984832U;
                        if (flag13)
                        {
                            goto IL_3E7;
                        }
                    }
                    else
                    {
                        MemberInfo memberInfo = module.ResolveMember(int_5, array, array2);
                        MemberTypes memberType = memberInfo.MemberType;
                        bool flag14 = memberType == MemberTypes.Constructor || memberType == MemberTypes.Method;
                        if (flag14)
                        {
                            return (memberInfo.DeclaringType == null) ? dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveMethodHandle(int_5, array3, array4)) : dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveMethodHandle(int_5, array3, array4), memberInfo.DeclaringType.TypeHandle);
                        }
                        bool flag15 = memberType == MemberTypes.Field;
                        if (flag15)
                        {
                            return dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveFieldHandle(int_5, array3, array4));
                        }
                        return int_5;
                    }
                }
                else
                {
                    bool flag16 = num == 721420288U;
                    if (flag16)
                    {
                        MemberInfo memberInfo2 = module.ResolveMember(int_5, array, array2);
                        return (memberInfo2.DeclaringType == null) ? dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveMethodHandle(int_5, array3, array4)) : dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveMethodHandle(int_5, array3, array4), memberInfo2.DeclaringType.TypeHandle);
                    }
                    bool flag17 = num != 1879048192U;
                    if (flag17)
                    {
                        goto IL_3E7;
                    }
                    string literal = module.ResolveString(int_5);
                    return dynamicILInfo_0.GetTokenFor(literal);
                }
            }
            return dynamicILInfo_0.GetTokenFor(moduleHandle.ResolveTypeHandle(int_5, array3, array4));
            IL_3E7:
            throw new Exception(string.Format("sense: unkown token type for 0x%{0:X}", int_5));
        }

        // Token: 0x06001D8E RID: 7566 RVA: 0x0021E6A0 File Offset: 0x0021C8A0
        private static int smethod_6(byte[] byte_0)
        {
            return (2 == (byte_0[0] & 3)) ? 1 : 0;
        }

        // Token: 0x06001D8F RID: 7567 RVA: 0x0021E6C0 File Offset: 0x0021C8C0
        private static int smethod_7(byte[] byte_0)
        {
            bool flag = Class4.smethod_6(byte_0) == 1;
            int result;
            if (flag)
            {
                result = 1;
            }
            else
            {
                int num = (int)byte_0[1];
                num &= 240;
                num >>= 4;
                result = num * 4;
            }
            return result;
        }

        // Token: 0x06001D90 RID: 7568 RVA: 0x0021E6FC File Offset: 0x0021C8FC
        private static int smethod_8(byte[] byte_0)
        {
            bool flag = Class4.smethod_6(byte_0) == 1;
            int result;
            if (flag)
            {
                int num = (int)byte_0[0];
                result = num / 4;
            }
            else
            {
                result = Class4.smethod_40(4, byte_0);
            }
            return result;
        }

        // Token: 0x06001D91 RID: 7569 RVA: 0x0021E734 File Offset: 0x0021C934
        private static int smethod_9(byte[] byte_0)
        {
            int num = 0;
            bool flag = Class4.smethod_6(byte_0) == 1;
            int result;
            if (flag)
            {
                result = 0;
            }
            else
            {
                int num2 = (int)byte_0[0];
                int num3 = (int)byte_0[1];
                num3 &= 15;
                num3 <<= 8;
                num2 = (num3 | num2);
                bool flag2 = (num2 & 8) == 8;
                if (flag2)
                {
                    num = 1;
                }
                result = num;
            }
            return result;
        }

        // Token: 0x06001D92 RID: 7570 RVA: 0x0021E790 File Offset: 0x0021C990
        private static int smethod_10(byte[] byte_0)
        {
            int num = Class4.smethod_7(byte_0);
            int num2 = Class4.smethod_8(byte_0);
            int num3 = num + num2;
            return (num3 + 3) / 4 * 4;
        }

        // Token: 0x06001D93 RID: 7571 RVA: 0x0021E7BC File Offset: 0x0021C9BC
        private static int smethod_11(byte[] byte_0)
        {
            int num = Class4.smethod_7(byte_0);
            int num2 = Class4.smethod_8(byte_0);
            int num3 = num + num2;
            num3 = (num3 + 3) / 4 * 4;
            bool flag = (byte_0[num3] & 64) == 64;
            int num4;
            if (flag)
            {
                num4 = Class4.smethod_39(num3 + 1, byte_0);
                int num5 = 24;
                int num6 = (num4 - 4) % 24;
                bool flag2 = num6 != 0;
                if (flag2)
                {
                    num4 += num5 - num6;
                }
                Class4.smethod_38(num4, num3 + 1, byte_0);
            }
            else
            {
                num4 = (int)byte_0[num3 + 1];
                int num7 = (num4 - 4) % 12;
                bool flag3 = num7 != 0;
                if (flag3)
                {
                    num4 += 12 - num7;
                }
                byte_0[num3 + 1] = (byte)num4;
            }
            return num4;
        }

        // Token: 0x06001D94 RID: 7572 RVA: 0x0021E864 File Offset: 0x0021CA64
        public static byte[] smethod_12(byte[] byte_0)
        {
            int num = Class4.smethod_8(byte_0);
            int sourceIndex = Class4.smethod_7(byte_0);
            byte[] array = new byte[num];
            Array.Copy(byte_0, sourceIndex, array, 0, num);
            return array;
        }

        // Token: 0x06001D95 RID: 7573 RVA: 0x0021E898 File Offset: 0x0021CA98
        public static byte[] smethod_13(byte[] byte_0)
        {
            int num = 0;
            int sourceIndex = 0;
            bool flag = Class4.smethod_9(byte_0) == 1;
            if (flag)
            {
                sourceIndex = Class4.smethod_10(byte_0);
                num = Class4.smethod_11(byte_0);
            }
            byte[] array = new byte[num];
            Array.Copy(byte_0, sourceIndex, array, 0, num);
            return array;
        }

        // Token: 0x06001D96 RID: 7574 RVA: 0x0021E8E0 File Offset: 0x0021CAE0
        public static int[] smethod_14(byte[] byte_0)
        {
            int[] array = new int[2]; // Initialize the result array

            // Check if the first byte is equal to 1
            if (Class4.smethod_6(byte_0) == 1)
            {
                // If yes, set the first element to 0 and the second to 8
                array[0] = 0;
                array[1] = 8;
            }
            else
            {
                // Otherwise, decode the first two bytes
                short num = (short)(byte_0[0] & 0xFF); // Convert to unsigned short
                short num2 = (short)(byte_0[1] & 0xFF); // Convert to unsigned short

                // Extract the lower 4 bits of the second byte and combine with the first byte
                num2 &= 15;
                num2 = (short)(num2 << 8);
                num = (short)(num2 | num);

                // Check if the decoded value satisfies a certain condition
                if ((num & Class4.int_3) == Class4.int_3)
                {
                    array[0] = 1;
                }

                // Calculate the second element using smethod_37 method
                array[1] = Class4.smethod_37(2, byte_0);
            }

            return array;
        }


        // Token: 0x06001D97 RID: 7575 RVA: 0x0021E954 File Offset: 0x0021CB54
        private static void smethod_15(uint uint_0)
        {
            byte[] byte_ = GClass21.smethod_17(uint_0, 16);
            GClass19.smethod_18(byte_);
            Class4.g_key = byte_;
        }

        // Token: 0x06001D98 RID: 7576 RVA: 0x0021E978 File Offset: 0x0021CB78
        private static void smethod_16(byte[] byte_0)
        {
            for (int i = 0; i < byte_0.Length; i++)
            {
                Console.Write(string.Format("{0:X2} ", byte_0[i]));
                bool flag = i % 16 == 15;
                if (flag)
                {
                    Console.Write("\n\t");
                }
            }
            Console.Write("\n");
        }

        // Token: 0x06001D99 RID: 7577 RVA: 0x0021E9D8 File Offset: 0x0021CBD8
        private static byte[] smethod_17(uint uint_0, int int_5, uint uint_1)
        {
            byte[] array = GClass21.smethod_17(uint_0, int_5);
            bool flag = Class4.g_key == null;
            if (flag)
            {
                Class4.smethod_15(uint_1);
            }
            bool flag2 = uint_1 > 0U;
            if (flag2)
            {
                Class8.Struct8 @struct = default(Class8.Struct8);
                Class8.smethod_0(ref @struct, Class4.g_key, Class4.g_key.Length);
                Class8.smethod_1(ref @struct, array, ref array, int_5);
            }
            return array;
        }

        // Token: 0x06001D9A RID: 7578 RVA: 0x0021EA3C File Offset: 0x0021CC3C
        private static byte[] smethod_18(uint uint_0, uint uint_1, MethodBase methodBase_0)
        {
            bool flag = uint_1 > 0U;
            byte[] result;
            if (flag)
            {
                result = GClass21.smethod_17(uint_0, (int)uint_1);
            }
            else
            {
                result = new byte[0];
            }
            return result;
        }

        // Token: 0x06001D9B RID: 7579 RVA: 0x0021EA6C File Offset: 0x0021CC6C
        private static byte[] smethod_19(uint uint_0, MethodBase methodBase_0)
        {
            bool flag = uint_0 > 0U;
            if (flag)
            {
                try
                {
                    byte[] byte_ = GClass21.smethod_17(uint_0, 4);
                    int num = 0;
                    int num2 = Class4.smethod_34(byte_, ref num);
                    return GClass21.smethod_17(uint_0 + (uint)num, num2);
                }
                catch (Exception)
                {
                    throw new Exception("sense reading local var sig error: " + methodBase_0.Name);
                }
            }
            return new byte[0];
        }

        // Token: 0x06001D9C RID: 7580 RVA: 0x0021EAD8 File Offset: 0x0021CCD8
        public static Class4.Class5 smethod_20(object object_0, MethodBase methodBase_0, uint uint_0, int int_5, uint uint_1, uint uint_2, uint uint_3, uint uint_4, int int_6)
        {
            Class4.Class5 result;
            try
            {
                Type type = null;
                type = ((methodBase_0.DeclaringType == null) ? object_0.GetType() : methodBase_0.DeclaringType);
                Class4.Struct7 key = default(Class4.Struct7);
                key.type_0 = type;
                key.int_0 = int_6;
                bool flag = false;
                Dictionary<Class4.Struct7, Class4.Struct6> dictionary = Class4.dm_dict;
                Dictionary<Class4.Struct7, Class4.Struct6> obj = dictionary;
                Class4.Struct6 @struct;
                lock (obj)
                {
                    flag = Class4.dm_dict.TryGetValue(key, out @struct);
                }
                bool flag2 = flag;
                if (flag2)
                {
                    bool flag3 = @struct.type_0 != type;
                    if (flag3)
                    {
                        throw new Class4.Exception0("sense: fail to match method owner type");
                    }
                    result = @struct.class5_0;
                }
                else
                {
                    Class4.Class5 @class = null;
                    byte[] byte_ = Class4.smethod_18(uint_1, uint_2, methodBase_0);
                    byte[] byte_2 = Class4.smethod_19(uint_3, methodBase_0);
                    byte[] byte_3 = Class4.smethod_17(uint_0, int_5, uint_4);
                    byte[] byte_4 = Class4.smethod_12(byte_3);
                    byte[] byte_5 = Class4.smethod_13(byte_3);
                    int[] int_7 = Class4.smethod_14(byte_3);
                    @class = (@struct.class5_0 = Class4.smethod_23(object_0, methodBase_0, byte_4, byte_, byte_2, byte_5, int_7, int_6));
                    @struct.type_0 = type;
                    Dictionary<Class4.Struct7, Class4.Struct6> dictionary2 = Class4.dm_dict;
                    Dictionary<Class4.Struct7, Class4.Struct6> obj2 = dictionary2;
                    lock (obj2)
                    {
                        Class4.dm_dict[key] = @struct;
                    }
                    result = @class;
                }
            }
            catch (Class4.Exception0 exception)
            {
                throw exception;
            }
            catch (Exception ex)
            {
                try
                {
                    StackTrace stackTrace = new StackTrace();
                    string text = "";
                    for (int i = 0; i < stackTrace.FrameCount; i++)
                    {
                        StackFrame frame = stackTrace.GetFrame(i);
                        MethodBase method = frame.GetMethod();
                        bool flag4 = method.ReflectedType != null;
                        if (flag4)
                        {
                            text = text + method.ReflectedType.ToString() + "\n";
                        }
                    }
                    throw new Class4.Exception0("sense: " + ex.Message + "\n" + text);
                }
                catch (Exception)
                {
                }
                throw new Exception("sense: " + ex.Message);
            }
            return result;
        }

        // Token: 0x06001D9D RID: 7581 RVA: 0x0021ED54 File Offset: 0x0021CF54
        public static void smethod_21()
        {
            MethodBase.GetCurrentMethod();
            DynamicMethod dynamicMethod = null;
            new object();
            dynamicMethod.Invoke(null, null);
        }

        // Token: 0x06001D9E RID: 7582 RVA: 0x0021ED7C File Offset: 0x0021CF7C
        private static string smethod_22(Type type_0)
        {
            return (type_0 == null) ? "null_type" : type_0.ToString();
        }

        // Token: 0x06001D9F RID: 7583 RVA: 0x0021EDA0 File Offset: 0x0021CFA0
        public static Class4.Class5 smethod_23(object object_0, MethodBase methodBase_0, byte[] byte_0, byte[] byte_1, byte[] byte_2, byte[] byte_3, int[] int_5, int int_6)
        {
            int metadataToken = methodBase_0.MetadataToken;
            Type type = (methodBase_0.DeclaringType == null) ? object_0.GetType() : methodBase_0.DeclaringType;
            MethodBase methodBase = (type != null) ? MethodBase.GetMethodFromHandle(methodBase_0.MethodHandle, type.TypeHandle) : MethodBase.GetMethodFromHandle(methodBase_0.MethodHandle);
            Type type_ = (methodBase_0.IsConstructor || methodBase_0.Name == ".cctor") ? typeof(void) : ((MethodInfo)methodBase).ReturnType;
            ParameterInfo[] parameters = methodBase.GetParameters();
            bool flag = (methodBase_0.Attributes & MethodAttributes.Static) != MethodAttributes.Static;
            Type[] array;
            if (flag)
            {
                array = new Type[parameters.Length + 1];
                array[0] = type;
            }
            else
            {
                array = new Type[parameters.Length];
            }
            for (int i = 0; i < parameters.Length; i++)
            {
                array[i + array.Length - parameters.Length] = parameters[i].ParameterType;
            }
            Class4.Class5 @class = (type != null) ? new Class4.Class5(methodBase_0.Name + "_", type_, array, type, true) : new Class4.Class5(methodBase_0.Name + "_", type_, array, methodBase_0.Module, true);
            DynamicILInfo dynamicILInfo = @class.dynamicMethod_0.GetDynamicILInfo();
            bool flag2 = int_5[0] == 1;
            if (flag2)
            {
                @class.dynamicMethod_0.InitLocals = true;
            }
            Class4.smethod_24(byte_0, methodBase_0, type, dynamicILInfo, int_5);
            SignatureHelper localVarSigHelper = SignatureHelper.GetLocalVarSigHelper();
            Type[] type_2 = null;
            Type[] type_3 = null;
            bool flag3 = type != null && type.IsGenericType;
            if (flag3)
            {
                type_2 = type.GetGenericArguments();
            }
            bool isGenericMethod = methodBase_0.IsGenericMethod;
            if (isGenericMethod)
            {
                type_3 = methodBase_0.GetGenericArguments();
            }
            bool flag4 = byte_1.Length != 0;
            if (flag4)
            {
                bool flag5 = Class4.smethod_25(byte_1, methodBase_0, dynamicILInfo, ref localVarSigHelper, type_2, type_3);
                if (flag5)
                {
                    dynamicILInfo.SetLocalSignature(localVarSigHelper.GetSignature());
                }
                else
                {
                    dynamicILInfo.SetLocalSignature(byte_2);
                }
            }
            else
            {
                DynamicILInfo dynamicILInfo2 = dynamicILInfo;
                byte[] array2 = new byte[2];
                array2[0] = 7;
                dynamicILInfo2.SetLocalSignature(array2);
            }
            bool flag6 = byte_3.Length != 0;
            if (flag6)
            {
                Class4.smethod_35(byte_3, methodBase_0, dynamicILInfo, type);
            }
            bool flag7 = @class == null;
            if (flag7)
            {
                throw new Exception("sense: Internal error: dynamic method is null");
            }
            return @class;
        }

        // Token: 0x06001DA0 RID: 7584 RVA: 0x0021EFE8 File Offset: 0x0021D1E8
        public static void smethod_24(byte[] byte_0, MethodBase methodBase_0, Type type_0, DynamicILInfo dynamicILInfo_0, int[] int_5)
        {
            byte[] array = new byte[byte_0.Length];
            Array.Copy(byte_0, array, byte_0.Length);
            ILReader ilreader = new ILReader(methodBase_0, byte_0);
            Class4.Class6 visitor = new Class4.Class6(dynamicILInfo_0, array, methodBase_0, type_0);
            ilreader.Accept(visitor);
            dynamicILInfo_0.SetCode(array, int_5[1]);
        }

        // Token: 0x06001DA1 RID: 7585 RVA: 0x0021F030 File Offset: 0x0021D230
        public static bool smethod_25(byte[] byte_0, MethodBase methodBase_0, DynamicILInfo dynamicILInfo_0, ref SignatureHelper signatureHelper_0, Type[] type_0, Type[] type_1)
        {
            int num = 0;
            bool result = true;
            int num2 = Class4.smethod_34(byte_0, ref num);
            bool flag = num2 == 7;
            if (flag)
            {
                int num3 = Class4.smethod_34(byte_0, ref num);
                for (int i = 0; i < num3; i++)
                {
                    Type type = Class4.smethod_31(dynamicILInfo_0, byte_0, ref num, type_0, type_1);
                    bool flag2 = type == null;
                    if (flag2)
                    {
                        throw new Exception("fail to get_local_type");
                    }
                    signatureHelper_0.AddArgument(type);
                }
            }
            return result;
        }

        // Token: 0x06001DA2 RID: 7586 RVA: 0x00009679 File Offset: 0x00007879
        private static void smethod_26(string string_1)
        {
            Debug.Write(string_1);
        }

        // Token: 0x06001DA3 RID: 7587 RVA: 0x00009683 File Offset: 0x00007883
        private static void smethod_27(string string_1)
        {
            Debug.WriteLine(string_1);
        }

        // Token: 0x06001DA4 RID: 7588 RVA: 0x0021F0B0 File Offset: 0x0021D2B0
        private static void smethod_28()
        {
            string name = Assembly.GetExecutingAssembly().GetModules()[0].Name;
            string text = DateTime.Now.ToLocalTime().ToString("yyyy.MM.dd_hh.mm.ss");
            string str = string.Concat(new string[]
            {
                "log_",
                name,
                "_dynamic_",
                text,
                ".txt"
            });
            bool flag = !Directory.Exists("d:");
            if (flag)
            {
                Class4.string_0 = str;
            }
            else
            {
                bool flag2 = !Directory.Exists("d:\\log");
                if (flag2)
                {
                    Directory.CreateDirectory("d:\\log");
                }
                bool flag3 = Directory.Exists("d:\\log");
                if (flag3)
                {
                    Class4.string_0 = "d:\\log\\" + str;
                }
            }
            Debug.Write("log file: " + Class4.string_0);
            Class4.streamWriter_1 = new StreamWriter(Class4.string_0, false);
            bool flag4 = Class4.streamWriter_1 != null;
            if (flag4)
            {
                Class4.streamWriter_1.WriteLine(DateTime.Now.ToLocalTime().ToString());
                Class4.streamWriter_1.Close();
                Class4.streamWriter_1 = new StreamWriter(Class4.string_0, true);
            }
        }

        // Token: 0x06001DA5 RID: 7589 RVA: 0x0021F1E8 File Offset: 0x0021D3E8
        private static void smethod_29(string string_1)
        {
            try
            {
                Class4.int_4++;
                bool flag = Class4.int_4 >= 100;
                if (flag)
                {
                    Class4.int_4 = 0;
                    Class4.streamWriter_1.Close();
                    Class4.streamWriter_1 = new StreamWriter(Class4.string_0, true);
                }
                bool flag2 = Class4.streamWriter_1 == null;
                if (flag2)
                {
                    Class4.smethod_28();
                }
                bool flag3 = Class4.streamWriter_1 != null;
                if (flag3)
                {
                    Class4.streamWriter_1.Write(string_1);
                    Class4.streamWriter_1.Flush();
                }
                else
                {
                    Debug.Write("fail to output: " + string_1);
                }
            }
            catch (Exception ex)
            {
                Debug.Write("fail to output: " + string_1 + "as " + ex.Message);
            }
        }

        // Token: 0x06001DA6 RID: 7590 RVA: 0x0021F2B8 File Offset: 0x0021D4B8
        private static void smethod_30(string string_1)
        {
            try
            {
                Class4.int_4++;
                bool flag = Class4.int_4 >= 100;
                if (flag)
                {
                    Class4.int_4 = 0;
                    Class4.streamWriter_1.Close();
                    Class4.streamWriter_1 = new StreamWriter(Class4.string_0, true);
                }
                bool flag2 = Class4.streamWriter_1 == null;
                if (flag2)
                {
                    Class4.smethod_28();
                }
                bool flag3 = Class4.streamWriter_1 != null;
                if (flag3)
                {
                    Class4.streamWriter_1.WriteLine(string_1);
                    Class4.streamWriter_1.Flush();
                }
                else
                {
                    Debug.Write("fail to outputline: " + string_1);
                }
            }
            catch (Exception ex)
            {
                Debug.Write("fail to outputline: " + string_1 + "as " + ex.Message);
            }
        }

        // Token: 0x06001DA7 RID: 7591 RVA: 0x0021F388 File Offset: 0x0021D588
        public static Type smethod_31(DynamicILInfo dynamicILInfo_0, byte[] byte_0, ref int int_5, Type[] type_0, Type[] type_1)
        {
            Type result = null;
            Module module = Assembly.GetExecutingAssembly().GetModules()[0];
            int num = (int)byte_0[int_5];
            int_5++;
            switch (num)
            {
                case 0:
                    return null;
                case 1:
                    return Type.GetType("System.Void");
                case 2:
                    return Type.GetType("System.Boolean");
                case 3:
                    return Type.GetType("System.Char");
                case 4:
                    return Type.GetType("System.SByte");
                case 5:
                    return Type.GetType("System.Byte");
                case 6:
                    return Type.GetType("System.Int16");
                case 7:
                    return Type.GetType("System.UInt16");
                case 8:
                    return Type.GetType("System.Int32");
                case 9:
                    return Type.GetType("System.UInt32");
                case 10:
                    return Type.GetType("System.Int64");
                case 11:
                    return Type.GetType("System.UInt64");
                case 12:
                    return Type.GetType("System.Single");
                case 13:
                    return Type.GetType("System.Double");
                case 14:
                    return Type.GetType("System.String");
                case 15:
                case 22:
                case 27:
                case 31:
                case 32:
                case 33:
                    return result;
                case 16:
                    {
                        Class4.smethod_30("ref is commited");
                        Type type = Class4.smethod_31(dynamicILInfo_0, byte_0, ref int_5, type_0, type_1);
                        return type.MakeByRefType();
                    }
                case 17:
                case 18:
                    {
                        int metadataToken = Class4.smethod_32(byte_0, ref int_5);
                        return module.ResolveType(metadataToken);
                    }
                case 19:
                    {
                        int num2 = Class4.smethod_34(byte_0, ref int_5);
                        bool flag = type_0 != null;
                        if (flag)
                        {
                            return type_0[num2];
                        }
                        return result;
                    }
                case 20:
                    {
                        Type type2 = Class4.smethod_31(dynamicILInfo_0, byte_0, ref int_5, type_0, type_1);
                        bool flag2 = type2 != null;
                        if (flag2)
                        {
                            int num3 = Class4.smethod_34(byte_0, ref int_5);
                            int num4 = Class4.smethod_34(byte_0, ref int_5);
                            int[] array = new int[num3];
                            for (int i = 0; i < num4; i++)
                            {
                                array[i] = Class4.smethod_34(byte_0, ref int_5);
                            }
                            int num5 = Class4.smethod_34(byte_0, ref int_5);
                            int[] array2 = new int[num5];
                            for (int j = 0; j < num5; j++)
                            {
                                array2[j] = Class4.smethod_34(byte_0, ref int_5);
                            }
                            Array array3 = Array.CreateInstance(type2, array, array2);
                            return array3.GetType();
                        }
                        return result;
                    }
                case 21:
                    {
                        Class4.Enum1 @enum = (Class4.Enum1)Class4.smethod_34(byte_0, ref int_5);
                        bool flag3 = @enum == Class4.Enum1.ELEMENT_TYPE_VALUETYPE || @enum == Class4.Enum1.ELEMENT_TYPE_CLASS;
                        if (flag3)
                        {
                            int metadataToken2 = Class4.smethod_32(byte_0, ref int_5);
                            int num6 = Class4.smethod_34(byte_0, ref int_5);
                            Type[] array4 = new Type[num6];
                            for (int k = 0; k < num6; k++)
                            {
                                array4[k] = Class4.smethod_31(dynamicILInfo_0, byte_0, ref int_5, type_0, type_1);
                            }
                            Type type3 = module.ResolveType(metadataToken2);
                            return type3.MakeGenericType(array4);
                        }
                        return result;
                    }
                case 24:
                    return Type.GetType("System.IntPtr");
                case 25:
                    return Type.GetType("System.UIntPtr");
                case 28:
                    return Type.GetType("System.Object");
                case 29:
                    {
                        Type type4 = Class4.smethod_31(dynamicILInfo_0, byte_0, ref int_5, type_0, type_1);
                        bool flag4 = type4 != null;
                        if (flag4)
                        {
                            Array array5 = Array.CreateInstance(type4, 0);
                            return array5.GetType();
                        }
                        return result;
                    }
                case 30:
                    {
                        int num7 = Class4.smethod_34(byte_0, ref int_5);
                        bool flag5 = type_1 != null;
                        if (flag5)
                        {
                            return type_1[num7];
                        }
                        return result;
                    }
            }
            throw new Exception("sense: unkown local type in sig");
        }

        // Token: 0x06001DA8 RID: 7592 RVA: 0x0021F77C File Offset: 0x0021D97C
        public static int smethod_32(byte[] byte_0, ref int int_5)
        {
            int result = (int)byte_0[int_5] + ((int)byte_0[int_5 + 1] << 8) + ((int)byte_0[int_5 + 2] << 16) + ((int)byte_0[int_5 + 3] << 24);
            int_5 += 4;
            return result;
        }

        // Token: 0x06001DA9 RID: 7593 RVA: 0x0021F7B8 File Offset: 0x0021D9B8
        public static int smethod_33(byte[] byte_0, ref int int_5)
        {
            int num = Class4.smethod_34(byte_0, ref int_5);
            switch (num & 3)
            {
                case 0:
                    num = (33554432 | num >> 2);
                    break;
                case 1:
                    num = (16777216 | num >> 2);
                    break;
                case 2:
                    num = (452984832 | num >> 2);
                    break;
                case 3:
                    num = (1912602624 | num >> 2);
                    break;
            }
            return num;
        }

        // Token: 0x06001DAA RID: 7594 RVA: 0x0021F824 File Offset: 0x0021DA24
        public static int smethod_34(byte[] byte_0, ref int int_5)
        {
            int result = 0;
            bool flag = (byte_0[int_5] & 128) == 0;
            if (flag)
            {
                result = (int)byte_0[int_5];
                int_5++;
            }
            else
            {
                bool flag2 = (byte_0[int_5] & 192) == 128;
                if (flag2)
                {
                    result = ((int)(byte_0[int_5] & 63) << 8 | (int)byte_0[int_5 + 1]);
                    int_5 += 2;
                }
                else
                {
                    bool flag3 = (byte_0[int_5] & 224) == 192;
                    if (flag3)
                    {
                        result = ((int)(byte_0[int_5] & 31) << 24 | (int)byte_0[int_5 + 1] << 16 | (int)byte_0[int_5 + 2] << 8 | (int)byte_0[int_5 + 3]);
                        int_5 += 4;
                    }
                }
            }
            return result;
        }

        // Token: 0x06001DAB RID: 7595 RVA: 0x0021F8D0 File Offset: 0x0021DAD0
        public static void smethod_35(byte[] byte_0, MethodBase methodBase_0, DynamicILInfo dynamicILInfo_0, Type type_0)
        {
            bool flag = byte_0 != null;
            if (flag)
            {
                bool flag2 = false;
                byte[] array = new byte[byte_0.Length];
                Array.Copy(byte_0, array, byte_0.Length);
                bool flag3 = byte_0.Length != 0 && (byte_0[0] & 63) == 1;
                if (flag3)
                {
                    bool flag4 = (byte_0[0] & 64) == 64;
                    if (flag4)
                    {
                        flag2 = true;
                    }
                    int num = flag2 ? Class4.smethod_39(1, array) : ((int)array[1]);
                    for (int i = 4; i < num; i += (flag2 ? 24 : 12))
                    {
                        int num2 = flag2 ? Class4.smethod_40(i, array) : Class4.smethod_37(i, array);
                        bool flag5 = (num2 & 1) != 1;
                        if (flag5)
                        {
                            int num3 = Class4.smethod_40(i + (flag2 ? 20 : 8), array);
                            bool flag6 = (num3 & 16777215) != 0;
                            if (flag6)
                            {
                                num3 = Class4.smethod_5(num3, dynamicILInfo_0, methodBase_0, type_0);
                                bool flag7 = (num3 & 16777215) != 0;
                                if (flag7)
                                {
                                    Class4.smethod_36(num3, i + (flag2 ? 20 : 8), array);
                                }
                            }
                            else
                            {
                                Class4.smethod_36(0, i + (flag2 ? 20 : 8), array);
                            }
                        }
                    }
                }
                dynamicILInfo_0.SetExceptions(array);
            }
        }

        // Token: 0x06001DAC RID: 7596 RVA: 0x0000968D File Offset: 0x0000788D
        private static void smethod_36(int int_5, int int_6, byte[] byte_0)
        {
            byte_0[int_6++] = (byte)int_5;
            byte_0[int_6++] = (byte)(int_5 >> 8);
            byte_0[int_6++] = (byte)(int_5 >> 16);
            byte_0[int_6++] = (byte)(int_5 >> 24);
        }

        // Token: 0x06001DAD RID: 7597 RVA: 0x0021FA08 File Offset: 0x0021DC08
        public static int smethod_37(int int_5, byte[] byte_0)
        {
            return (int)byte_0[int_5] | (int)byte_0[int_5 + 1] << 8;
        }

        // Token: 0x06001DAE RID: 7598 RVA: 0x000096C0 File Offset: 0x000078C0
        public static void smethod_38(int int_5, int int_6, byte[] byte_0)
        {
            byte_0[int_6++] = (byte)int_5;
            byte_0[int_6++] = (byte)(int_5 >> 8);
            byte_0[int_6++] = (byte)(int_5 >> 16);
        }

        // Token: 0x06001DAF RID: 7599 RVA: 0x0021FA28 File Offset: 0x0021DC28
        public static int smethod_39(int int_5, byte[] byte_0)
        {
            return (int)byte_0[int_5] | (int)byte_0[int_5 + 1] << 8 | (int)byte_0[int_5 + 2] << 16;
        }

        // Token: 0x06001DB0 RID: 7600 RVA: 0x0021E260 File Offset: 0x0021C460
        public static int smethod_40(int int_5, byte[] byte_0)
        {
            return (int)byte_0[int_5] | (int)byte_0[int_5 + 1] << 8 | (int)byte_0[int_5 + 2] << 16 | (int)byte_0[int_5 + 3] << 24;
        }

        // Token: 0x06001DB1 RID: 7601 RVA: 0x0021FA50 File Offset: 0x0021DC50
        private static uint smethod_41(int int_5)
        {
            return (uint)(int_5 & -16777216);
        }

        // Token: 0x04001528 RID: 5416
        private static Dictionary<Class4.Struct7, Class4.Struct6> dm_dict = new Dictionary<Class4.Struct7, Class4.Struct6>();

        // Token: 0x04001529 RID: 5417
        private static byte[] rc4_key = new byte[]
        {
            114,
            99,
            52,
            95,
            107,
            101,
            121,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0
        };

        // Token: 0x0400152A RID: 5418
        public static int int_0 = 2;

        // Token: 0x0400152B RID: 5419
        public static int int_1 = 3;

        // Token: 0x0400152C RID: 5420
        public static int int_2 = 8;

        // Token: 0x0400152D RID: 5421
        public static int int_3 = 16;

        // Token: 0x0400152E RID: 5422
        private static byte[] g_key = null;

        // Token: 0x0400152F RID: 5423
        public static StreamWriter streamWriter_0 = null;

        // Token: 0x04001530 RID: 5424
        public static bool bool_0 = true;

        // Token: 0x04001531 RID: 5425
        private static StreamWriter streamWriter_1 = null;

        // Token: 0x04001532 RID: 5426
        private static string string_0 = "log.txt";

        // Token: 0x04001533 RID: 5427
        private static int int_4 = 0;

        // Token: 0x0200015F RID: 351
        private struct Struct6
        {
            // Token: 0x04001534 RID: 5428
            public Type type_0;

            // Token: 0x04001535 RID: 5429
            public Class4.Class5 class5_0;
        }

        // Token: 0x02000160 RID: 352
        private class Exception0 : Exception
        {
            // Token: 0x06001DB4 RID: 7604 RVA: 0x000096E6 File Offset: 0x000078E6
            public Exception0(string string_0) : base(string_0)
            {
            }
        }

        // Token: 0x02000161 RID: 353
        private class Class6 : GClass0
        {
            // Token: 0x06001DB5 RID: 7605 RVA: 0x000096F1 File Offset: 0x000078F1
            public Class6(DynamicILInfo dynamicILInfo_1, byte[] byte_0, MethodBase methodBase_1, Type type_1)
            {
                this.dynamicILInfo_0 = dynamicILInfo_1;
                this.code = byte_0;
                this.methodBase_0 = methodBase_1;
                this.type_0 = type_1;
            }

            // Token: 0x06001DB6 RID: 7606 RVA: 0x0021FADC File Offset: 0x0021DCDC
            public override void VisitInlineMethodInstruction(GClass12 gclass12_0)
            {
                RuntimeMethodHandle methodHandle = gclass12_0.Method.MethodHandle;
                int int_ = Class4.smethod_5(gclass12_0.Token, this.dynamicILInfo_0, this.methodBase_0, this.type_0);
                this.method_0(int_, gclass12_0.Offset + gclass12_0.OpCode.Size);
            }

            // Token: 0x06001DB7 RID: 7607 RVA: 0x0021FB34 File Offset: 0x0021DD34
            public override void VisitInlineSigInstruction(GClass14 gclass14_0)
            {
                this.method_0(this.dynamicILInfo_0.GetTokenFor(gclass14_0.Signature), gclass14_0.Offset + gclass14_0.OpCode.Size);
            }

            // Token: 0x06001DB8 RID: 7608 RVA: 0x0021FB70 File Offset: 0x0021DD70
            public override void VisitInlineFieldInstruction(GClass11 gclass11_0)
            {
                int int_ = Class4.smethod_5(gclass11_0.Token, this.dynamicILInfo_0, this.methodBase_0, this.type_0);
                this.method_0(int_, gclass11_0.Offset + gclass11_0.OpCode.Size);
            }

            // Token: 0x06001DB9 RID: 7609 RVA: 0x0021FBBC File Offset: 0x0021DDBC
            public override void VisitInlineStringInstruction(GClass16 gclass16_0)
            {
                this.method_0(this.dynamicILInfo_0.GetTokenFor(gclass16_0.String), gclass16_0.Offset + gclass16_0.OpCode.Size);
            }

            // Token: 0x06001DBA RID: 7610 RVA: 0x0021FBF8 File Offset: 0x0021DDF8
            public override void VisitInlineTypeInstruction(GClass13 gclass13_0)
            {
                int int_ = Class4.smethod_5(gclass13_0.Token, this.dynamicILInfo_0, this.methodBase_0, this.type_0);
                this.method_0(int_, gclass13_0.Offset + gclass13_0.OpCode.Size);
            }

            // Token: 0x06001DBB RID: 7611 RVA: 0x0021FC44 File Offset: 0x0021DE44
            public override void VisitInlineTokInstruction(GClass15 gclass15_0)
            {
                MemberInfo member = gclass15_0.Member;
                int int_ = Class4.smethod_5(gclass15_0.Token, this.dynamicILInfo_0, this.methodBase_0, this.type_0);
                this.method_0(int_, gclass15_0.Offset + gclass15_0.OpCode.Size);
            }

            // Token: 0x06001DBC RID: 7612 RVA: 0x0021FC94 File Offset: 0x0021DE94
            private void method_0(int int_0, int int_1)
            {
                this.code[int_1++] = (byte)int_0;
                this.code[int_1++] = (byte)(int_0 >> 8);
                this.code[int_1++] = (byte)(int_0 >> 16);
                this.code[int_1++] = (byte)(int_0 >> 24);
            }

            // Token: 0x04001536 RID: 5430
            private DynamicILInfo dynamicILInfo_0;

            // Token: 0x04001537 RID: 5431
            private byte[] code;

            // Token: 0x04001538 RID: 5432
            private MethodBase methodBase_0;

            // Token: 0x04001539 RID: 5433
            private Type type_0;
        }

        // Token: 0x02000162 RID: 354
        public struct Struct7
        {
            // Token: 0x0400153A RID: 5434
            public Type type_0;

            // Token: 0x0400153B RID: 5435
            public int int_0;
        }

        // Token: 0x02000163 RID: 355
        public class Class5
        {
            // Token: 0x06001DBD RID: 7613 RVA: 0x00009718 File Offset: 0x00007918
            public Class5(string string_2, Type type_0, Type[] type_1, Module module_0, bool bool_0)
            {
                this.dynamicMethod_0 = new DynamicMethod(string_2, type_0, type_1, module_0, bool_0);
            }

            // Token: 0x06001DBE RID: 7614 RVA: 0x0000973F File Offset: 0x0000793F
            public Class5(string string_2, Type type_0, Type[] type_1, Type type_2, bool bool_0)
            {
                this.dynamicMethod_0 = new DynamicMethod(string_2, type_0, type_1, type_2, bool_0);
            }

            // Token: 0x06001DBF RID: 7615 RVA: 0x0021FCE8 File Offset: 0x0021DEE8
            public object method_0(object object_0, object[] object_1)
            {
                string str = Class4.Class5.string_1;
                StackTrace stackTrace = new StackTrace();
                StackFrame frame = stackTrace.GetFrame(1);
                MethodBase method = frame.GetMethod();
                string text = method.ToString();
                bool flag = method.ReflectedType != null;
                if (flag)
                {
                    text += method.ReflectedType.ToString();
                }
                object result;
                try
                {
                    Class4.smethod_30(str + text);
                    Class4.Class5.string_1 += "    ";
                    object obj = this.dynamicMethod_0.Invoke(object_0, object_1);
                    Class4.smethod_30(str + "--" + text + "/>");
                    Class4.Class5.string_1 = str;
                    result = obj;
                }
                catch (TargetInvocationException ex)
                {
                    try
                    {
                        Class4.Class5.string_1 = str;
                        string text2 = "---------------------------------------------loader catch inner exception: " + ex.InnerException.Message;
                        string text3 = "\t----" + DateTime.Now.ToString() + " method name: " + this.string_0;
                        Class4.smethod_30(text2);
                        Class4.smethod_30(text3);
                    }
                    catch (Exception)
                    {
                    }
                    throw ex.InnerException;
                }
                catch (Exception ex2)
                {
                    Class4.Class5.string_1 = str;
                    string text4 = "---------------------------------------------loader catch system exception: " + ex2.InnerException.Message;
                    string text5 = "\t----" + DateTime.Now.ToString() + " method name: " + this.string_0;
                    Class4.smethod_30(text4);
                    Class4.smethod_30(text5);
                    throw ex2;
                }
                return result;
            }

            // Token: 0x0400153C RID: 5436
            public DynamicMethod dynamicMethod_0;

            // Token: 0x0400153D RID: 5437
            public string string_0 = "";

            // Token: 0x0400153E RID: 5438
            private static string string_1 = "";
        }

        // Token: 0x02000164 RID: 356
        public enum Enum0
        {
            // Token: 0x04001540 RID: 5440
            mdtModule,
            // Token: 0x04001541 RID: 5441
            mdtTypeRef = 16777216,
            // Token: 0x04001542 RID: 5442
            mdtTypeDef = 33554432,
            // Token: 0x04001543 RID: 5443
            mdtFieldDef = 67108864,
            // Token: 0x04001544 RID: 5444
            mdtMethodDef = 100663296,
            // Token: 0x04001545 RID: 5445
            mdtParamDef = 134217728,
            // Token: 0x04001546 RID: 5446
            mdtInterfaceImpl = 150994944,
            // Token: 0x04001547 RID: 5447
            mdtMemberRef = 167772160,
            // Token: 0x04001548 RID: 5448
            mdtCustomAttribute = 201326592,
            // Token: 0x04001549 RID: 5449
            mdtPermission = 234881024,
            // Token: 0x0400154A RID: 5450
            mdtSignature = 285212672,
            // Token: 0x0400154B RID: 5451
            mdtEvent = 335544320,
            // Token: 0x0400154C RID: 5452
            mdtProperty = 385875968,
            // Token: 0x0400154D RID: 5453
            mdtMethodImpl = 419430400,
            // Token: 0x0400154E RID: 5454
            mdtModuleRef = 436207616,
            // Token: 0x0400154F RID: 5455
            mdtTypeSpec = 452984832,
            // Token: 0x04001550 RID: 5456
            mdtAssembly = 536870912,
            // Token: 0x04001551 RID: 5457
            mdtAssemblyRef = 587202560,
            // Token: 0x04001552 RID: 5458
            mdtFile = 637534208,
            // Token: 0x04001553 RID: 5459
            mdtExportedType = 654311424,
            // Token: 0x04001554 RID: 5460
            mdtManifestResource = 671088640,
            // Token: 0x04001555 RID: 5461
            mdtGenericParam = 704643072,
            // Token: 0x04001556 RID: 5462
            mdtMethodSpec = 721420288,
            // Token: 0x04001557 RID: 5463
            mdtGenericParamConstraint = 738197504,
            // Token: 0x04001558 RID: 5464
            mdtString = 1879048192,
            // Token: 0x04001559 RID: 5465
            mdtName = 1895825408,
            // Token: 0x0400155A RID: 5466
            mdtBaseType = 1912602624
        }

        // Token: 0x02000165 RID: 357
        public enum Enum1
        {
            // Token: 0x0400155C RID: 5468
            ELEMENT_TYPE_END,
            // Token: 0x0400155D RID: 5469
            ELEMENT_TYPE_VOID,
            // Token: 0x0400155E RID: 5470
            ELEMENT_TYPE_BOOLEAN,
            // Token: 0x0400155F RID: 5471
            ELEMENT_TYPE_CHAR,
            // Token: 0x04001560 RID: 5472
            ELEMENT_TYPE_I1,
            // Token: 0x04001561 RID: 5473
            ELEMENT_TYPE_U1,
            // Token: 0x04001562 RID: 5474
            ELEMENT_TYPE_I2,
            // Token: 0x04001563 RID: 5475
            ELEMENT_TYPE_U2,
            // Token: 0x04001564 RID: 5476
            ELEMENT_TYPE_I4,
            // Token: 0x04001565 RID: 5477
            ELEMENT_TYPE_U4,
            // Token: 0x04001566 RID: 5478
            ELEMENT_TYPE_I8,
            // Token: 0x04001567 RID: 5479
            ELEMENT_TYPE_U8,
            // Token: 0x04001568 RID: 5480
            ELEMENT_TYPE_R4,
            // Token: 0x04001569 RID: 5481
            ELEMENT_TYPE_R8,
            // Token: 0x0400156A RID: 5482
            ELEMENT_TYPE_STRING,
            // Token: 0x0400156B RID: 5483
            ELEMENT_TYPE_PTR,
            // Token: 0x0400156C RID: 5484
            ELEMENT_TYPE_BYREF,
            // Token: 0x0400156D RID: 5485
            ELEMENT_TYPE_VALUETYPE,
            // Token: 0x0400156E RID: 5486
            ELEMENT_TYPE_CLASS,
            // Token: 0x0400156F RID: 5487
            ELEMENT_TYPE_VAR,
            // Token: 0x04001570 RID: 5488
            ELEMENT_TYPE_ARRAY,
            // Token: 0x04001571 RID: 5489
            ELEMENT_TYPE_GENERICINST,
            // Token: 0x04001572 RID: 5490
            ELEMENT_TYPE_TYPEDBYREF,
            // Token: 0x04001573 RID: 5491
            ELEMENT_TYPE_I = 24,
            // Token: 0x04001574 RID: 5492
            ELEMENT_TYPE_U,
            // Token: 0x04001575 RID: 5493
            ELEMENT_TYPE_FNPTR = 27,
            // Token: 0x04001576 RID: 5494
            ELEMENT_TYPE_OBJECT,
            // Token: 0x04001577 RID: 5495
            ELEMENT_TYPE_SZARRAY,
            // Token: 0x04001578 RID: 5496
            ELEMENT_TYPE_MVAR,
            // Token: 0x04001579 RID: 5497
            ELEMENT_TYPE_CMOD_REQD,
            // Token: 0x0400157A RID: 5498
            ELEMENT_TYPE_CMOD_OPT,
            // Token: 0x0400157B RID: 5499
            ELEMENT_TYPE_INTERNAL,
            // Token: 0x0400157C RID: 5500
            ELEMENT_TYPE_MAX,
            // Token: 0x0400157D RID: 5501
            ELEMENT_TYPE_MODIFIER = 64,
            // Token: 0x0400157E RID: 5502
            ELEMENT_TYPE_SENTINEL,
            // Token: 0x0400157F RID: 5503
            ELEMENT_TYPE_PINNED = 69
        }

        // Token: 0x02000166 RID: 358
        public enum Enum2
        {
            // Token: 0x04001581 RID: 5505
            IMAGE_CEE_CS_CALLCONV_DEFAULT,
            // Token: 0x04001582 RID: 5506
            IMAGE_CEE_CS_CALLCONV_VARARG = 5,
            // Token: 0x04001583 RID: 5507
            IMAGE_CEE_CS_CALLCONV_FIELD,
            // Token: 0x04001584 RID: 5508
            IMAGE_CEE_CS_CALLCONV_LOCAL_SIG,
            // Token: 0x04001585 RID: 5509
            IMAGE_CEE_CS_CALLCONV_PROPERTY,
            // Token: 0x04001586 RID: 5510
            IMAGE_CEE_CS_CALLCONV_UNMGD,
            // Token: 0x04001587 RID: 5511
            IMAGE_CEE_CS_CALLCONV_GENERICINST,
            // Token: 0x04001588 RID: 5512
            IMAGE_CEE_CS_CALLCONV_NATIVEVARARG,
            // Token: 0x04001589 RID: 5513
            IMAGE_CEE_CS_CALLCONV_MAX,
            // Token: 0x0400158A RID: 5514
            IMAGE_CEE_CS_CALLCONV_MASK = 15,
            // Token: 0x0400158B RID: 5515
            IMAGE_CEE_CS_CALLCONV_HASTHIS = 32,
            // Token: 0x0400158C RID: 5516
            IMAGE_CEE_CS_CALLCONV_EXPLICITTHIS = 64,
            // Token: 0x0400158D RID: 5517
            IMAGE_CEE_CS_CALLCONV_GENERIC = 16
        }
    }
}
