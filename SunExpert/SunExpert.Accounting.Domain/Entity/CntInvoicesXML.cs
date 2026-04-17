using System;
using System.Collections.Generic;

namespace SunExpert.Accounting.Domain.Entity
{
    public class CntInvoicesXML
    {
        public int VxmID { get; set; }
        public string SupCode { get; set; }
        public string SupName { get; set; }
        public string VxmRuc { get; set; }
        public string VxmSerie { get; set; }
        public DateTime VxmIssueDate { get; set; }
        public DateTime VxmDueDate { get; set; }
        public string VxmCurrency { get; set; }
        public string VxmPaymentMethod { get; set; }
        public string VxmCompanyName { get; set; }
        public string VxmRucCompany { get; set; }
        public string VxmLegend { get; set; }
        public decimal? VxmSubTotal { get; set; }
        public decimal? VxmIgv { get; set; }
        public decimal? VxmTotal { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual List<CntInvoicesXMLDetail> Detail { get; set; }
    }
}
