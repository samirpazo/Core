using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnAccessSchedulingCE
    {
        public int AcsID { get; set; }
        public int? NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime AcsDate { get; set; }
        public byte? TypeSchedule { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public string AcsFullName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public int? AreID { get; set; }
        public DateTime AcsBegin { get; set; }
        public DateTime AcsEnd { get; set; }
        public int? PstID { get; set; }
    }
}
