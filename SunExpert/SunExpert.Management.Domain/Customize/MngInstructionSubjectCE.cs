namespace SunExpert.Management.Domain
{
    public partial class MngInstructionSubjectCE
    {
        public int IsbID { get; set; }
        public string IsbSubject { get; set; }
        public string IsbDescription { get; set; }
        public int? IsbDuration { get; set; }
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public byte? TypeInstruction { get; set; }
        public string TypeInstructionText { get; set; }
        public byte? SecStatus { get; set; }

    }
}
