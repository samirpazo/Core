using System;

namespace SunExpert.Management.Domain
{
    public partial class MngInstructionInstructor
    {
        public int IinID { get; set; }
        public int InsID { get; set; }
        public int NtpID { get; set; }
        public int? WkrID { get; set; }
        public int? JrpID { get; set; }
        public int? IinDuration { get; set; }
        public int IsbID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? IinDurationTime { get; set; }
        public string IinDocumentNumber { get; set; }
        public string IinNamePerson { get; set; }
        public string IInicioTime { get; set; }
        public string IFinTime { get; set; }
        public string IObservation { get; set; }
        public string NameCompanyCapacitor { get; set; }
        public string CvCompanyCapacitor { get; set; }
        public string InformeCompanyCapacitor { get; set; }

        //public virtual GenJuridicPerson GenJuridicPerson { get; set; }
        public virtual MngInstruction MngInstruction { get; set; }
        public virtual MngInstructionSubject MngInstructionSubject { get; set; }
    }
}
