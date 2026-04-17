using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfBrix
    {
        public int BrxID { get; set; }
        public int? RcfID { get; set; }
        public decimal? BrxBrixMin { get; set; }
        public int NtpIDForeman { get; set; }
        public decimal? BrxBrixMax { get; set; }
        public byte? UnitMeasurement { get; set; }
        public int BrxNumberJabas { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public byte BrxVb { get; set; }

        public virtual List<PrfBrixDetail> DataBrixDetail { get; set; }
        public virtual List<PrfBrixColorDetail> DataBrixColorDetail { get; set; }
    }
}
