using System;

namespace SunExpert.Management.Domain
{
    public partial class MngInstructionAttendanceCE
    {
        public int IasID { get; set; }
        public int InsID { get; set; }
        public int? IinID { get; set; }
        public int NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string IasDocumentNumber { get; set; }
        public string PstName { get; set; }
        public string NtpFullName { get; set; }
        public int? WkrID { get; set; }
        public int? CtrID { get; set; }
        public int? JrpID { get; set; }
        public int? IasScore { get; set; }
        public string AreAbbreviation { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public DateTime? IasDate { get; set; }
        public DateTime? SecCreate { get; set; }
        public byte SecStatus { get; set; }
        public int AreID { get; set; }
        public byte? TypeWorker { get; set; }
        public string TypeWorkerName { get; set; }
    }
}
