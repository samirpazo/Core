using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsQuotation
    {
        public int QttID { get; set; }
        public string QttDocumentNumber { get; set; }
        public DateTime? QttDateLimit { get; set; }
        public string QttObservation { get; set; }
        public byte? TypeCurrency { get; set; }
        public int? AreID { get; set; }
        public byte? QttStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<LgsQuotationSupplier> Supplier { get; set; }
    }
}
