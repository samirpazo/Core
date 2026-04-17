using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzExportPallet
    {
        public int ExpID { get; set; }
        public string UwoOrderProductionID { get; set; }
        public string UwoLinePackingID { get; set; }
        public string UfdProductionCenter { get; set; }
        public int UfdProductionCenterID { get; set; }
        public string UwoMaterialListID { get; set; }
        public int UwoMaterialListNumberBoxes { get; set; }
        public string UwoCustomerID { get; set; }
        public int OrdID { get; set; }
        public decimal ExpWeightNet { get; set; }
        public decimal ExpGrossWeight { get; set; }
        public decimal ExpDestareWeight { get; set; }
        public DateTime ExpDate { get; set; }
        public DateTime ExpDateSAP { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public int FagIDRepresentative { get; set; }
        public int RcfIDRepresentative { get; set; }
        public byte TypePresentationBox { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }


        public virtual List<FrzExportPalletDetail> FrzExportPalletDetails { get; set; }
    }
}
