
using System;

namespace SunExpert.General.Domain
{
    public class GenNaturalPersonDriverCE
    {

        public int NpdID { get; set; }
        public int NtpID { get; set; }
        public string NpdDocumentNumber { get; set; }
        public DateTime? NpdDocumentInit { get; set; }
        public DateTime? NpdDocumentEnd { get; set; }
        public byte TypeDocumentCategory { get; set; }
        public string TypeDocumentCategoryText { get; set; }
        public byte SecStatus { get; set; }


    }
}
