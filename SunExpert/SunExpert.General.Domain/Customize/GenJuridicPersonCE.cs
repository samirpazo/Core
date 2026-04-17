using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenJuridicPersonCE
    {
        public int JrpID { get; set; }
        public string JrpName { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPersonCE GenPerson { get; set; }
    }
}
