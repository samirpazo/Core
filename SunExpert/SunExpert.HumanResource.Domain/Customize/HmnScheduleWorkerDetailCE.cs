using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnScheduleWorkerDetailCE
    {
        public int SwdID { get; set; }
        public int SdsID { get; set; }
        public int SdwID { get; set; }
        public byte SddType { get; set; }
        public byte SddDate { get; set; }
        public int SddMin { get; set; }
        public string SddHourBegin { get; set; }
        public string SddHourEnd { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public string SddTypeName { get; set; }
        public string SddDateName { get; set; }
        public byte? TypeTurno { get; set; }

    }
}
