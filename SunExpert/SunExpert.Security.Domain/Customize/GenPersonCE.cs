namespace SunExpert.Security.Domain
{
    public class GenPersonCE
    {
        public int? PrsID { get; set; }
        public int? NtpID { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }
        public string NtpFullName { get; set; }
        public byte? TypePersonDocument { get; set; }
        public string TypePersonDocumentText { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte? TypeSurveillancePoint { get; set; }
        public CtrContractCE CtrContract { get; set; }
        public byte? TypeCard { get; set; }
        public byte? CrdVersion { get; set; }
    }
}
