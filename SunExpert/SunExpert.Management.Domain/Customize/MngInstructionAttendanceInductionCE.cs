using System;

namespace SunExpert.Management.Domain
{
    public partial class MngInstructionAttendanceInductionCE
    {
        public int IasID { get; set; }
        public int InsID { get; set; }
        public int? IinID { get; set; }
        public int NtpID { get; set; }
        public string IasDocumentNumber { get; set; }
        public string PstName { get; set; }
        public string NtpFullName { get; set; }
        public int? WkrID { get; set; }
        public int? CtrID { get; set; }
        public string AreAbbreviation { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? InsDate { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public DateTime? IasDate { get; set; }
        public DateTime SecCreate { get; set; }
        public byte SecStatus { get; set; }
        public int AreID { get; set; }
        public byte? TypeWorker { get; set; }
        public string TypeWorkerName { get; set; }
        public string IsbSubject { get; set; }
        public string IsbDescription { get; set; }
        public string IinNamePerson { get; set; }
        public string IInicioTime { get; set; }
        public string IFinTime { get; set; }
    }
}
