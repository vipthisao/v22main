using System;
using System.Runtime.InteropServices;
using System.Text;

namespace RxjhServer
{
    // Token: 0x02000032 RID: 50
    public class AtapiDevicea
    {
        // Token: 0x06000268 RID: 616
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern int CloseHandle(IntPtr intptr_0);

        // Token: 0x06000269 RID: 617
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateFile(string string_0, uint uint_0, uint uint_1, IntPtr intptr_0, uint uint_2, uint uint_3, IntPtr intptr_1);

        // Token: 0x0600026A RID: 618
        [DllImport("kernel32.dll")]
        private static extern int DeviceIoControl(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, uint uint_1, ref GetVersionOutParams getVersionOutParams_0, uint uint_2, ref uint uint_3, [Out] IntPtr intptr_2);

        // Token: 0x0600026B RID: 619
        [DllImport("kernel32.dll")]
        private static extern int DeviceIoControl(IntPtr intptr_0, uint uint_0, ref SendCmdInParams sendCmdInParams_0, uint uint_1, ref SendCmdOutParams sendCmdOutParams_0, uint uint_2, ref uint uint_3, [Out] IntPtr intptr_1);

        // Token: 0x0600026C RID: 620 RVA: 0x00016A30 File Offset: 0x00014C30
        public static HardDiskInfo GetHddInfo(byte byte_0)
        {
            HardDiskInfo result;
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Win32S:
                    throw new NotSupportedException("Win32s   is   not   supported.");
                case PlatformID.Win32Windows:
                    result = AtapiDevicea.smethod_0(byte_0);
                    break;
                case PlatformID.Win32NT:
                    result = AtapiDevicea.smethod_1(byte_0);
                    break;
                case PlatformID.WinCE:
                    throw new NotSupportedException("WinCE   is   not   supported.");
                default:
                    throw new NotSupportedException("Unknown   Platform.");
            }
            return result;
        }

