using System;

namespace SunExpert.FrozenProduction.Domain.Filter
{
    public class FrzLotProductionSelectionPalletSendFilter
    {
        public byte? StatusMaduration { get; set; }
        public byte? TypeSelectionFrozen { get; set; }
        public DateTime cDateInitial { get; set; }
        public DateTime cDateFin { get; set; }
        public string LlpIDs { get; set; }
        public string Search { get; set; }
        public byte? TypeCultive { get; set; }
    }
}
