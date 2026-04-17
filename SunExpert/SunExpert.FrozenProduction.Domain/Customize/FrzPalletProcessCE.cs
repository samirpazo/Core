using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPalletProcessCE
    {
        public int PprID { get; set; }
        public int? LlpID { get; set; }
        public string CustomerID { get; set; }
        public decimal? PprWeightGross { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public byte? TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public int? PprQuantityJaba { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public int? FtsID { get; set; }
        public byte? PprInProcess { get; set; }
        public byte? PprOrigin { get; set; }
        public int? PprOriginID { get; set; }

        public decimal? PprWeightJaba { get; set; }
        public decimal? PprWeightNet { get; set; }
        public byte? TypeProcess { get; set; }
        public string TypeProcessName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public string CustomerName { get; set; }

        public int? SplID { get; set; }

        // nuevos campos de consulta
        public int? NumberPalletTicket { get; set; }
        public string NumberYuliano { get; set; }
        public int? QuantityJaba { get; set; }
        public string TypeFruitName { get; set; }
        public string TypeMaturationName { get; set; }
        public string Ph { get; set; }
        public string LMF { get; set; }
        public string TypeClienteName { get; set; }
        public string Presentation { get; set; }
        public string TypeProccesNameS { get; set; }
        public string TypeTurnName { get; set; }
        //public string TypeAverageFirmness { get; set; }
        public decimal? TypeAverageFirmness { get; set; }
        public decimal? WeightWashed { get; set; }
        //public string WeightWashed { get; set; }
        public decimal? WeightProccess { get; set; }
        public decimal? BrixAverage { get; set; }
        //public string BrixAverage { get; set; }
        public string TypeColorName { get; set; }

        //public TimeSpan PprHour { get; set; }
        public DateTime? PprHour { get; set; }

        public DateTime? StartDate { get; set; }

        public decimal? WeightMerma { get; set; }
        public string PprHourString { get; set; }
        public int TypeTurn { get; set; }
        public int IdPresentation { get; set; }
        public DateTime? FfsDateSampling { get; set; }
        // fin de nuevos campos
        // public DateTime? DateSampling { get; set; } 

        //public virtual List<FrzPalletProcessDetailQR> FrzPalletProcessDetailQRs { get; set; }
    }
}
