using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Principal;

namespace SunExpert.Management.Domain.Entity
{
    public class MngBusRouteStop
    {
        public int BrsID { get; set; }
        public int RotID { get; set; }
        public int StpID { get; set; }
        public int BrsStopOrder { get; set; }
        public TimeSpan? BrsEstimatedTime { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }

    }
}
