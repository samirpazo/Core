using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsQuotationDetailGroup
    {
        public int QdgID { get; set; }
        public int QtsID { get; set; }
        public string ArtCode { get; set; }
        public int? BslID { get; set; }
        public int? CceID { get; set; }
        public string DerDescription { get; set; }
        public int? ReqID { get; set; }
        public int? DerID { get; set; }
        public decimal? DerQuantity { get; set; }
        public decimal? QdtQuantity { get; set; }
        public byte DerNumLine { get; set; }
        public byte? TypeCost { get; set; }
        public byte? TypeMaintenance { get; set; }
        public byte? TypeRequirement { get; set; }
        public string UnitMeasurement { get; set; }
        public decimal? QdgUnitPrice { get; set; }
        public decimal? QdgAmount { get; set; }
        public decimal? QdgDiscountPercentage { get; set; }
        public string QdgObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual LgsQuotationSupplier QuotationGroupSupplier { get; set; }
    }
}
