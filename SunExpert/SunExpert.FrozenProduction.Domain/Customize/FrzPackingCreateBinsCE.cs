using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingCreateBinsCE
    {
        public int? PcbID { get; set; }
        public int? PcbNumber { get; set; }
        public byte? PcbStatus { get; set; }
        public int? TrnID { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public int? FasID { get; set; }
        public int? PabID { get; set; }
        public string FpcDescription { get; set; }
        public string FasDescription { get; set; }
        public int? NumberBags { get; set; }
        public decimal? WeightAverageBags { get; set; }
        public decimal? WeightNetBags { get; set; }
        public string TypeCultiveName { get; set; }
        public string CumNombre { get; set; }
        public int? FasCarNumber { get; set; }
        public int? PwpID { get; set; }
    }
}
