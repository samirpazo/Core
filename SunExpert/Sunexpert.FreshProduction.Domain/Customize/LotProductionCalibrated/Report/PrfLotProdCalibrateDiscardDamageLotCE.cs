using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibrateDiscardDamageLotCE
    {
        public string WeekNumber { get; set; }
        public DateTime? RcfDateReception { get; set; }
        public int? RcfID { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public decimal? WbbWeightAverage { get; set; }
        public decimal? WbbNetWeight { get; set; }
        public decimal? LdhDiscartTotal { get; set; }
        public decimal? LdhDiscartTotalPerce { get; set; }
        public decimal? LdhWeightExportable { get; set; }
        public decimal? LdhMatureDiscart { get; set; }
        public decimal? LdhCaliber06 { get; set; }
        public decimal? LdhCaliber14 { get; set; }
        public decimal? LdhOverweight { get; set; }
        public decimal? LdhCaliber16 { get; set; }
        public decimal? LdhColor { get; set; }
        public decimal? LdhDamage { get; set; }
        public int? LdhQuantityShows { get; set; }
        //public int LddValue { get; set; }
        //public string DamageDescription { get; set; }
        //public decimal PersentForDamage { get; set; }

        //campos del pivot 
        public int? UÑAS { get; set; }
        public int? LATEX { get; set; }
        public int? GOLPE { get; set; }
        public int? LASTIMADO { get; set; }
        public int? COSTRAS { get; set; }
        public int? LENTICELAS { get; set; }
        public int? DEFORME { get; set; }
        public int? POROS { get; set; }
        public int? PUD_PEPA { get; set; }
        public int? MADUROS { get; set; }
        public int? PUNTOS_NEGROS { get; set; }
        public int? SIN_PEDUNCULO { get; set; }
        public int? OIDIUM { get; set; }
        public int? QUEREZA { get; set; }
        public int? TRIPS { get; set; }
        public int? MINADOR { get; set; }
        public int? INSOLACIÓN { get; set; }
        public int? MANCHAS { get; set; }
        public int? RAYADO { get; set; }
        public string VrtCropName { get; set; }
    }
}
