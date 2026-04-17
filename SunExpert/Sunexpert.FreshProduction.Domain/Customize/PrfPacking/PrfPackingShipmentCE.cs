using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingShipmentCE
    {
        public int PltID { get; set; }
        public string PltCorrelative { get; set; }
        public string UwoMaterialListID { get; set; }
        public int? OrdID { get; set; }
        public string FagName { get; set; }
        public string UwoCustomerName { get; set; }
        public string UwoCustomerID { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCropName { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public decimal? PltWeightNet { get; set; }
        public DateTime? PltDate { get; set; }

        public string TypeQualityPalletName { get; set; }

        public int? PppNumberShipment { get; set; }
        public int? PppID { get; set; }
        //public int? PlsID { get; set; }
        //public string PlsNumberContainer { get; set; }
        //public string PlsSealSunshine { get; set; }
        //public string PlsSealSenasa { get; set; }
        public byte? SecStatus { get; set; }
        //public int? UsrCreateID { get; set; }

        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCaliberName { get; set; }
        public string PldQuantityBoxeName { get; set; }
        public string TypeDestinyName { get; set; }
        public string Search { get; set; }        
        public byte? TypeDestiny { get; set; }
        public string ItemName { get; set; }
    }
}
