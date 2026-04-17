using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotDiscartBrixDetail
    {

        public int LbdID { get; set; }
        public int LdbID { get; set; }
        public byte TypeCaliber { get; set; }
        public decimal LbdBrixValue { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual PrfLotDiscartBrix PrfLotDiscartBrix { get; set; }

    }
}
