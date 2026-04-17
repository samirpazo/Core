using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingImportPallet
    {
        public int PalID { get; set; }
        public DateTime PalPrepackingDate { get; set; }
        public string PalCustomer { get; set; }
        public string PalShipmentNumber { get; set; }
        public int PalVersion { get; set; }
        public string PalSaleOrderNumber { get; set; }
        public string PalProduct { get; set; }
        public string PalCutType { get; set; }
        public string PalPresentation { get; set; }
        public string PalChangeReason { get; set; }
        public int? CumID { get; set; }
        public int? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public int? TypeCut { get; set; }
        public int? TypePacking { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual List<FrzPackingImportPalletDetail> Detail { get; set; }
    }
}