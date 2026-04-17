using System;

namespace SunExpert.Sale.Domain.Entity
{
    public class SleSaleProgramDetail
    {
        public int SpdID { get; set; }
        public int SpgID { get; set; }
        public byte TypeCaliber { get; set; }
        public decimal SpdAmount { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual SleSaleProgram SleSaleProgram { get; set; }
    }
}
