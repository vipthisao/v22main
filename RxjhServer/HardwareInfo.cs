using System;
using System.Management;

namespace RxjhServer
{
	// Token: 0x0200006A RID: 106
	internal class HardwareInfo
	{
		// Token: 0x0600062B RID: 1579 RVA: 0x0004A09C File Offset: 0x0004829C
		public static string GetProcessorId()
		{
			ManagementClass managementClass = new ManagementClass("win32_processor");
			ManagementObjectCollection instances = managementClass.GetInstances();
			string text = string.Empty;
			using (ManagementObjectCollection.ManagementObjectEnumerator enumerator = instances.GetEnumerator())
			{
				bool flag = enumerator.MoveNext();
				if (flag)
				{
					ManagementObject managementObject = (ManagementObject)enumerator.Current;
					text = managementObject.Properties["processorID"].Value.ToString();
				}
			}
			return text;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0004A128 File Offset: 0x00048328
		public static string GetHDDSerialNo()
		{
			ManagementClass managementClass = new ManagementClass("Win32_LogicalDisk");
			ManagementObjectCollection instances = managementClass.GetInstances();
			string text = "";
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				text += Convert.ToString(managementObject["VolumeSerialNumber"]);
			}
			return text;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0004A1B0 File Offset: 0x000483B0
		public static string GetMACAddress()
		{
			ManagementClass managementClass = new ManagementClass("Win32_NetworkAdapterConfiguration");
			ManagementObjectCollection instances = managementClass.GetInstances();
			string text = string.Empty;
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				bool flag = text == string.Empty;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = (bool)managementObject["IPEnabled"];
					bool flag4 = flag3;
					if (flag4)
					{
						text = managementObject["MacAddress"].ToString();
					}
				}
				managementObject.Dispose();
			}
			text = text.Replace(":", "");
			return text;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0004A280 File Offset: 0x00048480
		public static string GetBoardMaker()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("Manufacturer").ToString();
				}
				catch
				{
				}
			}
			return "Board Maker: Unknown";
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0004A314 File Offset: 0x00048514
		public static string GetBoardProductId()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("Product").ToString();
				}
				catch
				{
				}
			}
			return "Product: Unknown";
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0004A3A8 File Offset: 0x000485A8
		public static string GetCdRomDrive()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_CDROMDrive");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("Drive").ToString();
				}
				catch
				{
				}
			}
			return "CD ROM Drive Letter: Unknown";
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0004A43C File Offset: 0x0004863C
		public static string GetBIOSmaker()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("Manufacturer").ToString();
				}
				catch
				{
				}
			}
			return "BIOS Maker: Unknown";
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0004A4D0 File Offset: 0x000486D0
		public static string GetBIOSserNo()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("SerialNumber").ToString();
				}
				catch
				{
				}
			}
			return "BIOS Serial Number: Unknown";
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0004A564 File Offset: 0x00048764
		public static string GetBIOScaption()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("Caption").ToString();
				}
				catch
				{
				}
			}
			return "BIOS Caption: Unknown";
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0004A5F8 File Offset: 0x000487F8
		public static string GetAccountName()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_UserAccount");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("Name").ToString();
				}
				catch
				{
				}
			}
			return "User Account Name: Unknown";
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0004A68C File Offset: 0x0004888C
		public static string GetPhysicalMemory()
		{
			ManagementScope managementScope = new ManagementScope();
			ObjectQuery objectQuery = new ObjectQuery("SELECT Capacity FROM Win32_PhysicalMemory");
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, objectQuery);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			long num = 0L;
			foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				long num2 = Convert.ToInt64(managementObject["Capacity"]);
				num += num2;
			}
			num = num / 1024L / 1024L;
			return num.ToString() + "MB";
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0004A748 File Offset: 0x00048948
		public static string GetNoRamSlots()
		{
			int num = 0;
			ManagementScope managementScope = new ManagementScope();
			ObjectQuery objectQuery = new ObjectQuery("SELECT MemoryDevices FROM Win32_PhysicalMemoryArray");
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, objectQuery);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				num = Convert.ToInt32(managementObject["MemoryDevices"]);
			}
			return num.ToString();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0004A7E0 File Offset: 0x000489E0
		public static string GetCPUManufacturer()
		{
			string text = string.Empty;
			ManagementClass managementClass = new ManagementClass("Win32_Processor");
			ManagementObjectCollection instances = managementClass.GetInstances();
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				bool flag = text == string.Empty;
				bool flag2 = flag;
				if (flag2)
				{
					text = managementObject.Properties["Manufacturer"].Value.ToString();
				}
			}
			return text;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0004A884 File Offset: 0x00048A84
		public static int GetCPUCurrentClockSpeed()
		{
			int num = 0;
			ManagementClass managementClass = new ManagementClass("Win32_Processor");
			ManagementObjectCollection instances = managementClass.GetInstances();
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				bool flag = num == 0;
				bool flag2 = flag;
				if (flag2)
				{
					num = Convert.ToInt32(managementObject.Properties["CurrentClockSpeed"].Value.ToString());
				}
			}
			return num;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0004A920 File Offset: 0x00048B20
		public static string GetDefaultIPGateway()
		{
			ManagementClass managementClass = new ManagementClass("Win32_NetworkAdapterConfiguration");
			ManagementObjectCollection instances = managementClass.GetInstances();
			string text = string.Empty;
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				bool flag = text == string.Empty;
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = (bool)managementObject["IPEnabled"];
					bool flag4 = flag3;
					if (flag4)
					{
						text = managementObject["DefaultIPGateway"].ToString();
					}
				}
				managementObject.Dispose();
			}
			text = text.Replace(":", "");
			return text;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0004A9F0 File Offset: 0x00048BF0
		public static double? GetCpuSpeedInGHz()
		{
			double? num = null;
			using (ManagementClass managementClass = new ManagementClass("Win32_Processor"))
			{
				using (ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementClass.GetInstances().GetEnumerator())
				{
					bool flag = enumerator.MoveNext();
					if (flag)
					{
						ManagementObject managementObject = (ManagementObject)enumerator.Current;
						num = new double?(0.001 * (uint)managementObject.Properties["CurrentClockSpeed"].Value);
					}
				}
			}
			return num;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0004AAA4 File Offset: 0x00048CA4
		public static string GetCurrentLanguage()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return managementObject.GetPropertyValue("CurrentLanguage").ToString();
				}
				catch
				{
				}
			}
			return "BIOS Maker: Unknown";
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0004AB38 File Offset: 0x00048D38
		public static string GetOSInformation()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
			foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				try
				{
					return string.Concat(new string[]
					{
						((string)managementObject["Caption"]).Trim(),
						", ",
						(string)managementObject["Version"],
						", ",
						(string)managementObject["OSArchitecture"]
					});
				}
				catch
				{
				}
			}
			return "BIOS Maker: Unknown";
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0004AC10 File Offset: 0x00048E10
		public static string GetProcessorInformation()
		{
			ManagementClass managementClass = new ManagementClass("win32_processor");
			ManagementObjectCollection instances = managementClass.GetInstances();
			string text = string.Empty;
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				string text2 = (string)managementObject["Name"];
				text2 = text2.Replace("(TM)", "™").Replace("(tm)", "™").Replace("(R)", "®")
					.Replace("(r)", "®")
					.Replace("(C)", "©")
					.Replace("(c)", "©")
					.Replace("    ", " ")
					.Replace("  ", " ");
				text = string.Concat(new string[]
				{
					text2,
					", ",
					(string)managementObject["Caption"],
					", ",
					(string)managementObject["SocketDesignation"]
				});
			}
			return text;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0004AD60 File Offset: 0x00048F60
		public static string GetComputerName()
		{
			ManagementClass managementClass = new ManagementClass("Win32_ComputerSystem");
			ManagementObjectCollection instances = managementClass.GetInstances();
			string text = string.Empty;
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				text = (string)managementObject["Name"];
			}
			return text;
		}
	}
}
