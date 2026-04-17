using System;
using System.Collections.Generic;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Domain
{
    public class SecApplicationValidateVersionCheckCE
    {
        public string MinimumVersion { get; set; }
        public string LatestVersion { get; set; }
        public string UpdateUrl { get; set; }
        public string UpdateTitle { get; set; }
        public string UpdateMessage { get; set; }
    }
}
