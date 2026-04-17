using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotProdSelectionFilter
    {
        public byte ViewTotal { get; set; }
        public DateTime? cDateInitialCal { get; set; }
        public DateTime? cDateFinCal { get; set; }
        //public DateTime? cDateInitialPack { get; set; }
        //public DateTime? cDateFinPack { get; set; }
        public int? RcfID { get; set; }

        public int? TrnIDCal { get; set; }
        //public int? TrnIDPack { get; set; }




        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public byte filterAll { get; set; }
        public byte filterClose { get; set; }
        public int PrfID { get; set; }

    }
}
