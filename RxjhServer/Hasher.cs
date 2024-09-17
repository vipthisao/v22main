using System;
using System.Diagnostics;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	// Token: 0x0200006B RID: 107
	public class Hasher
	{
		// Token: 0x06000640 RID: 1600
		[DllImport("kernel32")]
		public static extern void GetSystemInfo(ref Hasher.CPU_INFO cpu_INFO_0);

		// Token: 0x06000641 RID: 1601 RVA: 0x0004ADE4 File Offset: 0x00048FE4
		public static string GetCpuID()
		{
			string text2;
			try
			{
				ManagementObjectCollection instances = new ManagementClass("Win32_Processor").GetInstances();
				string text = null;
				using (ManagementObjectCollection.ManagementObjectEnumerator enumerator = instances.GetEnumerator())
				{
					bool flag = enumerator.MoveNext();
					if (flag)
					{
						text = ((ManagementObject)enumerator.Current).Properties["ProcessorId"].Value.ToString();
					}
				}
				text2 = text;
			}
			catch (Exception ex)
			{
				text2 = "CpUIDerror" + ex.Message;
			}
			return text2;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0004AE90 File Offset: 0x00049090
		public static string GetIP()
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			for (int i = 0; i < addressList.Length; i++)
			{
				bool flag = addressList[i].AddressFamily == AddressFamily.InterNetwork;
				if (flag)
				{
					return addressList[i].ToString();
				}
			}
			return addressList[0].ToString();
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0004AEEC File Offset: 0x000490EC
		public static string GetMac()
		{
			string text = string.Empty;
			string text2;
			try
			{
				foreach (ManagementBaseObject managementBaseObject in new ManagementClass("Win32_NetworkAdapterConfiguration").GetInstances())
				{
					ManagementObject managementObject = (ManagementObject)managementBaseObject;
					bool flag = managementObject["IPEnabled"].ToString() == "True";
					if (flag)
					{
						text = managementObject["MacAddress"].ToString();
					}
				}
				text2 = text;
			}
			catch
			{
				text2 = string.Empty;
			}
			return text2;
		}

		// Token: 0x06000644 RID: 1604
		[DllImport("kernel32.dll")]
		private static extern int GetVolumeInformation(string string_0, string string_1, int int_0, ref int int_1, int int_2, int int_3, string string_2, int int_4);

		// Token: 0x06000645 RID: 1605 RVA: 0x0004AFA8 File Offset: 0x000491A8
		public static string GetDriveID(string string_0)
		{
			string text;
			try
			{
				text = AtapiDevicea.getHad();
			}
			catch (Exception)
			{
				text = "0";
			}
			return text;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0004AFE0 File Offset: 0x000491E0
		public static string cmd(string string_0)
		{
			string text = string.Empty;
			string text2;
			try
			{
				Process process = new Process();
				process.StartInfo.FileName = "cmd.exe";
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardInput = true;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.Start();
				process.StandardInput.WriteLine(string_0);
				process.StandardInput.WriteLine("exit");
				text = process.StandardOutput.ReadToEnd();
				process.Close();
				text2 = text;
			}
			catch (Exception ex)
			{
				text2 = "执行DOS命令错误" + ex.Message.ToString();
			}
			return text2;
		}

		// Token: 0x0200006C RID: 108
		public struct CPU_INFO
		{
			// Token: 0x04000470 RID: 1136
			public uint dwOemId;

			// Token: 0x04000471 RID: 1137
			public uint dwPageSize;

			// Token: 0x04000472 RID: 1138
			public uint lpMinimumApplicationAddress;

			// Token: 0x04000473 RID: 1139
			public uint lpMaximumApplicationAddress;

			// Token: 0x04000474 RID: 1140
			public uint dwActiveProcessorMask;

			// Token: 0x04000475 RID: 1141
			public uint dwNumberOfProcessors;

			// Token: 0x04000476 RID: 1142
			public uint dwProcessorType;

			// Token: 0x04000477 RID: 1143
			public uint dwAllocationGranularity;

			// Token: 0x04000478 RID: 1144
			public uint dwProcessorLevel;

			// Token: 0x04000479 RID: 1145
			public uint dwProcessorRevision;
		}
	}
}
