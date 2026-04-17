using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzExportPalletFilter
    {
        public byte ViewTotal { get; set; }
        public DateTime? cDateInitialCal { get; set; }
        public DateTime? cDateFinCal { get; set; }
        public int? RcfID { get; set; }
        public int? TrnIDCal { get; set; }

        public DateTime? cDateInitialPack { get; set; }
        public DateTime? cDateFinPack { get; set; }
        public int? TrnIDPack { get; set; }
    }
}
