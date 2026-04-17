using System;

namespace SunExpert.FrozenProduction.Domain.Filter
{
    public class FrzLotProductionSelectionPalletSend_SFilter
    {
        public int PrsID { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }

        public int? xList { get; set; }
        public int? RcfID { get; set; }
        public string PrfYuliano { get; set; }
        public byte? TypeCultive { get; set; }


    }
}
