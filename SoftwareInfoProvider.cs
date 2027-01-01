// References:
// Microsoft (2023) Win32_OperatingSystem class - Win32 apps, Microsoft Learn.
// Available at: https://learn.microsoft.com/eu-us/windows/win32/cimwin32prov/win32-operatingsystem

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scottish_Glen_Asset_Tracking
{
    internal class SoftwareInfoProvider
    {
        private readonly HardwareInfoProvider wmi = new HardwareInfoProvider();

        public string GetOSName()
        {
            return wmi.GetWmiValue("Win32_OperatingSystem", "Caption");
        }

        public string GetOSVersion()
        {
            return wmi.GetWmiValue("Win32_OperatingSystem", "Version");
        }

        public string GetOSManufacturer()
        {
            return wmi.GetWmiValue("Win32_OperatingSystem", "Manufacturer");
        }
    }
}
