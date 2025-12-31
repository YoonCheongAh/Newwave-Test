using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentREST
{
    public static class Constants
    {
        public static string LocalhostUrl = DeviceInfo.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost";
        public static string Scheme = "https";
        public static string Port = "7086";
        public static string RestUrl = $"{Scheme}://{LocalhostUrl}:{Port}/api/Students/{{0}}";
    }
}
