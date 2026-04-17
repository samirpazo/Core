using System;

namespace SunExpert.FrozenProduction.Domain.Filter
{
    public class FrzMaturationTunnelPalletFilter
    {
        public int FtmID { get; set; }
        public byte TypeMaturation { get; set; }
        //public DateTime cDateInitial { get; set; }
        //public DateTime cDateFin { get; set; }
        public byte MtpStatus { get; set; }

        public byte ViewTotal { get; set; }
        public DateTime? cDateInitialCal { get; set; }
        public DateTime? cDateFinCal { get; set; }

        public int LlpID { get; set; }
        public int? RcfID { get; set; }
        public int? TrnIDCal { get; set; }

        public int? LlpCorrelative { get; set; }
        public int? TypeFrozenCategory { get; set; }
        public int? TypeSelectionFrozen { get; set; }

        public int? TypeCrop { get; set; }
        public int? TypeCultive { get; set; }

        public int? VrtID { get; set; }
        public int? CustomerGroup { get; set; }
    }
}
