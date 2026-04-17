
using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPersonEmailCE
    {
        public int PemID { get; set; }
        public int PrsID { get; set; }
        public string PemEmail { get; set; }
        public byte? PemIsDefault { get; set; }
        public byte? TypeDomainEmail { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual GenPerson GenPerson { get; set; }
    }
}
