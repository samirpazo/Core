using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnVacationsFilter
    {
        public byte? isAdmin { get; set; }
        public int? PstID { get; set; }
        public byte? Flag { get; set; }
        public byte? VctStatusRRHH { get; set; }
        public int? NtpID { get; set; }
        public int? AreID { get; set; }
        public int? FormType { get; set; }
        public int? FormTypeAll { get; set; }
        public string UnProgrammed { get; set; }
        public DateTime? VctBeginDate { get; set; }
        public DateTime? VctEndDate { get; set; }

    }
}
