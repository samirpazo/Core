using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfSupplying
    {
        public int SppID { get; set; }
        public int LlpID { get; set; }
        public int SppQuantityJaba { get; set; }
        public byte SecStatus { get; set; }
        public byte TypeDestiny { get; set; }
        public byte SppState { get; set; } // campo referencial 
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual List<PrfSupplyingDetail> DataSupplyingDetail { get; set; }
    }
}
