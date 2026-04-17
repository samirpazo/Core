using System;
using static System.Net.WebRequestMethods;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnScheduleWorkerCE
    {
        public int SdwID { get; set;  }
        public int SdsID { get; set; }
        public int WkrID { get; set; }
        public DateTime SdwDateIni { get; set; }
        public DateTime? SdwDateEnd { get; set; }
        public byte? SdwUndefined { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }

        public string SdsTypeScheduleName { get; set; }
        public string SdsName { get; set; }
        public string WkrName { get; set; }
        public byte? TypeTurno { get; set; }
    }
}
