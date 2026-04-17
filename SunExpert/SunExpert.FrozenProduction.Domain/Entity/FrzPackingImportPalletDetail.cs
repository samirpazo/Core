using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingImportPalletDetail
    {
        public int DerID { get; set; }
        public int PalID { get; set; }
        public int DerPalletNumber { get; set; }
        public string DerCode { get; set; }
        public string DerSupplierID { get; set; }
        public string DerTraceabilityCode { get; set; }
        public int? DerBoxQuantity { get; set; }
        public decimal? DerWeightKg { get; set; }
        public string DerCustomerLot { get; set; }
        public DateTime? DerExpirationDate { get; set; }
        public DateTime? DerProductionDate { get; set; }
        public string DerCLP { get; set; }
        public string DerProductDescription { get; set; }
        public string DerShipmentPalletNumber { get; set; }
        public string DerObservations { get; set; }
        public string DerAux1 { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual FrzPackingImportPallet Pallet { get; set; }
    }
}