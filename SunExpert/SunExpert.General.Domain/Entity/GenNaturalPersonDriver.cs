
using System;
namespace SunExpert.General.Domain
{
    public class GenNaturalPersonDriver
    {
        public int NpdID { get; set; }
        public int NtpID { get; set; }
        public string NpdDocumentNumber { get; set; }
        public DateTime? NpdDocumentInit { get; set; }
        public DateTime? NpdDocumentEnd { get; set; }
        public byte TypeDocumentCategory { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual GenNaturalPerson GenNaturalPerson { get; set; }

    }
}
