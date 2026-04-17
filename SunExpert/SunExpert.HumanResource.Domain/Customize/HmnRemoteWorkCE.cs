using System;
using static System.Net.WebRequestMethods;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnRemoteWorkCE
    {
        public int? RtwID { get; set; }
        public int? WkrID { get; set; }
        public int? NtpID { get; set; }
        public int? AreID { get; set; }
        public DateTime RtwDate { get; set; }
        public string RtwHourBegin { get; set; }
        public string RtwHourEnd { get; set; }
        public string RtwDescription { get; set; }
        public byte? RtwValidation { get; set; }
        public byte? RtwApproved { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string AreName { get; set; }
        public string NtpFullName { get; set; }
        public DateTime? CurrentDate { get; set; }
        public string AttendanceState { get; set; }
        public int? HasCompletedAttendance { get; set; }
        public DateTime? TdrDateMarking { get; set; }
        public DateTime? TdrDateBegin { get; set; }
        public DateTime? TdrDateEnd { get; set; }
        public int? BelongsTo { get; set; }
        public int? AttendanceCount { get; set; }
        public int? UsrID { get; set; }
        public string Search { get; set; }
        public int? Cantidad { get; set; }
    }
}
