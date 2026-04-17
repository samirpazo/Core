using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPalletDispatchCE
    {
        public int? PalletGroupID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

        public int? CpdID { get; set; }
        public string CumNombre { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCultiveName { get; set; }
        public int? NumberBoxes { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public string DateIncome { get; set; }
        public string HourIncome { get; set; }
    }
}
