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
            return wmi.GetWmiValue("Win43_OperatingSystem", "Manufacturer");
        }
    }
}