        // Token: 0x0600026D RID: 621 RVA: 0x00016A9C File Offset: 0x00014C9C
        private static HardDiskInfo smethod_0(byte byte_0)
        {
            GetVersionOutParams getVersionOutParams = default(GetVersionOutParams);
            SendCmdInParams sendCmdInParams = default(SendCmdInParams);
            SendCmdOutParams sendCmdOutParams = default(SendCmdOutParams);
            uint num = 0U;
            IntPtr intPtr = AtapiDevicea.CreateFile("\\\\.\\Smartvsd", 0U, 0U, IntPtr.Zero, 1U, 0U, IntPtr.Zero);
            bool flag = intPtr == IntPtr.Zero;
            if (flag)
            {
                throw new Exception("Open   smartvsd.vxd   failed.");
            }
            bool flag2 = AtapiDevicea.DeviceIoControl(intPtr, 475264U, IntPtr.Zero, 0U, ref getVersionOutParams, (uint)Marshal.SizeOf(getVersionOutParams), ref num, IntPtr.Zero) == 0;
            if (flag2)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception("DeviceIoControl   failed:DFP_GET_VERSION");
            }
            bool flag3 = (getVersionOutParams.uint_0 & 1U) == 0U;
            if (flag3)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception("Error: IDE identify command not supported.");
            }
            sendCmdInParams.ideRegs_0.byte_5 = (((byte_0 & 1) == 0) ? (byte)160 : (byte)176);
            bool flag4 = ((ulong)getVersionOutParams.uint_0 & (ulong)((long)(16 >> (int)byte_0))) > 0UL;
            if (flag4)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception(string.Format("Drive   {0}   is   a   ATAPI   device,   we   don't   detect   it", (int)(byte_0 + 1)));
            }
            sendCmdInParams.ideRegs_0.byte_6 = 236;
            sendCmdInParams.byte_0 = byte_0;
            sendCmdInParams.ideRegs_0.byte_1 = 1;
            sendCmdInParams.ideRegs_0.byte_2 = 1;
            sendCmdInParams.uint_0 = 512U;
            bool flag5 = AtapiDevicea.DeviceIoControl(intPtr, 508040U, ref sendCmdInParams, (uint)Marshal.SizeOf(sendCmdInParams), ref sendCmdOutParams, (uint)Marshal.SizeOf(sendCmdOutParams), ref num, IntPtr.Zero) == 0;
            if (flag5)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception("DeviceIoControl   failed:   DFP_RECEIVE_DRIVE_DATA");
            }
            AtapiDevicea.CloseHandle(intPtr);
            return AtapiDevicea.smethod_2(sendCmdOutParams.idSector_0);
        }

        // Token: 0x0600026E RID: 622 RVA: 0x00016C60 File Offset: 0x00014E60
        private static HardDiskInfo smethod_1(byte byte_0)
        {
            GetVersionOutParams getVersionOutParams = default(GetVersionOutParams);
            SendCmdInParams sendCmdInParams = default(SendCmdInParams);
            SendCmdOutParams sendCmdOutParams = default(SendCmdOutParams);
            uint num = 0U;
            IntPtr intPtr = AtapiDevicea.CreateFile(string.Format("\\\\.\\PhysicalDrive{0}", byte_0), 3221225472U, 3U, IntPtr.Zero, 3U, 0U, IntPtr.Zero);
            bool flag = intPtr == IntPtr.Zero;
            if (flag)
            {
                throw new Exception("CreateFile   faild.");
            }
            bool flag2 = AtapiDevicea.DeviceIoControl(intPtr, 475264U, IntPtr.Zero, 0U, ref getVersionOutParams, (uint)Marshal.SizeOf(getVersionOutParams), ref num, IntPtr.Zero) == 0;
            if (flag2)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception(string.Format("Drive   {0}   may   not   exists.", (int)(byte_0 + 1)));
            }
            bool flag3 = (getVersionOutParams.uint_0 & 1U) == 0U;
            if (flag3)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception("Error:   IDE   identify   command   not   supported.");
            }
            // Chuyển đổi kiểu dữ liệu từ int sang byte một cách rõ ràng
            sendCmdInParams.ideRegs_0.byte_5 = (byte)(((byte_0 & 1) == 0) ? 160 : 176);
            bool flag4 = ((ulong)getVersionOutParams.uint_0 & (ulong)((long)(16 >> (int)byte_0))) > 0UL;
            if (flag4)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception(string.Format("Drive   {0}   is   a   ATAPI   device,   we   don't   detect   it.", (int)(byte_0 + 1)));
            }
            sendCmdInParams.ideRegs_0.byte_6 = 236;
            sendCmdInParams.byte_0 = byte_0;
            sendCmdInParams.ideRegs_0.byte_1 = 1;
            sendCmdInParams.ideRegs_0.byte_2 = 1;
            sendCmdInParams.uint_0 = 512U;
            bool flag5 = AtapiDevicea.DeviceIoControl(intPtr, 508040U, ref sendCmdInParams, (uint)Marshal.SizeOf(sendCmdInParams), ref sendCmdOutParams, (uint)Marshal.SizeOf(sendCmdOutParams), ref num, IntPtr.Zero) == 0;
            if (flag5)
            {
                AtapiDevicea.CloseHandle(intPtr);
                throw new Exception("DeviceIoControl   failed:   DFP_RECEIVE_DRIVE_DATA");
            }
            AtapiDevicea.CloseHandle(intPtr);
            return AtapiDevicea.smethod_2(sendCmdOutParams.idSector_0);
        }

        // Token: 0x0600026F RID: 623 RVA: 0x00016E40 File Offset: 0x00015040
        private static HardDiskInfo smethod_2(IdSector idSector_0)
        {
            HardDiskInfo result = default(HardDiskInfo);
            AtapiDevicea.smethod_3(idSector_0.sModelNumber);
            result.ModuleNumber = Encoding.ASCII.GetString(idSector_0.sModelNumber).Trim();
            AtapiDevicea.smethod_3(idSector_0.sFirmwareRev);
            result.Firmware = Encoding.ASCII.GetString(idSector_0.sFirmwareRev).Trim();
            AtapiDevicea.smethod_3(idSector_0.sSerialNumber);
            result.SerialNumber = Encoding.ASCII.GetString(idSector_0.sSerialNumber).Trim();
            result.Capacity = idSector_0.uint_1 / 2U / 1024U;
            return result;
        }

        // Token: 0x06000270 RID: 624 RVA: 0x00016EE8 File Offset: 0x000150E8
        private static void smethod_3(byte[] byte_0)
        {
            for (int i = 0; i < byte_0.Length; i += 2)
            {
                byte b = byte_0[i];
                byte_0[i] = byte_0[i + 1];
                byte_0[i + 1] = b;
            }
        }

        // Token: 0x06000271 RID: 625 RVA: 0x00016F1C File Offset: 0x0001511C
        public static string getHad()
        {
            string result;
            try
            {
                result = AtapiDevicea.GetHddInfo(0).SerialNumber;
            }
            catch (Exception)
            {
                result = "0";
            }
            return result;
        }

        // Token: 0x040000FE RID: 254
        private const uint DFP_GET_VERSION = 475264U;

        // Token: 0x040000FF RID: 255
        private const uint DFP_SEND_DRIVE_COMMAND = 508036U;

        // Token: 0x04000100 RID: 256
        private const uint DFP_RECEIVE_DRIVE_DATA = 508040U;

        // Token: 0x04000101 RID: 257
        private const uint GENERIC_READ = 2147483648U;

        // Token: 0x04000102 RID: 258
        private const uint GENERIC_WRITE = 1073741824U;

        // Token: 0x04000103 RID: 259
        private const uint FILE_SHARE_READ = 1U;

        // Token: 0x04000104 RID: 260
        private const uint FILE_SHARE_WRITE = 2U;

        // Token: 0x04000105 RID: 261
        private const uint CREATE_NEW = 1U;

        // Token: 0x04000106 RID: 262
        private const uint OPEN_EXISTING = 3U;
    }
}
