using System;

namespace SunExpert.Management.Domain
{
    public partial class MngInstructionAttendance
    {
        public int IasID { get; set; }
        public int InsID { get; set; }
        public int? IinID { get; set; }
        public int NtpID { get; set; }
        public int? WkrID { get; set; }
        public int? CtrID { get; set; }
        public int? JrpID { get; set; }
        public byte? IasScore { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? IasDate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte SecStatus { get; set; }
        //public virtual GenJuridicPerson GenJuridicPerson { get; set; }
        public virtual MngInstruction MngInstruction { get; set; }
        public int AreID { get; set; }
        public byte? TypeWorker { get; set; }
        public string NtpFullName { get; set; }
        public string IasDocumentNumber { get; set; }


    }
}
