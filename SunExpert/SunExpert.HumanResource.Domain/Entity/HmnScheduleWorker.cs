using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnScheduleWorker
    {
        public int SdwID { get; set;  }
        public int SdsID { get; set;  }
        public int WkrID { get; set; }
        public DateTime SdwDateIni { get; set; }
        public DateTime? SdwDateEnd { get; set; }
        public byte SdwUndefined { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte? TypeTurno { get; set; }
    }
}
