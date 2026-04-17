using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnRemoteWork
    {
        public int RtwID { get; set; }
        public int WkrID { get; set; }
        public int? NtpID { get; set; }
        public int? AreID { get; set; }
        public DateTime RtwDate { get; set; }
        public string RtwHourBegin { get; set; }
        public string RtwHourEnd { get; set; }
        public string RtwDescription { get; set; }
        public byte? RtwValidation { get; set; }
        public byte? RtwApproved { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
