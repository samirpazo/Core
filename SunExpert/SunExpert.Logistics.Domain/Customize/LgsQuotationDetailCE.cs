using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsQuotationDetailCE
    {
        public int QdtID { get; set; }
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
        public decimal? QdtUnitPrice { get; set; }
        public decimal? QdtAmount { get; set; }
        public decimal? QdtDiscountPercentage { get; set; }
        public string QdtObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string CceName { get; set; }
        public string BslName { get; set; }
    }
}
