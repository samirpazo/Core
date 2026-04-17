using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnAttendanceRemoteCE
    {
        public int TdrID { get; set; }
        public int RtwID { get; set; }
        public int? MrkID { get; set; }
        public string TdrTypeAttendance { get; set; }
        public string TdrTypeAttendanceName { get; set; }
        public byte? TdrTypeMarking { get; set; }
        public DateTime? TdrDateMarking { get; set; }
        public int WkrID { get; set; }
        public int NtpID { get; set; }
        public string TdrObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
    }
}
