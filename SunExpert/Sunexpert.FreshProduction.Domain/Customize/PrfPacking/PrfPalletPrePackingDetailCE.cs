using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPalletPrePackingDetailCE
    {
        public int PppID { get; set; }
        public int PckID { get; set; }
        public int? OrdID { get; set; }
        public string UwoCustomerID { get; set; }
        public string TypeDestinyPacking { get; set; }
        public int? PppNumberShipment { get; set; }
        public int? PltWeek { get; set; }
        public DateTime? PrintDate { get; set; }
        public DateTime? PltDate { get; set; }
        public string TypeTurnName { get; set; }
        public string TypeCropName { get; set; }
        public string PltIDName { get; set; }
        public int PltID { get; set; }
        public string VrtName { get; set; }
        public string TypeCaliberName { get; set; }
        public string PltFruitxBoxe { get; set; }
        public string RcfID { get; set; }
        public string ItemName { get; set; }
        public string ZonName { get; set; }
        public string CardName { get; set; }
        public decimal PltWeightBoxe { get; set; }
        public string PltMesh { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        //nuevo campo
        public int? PppPrePackingNumber { get; set; }
        //fin de nuevos campos
    }
}
