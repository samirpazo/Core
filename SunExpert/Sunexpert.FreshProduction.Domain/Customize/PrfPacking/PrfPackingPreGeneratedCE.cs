using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingPreGeneratedCE
    {
        public int PppID { get; set; }
        //public int? PckID { get; set; }


        public DateTime? PltDate { get; set; }
        public int? PltWeek { get; set; }
        public int? OrdID { get; set; }
        public int? OrdIDPallet { get; set; }

        public string TypeTurnName { get; set; }
        public string TypeCropName { get; set; }
        public int? PltID { get; set; }
        public string VrtName { get; set; }
        public string TypeCaliberName { get; set; }
        public string PltFruitxBoxe { get; set; }
        public string RcfID { get; set; }
        public string RcfCode { get; set; }
        public string ItemName { get; set; }
        public string ZonName { get; set; }
        public string CardName { get; set; }
        public decimal? PltWeightBoxe { get; set; }
        public string PltMesh { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }


        public int? PppPositionNumber { get; set; }
        public string TypeDestinyPacking { get; set; }
        public string PltIDName { get; set; }
        public string UwoCustomerID { get; set; }
        public int? PppNumberShipment { get; set; }
        public string TypeZonLocationName { get; set; }
        public string TypeCultiveName { get; set; }

        public DateTime? PrintDate { get; set; }
        //public string RcfIDName { get; set; }

        //samir net
        public decimal? PltWeightNet { get; set; }
        public decimal? WeightNet { get; set; }
        public int? QuantityBoxes { get; set; }

        public string TypeQualityPalletName { get; set; }
        public string PlsNumberContainer { get; set; }
        public string TypePresentationPackingName { get; set; }
        public byte? TypePresentationPacking { get; set; }

        public int? PltCorrelative { get; set; }



        public string TnkDate { get; set; }
        public byte? IsAggrement { get; set; }
    }
}
