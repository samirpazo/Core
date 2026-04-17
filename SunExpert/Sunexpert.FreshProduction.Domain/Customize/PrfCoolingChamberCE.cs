using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCoolingChamberCE
    {

        public int ChaID { get; set; }
        public string PltCorrelative { get; set; }
        public int? CocID { get; set; }
        public int? PltID { get; set; }
        public byte? TypeBalance { get; set; }
        public int? OrdID { get; set; }
        public string CodTempPulpe { get; set; }
        public string CodHour { get; set; }
        public decimal? CocGrossWeight { get; set; }
        public byte? CocStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }


        //Nuevos campos Carlos
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string VarietyName { get; set; }
        public string PresentationName { get; set; }
        public string TypeCaliberName { get; set; }
        public string CardName { get; set; }
        public string TimeInside { get; set; }
        //end

        //Nuevos Campos LAncajima
        public DateTime? CocDateBegin { get; set; }

        public int? ChcID { get; set; }
        public int? ChrID { get; set; }
        public int? ChpID { get; set; }
        public byte? ChpPosition { get; set; }
        public string ChcDescription { get; set; }
        public string ChrDescription { get; set; }
        public string ChaDescription { get; set; }
        public byte? TypeDestinyValue { get; set; }
        public string TypeDestinyPacking { get; set; }
        public int? PppPrePackingNumber { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public decimal? PltWeightBoxe { get; set; }
        public decimal? PltWeightStandar { get; set; }
        public decimal? CoeTempEnvir01 { get; set; }

    }
}
