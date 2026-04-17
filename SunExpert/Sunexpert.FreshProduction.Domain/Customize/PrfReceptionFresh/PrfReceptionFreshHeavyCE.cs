using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshHeavyCE
    {
        public int WpbID { get; set; }
        public int RptNumberPalletsem { get; set; }
        public int RptWeek { get; set; }
        public DateTime RptDate { get; set; }
        public string RptNumberHarvestGuide { get; set; }
        public string PrdCardName { get; set; }
        public string FltName { get; set; }
        public string TypeCropName { get; set; }
        public string VrtName { get; set; }
        public decimal WpbWeightJaba { get; set; }
        public int WpbJabasQuantity { get; set; }
        public decimal WpbDestareJaba { get; set; }
        public decimal WpbWeightGross { get; set; }
        public decimal WpbWeightAverageJaba { get; set; }
        public decimal WpbWeightNet { get; set; }

        public decimal Promedio_Jaba { get; set; }


    }
}
