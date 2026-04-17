using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingSAP
    {
        public int UwoOrderProductionID { get; set; }
        public string UwoMaterialListID { get; set; }
        public DateTime PltDate { get; set; }
        public double CntPlaneada { get; set; }
        public double CntPlaneadaStandar { get; set; }
        public string PltID { get; set; }
        public string mWarehouse { get; set; }


        //
        public int OrdID { get; set; }
        public string TypeCultiveName { get; set; }
        public int PltFruitxBoxe { get; set; }
        public int UwoMaterialListNumberBoxes { get; set; }
        public string VrtName { get; set; }
        public string TypeQualityPalletName { get; set; }
        public string TypeCaliberName { get; set; }
        public int RcfID { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<PrfPackingOrderFabricationDetailCE> itemsDetail { get; set; }
    }
}
