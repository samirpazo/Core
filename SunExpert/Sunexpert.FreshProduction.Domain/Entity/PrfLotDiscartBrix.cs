using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotDiscartBrix
    {

        public int LdbID { get; set; }
        public int RcfID { get; set; }
        public int LdbNumberJabas { get; set; }
        public decimal LdbWeight { get; set; }
        public decimal LdbBrixMin { get; set; }//ignore
        public decimal LdbBrixMax { get; set; }//ignore
        public decimal LdbColor { get; set; }
        public decimal LdbMatureDiscart { get; set; }
        public decimal LdbOverweight { get; set; }
        public byte TypeSamplingUnit { get; set; }
        public decimal LdbWeightLot { get; set; }
        public int LdbSampleQuantity { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }//ignore
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }//ignore

        public virtual List<PrfLotDiscartBrixDetail> PrfLotDiscartBrixDetails { get; set; }
        public virtual List<PrfLotDiscartBrixColor> PrfLotDiscartBrixColors { get; set; }

    }
}
