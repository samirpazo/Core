using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzReportKardexMadurationCE
    {
        public int? NumPallet { get; set; }
        public int? NumLote { get; set; }
        public int? JAB { get; set; }
        public string SIZE { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public decimal? WashedWeight { get; set; }

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
    }
}
