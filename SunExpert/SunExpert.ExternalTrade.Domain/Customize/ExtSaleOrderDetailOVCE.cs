using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtSaleOrderDetailOVCE
    {
        public string ItemCode { get; set; }
        public string SubCatNum { get; set; }
        public string Dscription { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price {  get; set; }
        public decimal? DiscPrcnt { get; set; }
        public string TaxCode { get; set; }
        public decimal? VatPrcnt { get; set; }
        public string UomCode { get; set; }
        public decimal? TotalFrgn { get; set; }
        public string U_SYP_FEDA { get; set; }
    }
}
