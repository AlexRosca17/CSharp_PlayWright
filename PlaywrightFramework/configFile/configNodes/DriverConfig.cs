using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightFramework.configFile.configNodes
{
    public class DriverConfig
    {
        public string Url { get; set; }
        public string Gpu { get; set; }
        public string Infobars { get; set; }
        public string Headless { get; set; }
        public string Resolution { get; set; }
        public string Sandbox { get; set; }
        public string LocalBrowser { get; set; }
        public string DockerURL { get; set; }
        public string Extensions { get; set; }
    }
}
