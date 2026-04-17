using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsQuotationSupplier
    {
        public int QtsID { get; set; }
        public int QttID { get; set; }
        public string SupCode { get; set; }
        public string SupName { get; set; }
        public byte? QtsStatus { get; set; }
        public string QtsObservation { get; set; }
        public DateTime? QtsResponseDate { get; set; }
        public int? QtsDeliveryDays { get; set; }
        public decimal? QtsDiscountPercentage { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual LgsQuotation QuotationSupplier { get; set; }
        public virtual List<LgsQuotationDetail> Detail { get; set; }
        public virtual List<LgsQuotationDetailGroup> DetailGroup { get; set; }
    }
}
