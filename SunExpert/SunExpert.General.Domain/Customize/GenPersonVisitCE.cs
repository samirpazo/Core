using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPersonVisitCE
    {
        public int PrvID { get; set; }
        public string PrvDocumentNumber { get; set; }
        public int NtpID { get; set; }
        public DateTime PrvDateVisit { get; set; }
        public byte TypeCompany { get; set; }
        public string TypeCompanyName { get; set; }
        public string NtpFullName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int NtpIDEn { get; set; }
        public string PrvDocumentNumberEn { get; set; }
        public string motivo { get; set; }
        public int AreID { get; set; }
        public string AreName { get; set; }
        public string EncargadoFullName { get; set; }
    }
}
