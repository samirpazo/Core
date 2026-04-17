using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSelectionLotCE
    {
        public int? NumberLot { get; set; }
        public DateTime? LlpDate { get; set; }
        public byte? TypeReception { get; set; } //agregado
        public int PrdID { get; set; } //agregado--
        public string PrdDocumentNumber { get; set; } //agregado--
        public string PrdCardCode { get; set; } //agregado
        public string Serie { get; set; } //agregado--------------
        public string Number { get; set; } //agregado-------------
        public string NumberHarvestGuide { get; set; }
        public DateTime? RcfDateReception { get; set; }
        public int FagID { get; set; }//agregado--
        public string FagName { get; set; }
        public string FagLocation { get; set; }//agregado
        public string PrdCardName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public decimal? LlpWeight { get; set; }
        public decimal? RcfWeightGuide { get; set; }

        public DateTime? SecCreate { get; set; }

        public string IgvCheck { get; set; } //--------------------------
        public string WeightGuideCheck { get; set; } //--------------------------
        public decimal Decrease { get; set; } //-------------------
    }
}
