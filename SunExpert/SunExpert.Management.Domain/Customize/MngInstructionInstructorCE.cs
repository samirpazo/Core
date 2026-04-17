namespace SunExpert.Management.Domain
{
    public class MngInstructionInstructorCE
    {
        public int IinID { get; set; }
        public int InsID { get; set; }
        public int? NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
        public int? WkrID { get; set; }
        public int? CtrID { get; set; }
        public int? JrpID { get; set; }
        public string JrpName { get; set; }
        public int? IinDuration { get; set; }
        public int IsbID { get; set; }
        public string IsbSubject { get; set; }
        public byte TypeInstruction { get; set; }
        public string TypeInstructionText { get; set; }
        public int? AreID { get; set; }
        public string AreAbbreviation { get; set; }
        public byte SecStatus { get; set; }
        public int? IinDurationTime { get; set; }
        public string IinDocumentNumber { get; set; }
        public string IinNamePerson { get; set; }
        public string IInicioTime { get; set; }
        public string IFinTime { get; set; }
        public string IObservation { get; set; }
        public string NameCompanyCapacitor { get; set; }
        public string CvCompanyCapacitor { get; set; }
        public string InformeCompanyCapacitor { get; set; }
    }
}
