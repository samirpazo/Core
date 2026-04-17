using System;

namespace SunExpert.General.Domain
{
    public class GenPersonVisit
    {
        public int PrvID { get; set; }
        public string PrvDocumentNumber { get; set; }
        public byte TypeCompany { get; set; }
        public int NtpID { get; set; }
        public DateTime PrvDateVisit { get; set; }
        public byte? SecStatus { get; set; }

        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public int NtpIDEn { get; set; }
        public string PrvDocumentNumberEn { get; set; }
        public string motivo { get; set; }
        public int AreID { get; set; }


    }
}
