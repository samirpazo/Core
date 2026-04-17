using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPalletProcess
    {
        public int PprID { get; set; }
        public int LlpID { get; set; }
        public string CustomerID { get; set; }
        public decimal PprWeightGross { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public byte TypeSelectionFrozen { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public int PprQuantityJaba { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public int FtsID { get; set; }
        public byte PprInProcess { get; set; }
        public byte PprOrigin { get; set; }
        public int PprOriginID { get; set; }

        public decimal PprWeightJaba { get; set; }
        public decimal PprWeightNet { get; set; }
        public byte TypeProcess { get; set; }
        public int SplID { get; set; }

        public byte TypePallet { get; set; }

        public byte TypeTurn { get; set; }

        public int? CumId { get; set; }

        //public TimeSpan? PprHour { get; set; }
        public DateTime? PprHour { get; set; }
        //public DateTime? StartDate { get; set; }
        public byte IdPresentation { get; set; }
        public DateTime? FfsDateSampling { get; set; }
    }
}
