using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfBrixDetailCE
    {
        public int BrdID { get; set; }
        public int BrxID { get; set; }
        public int? BxcID { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public decimal? BrdBrixValue { get; set; }
        public byte? BrdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        public decimal? BrxWeightBegin { get; set; }
        public decimal? BrxWeightEnd { get; set; }
        public decimal? BrxPercentage { get; set; }
    }
}
