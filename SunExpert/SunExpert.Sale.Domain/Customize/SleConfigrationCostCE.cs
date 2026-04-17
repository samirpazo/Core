using System;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleConfigrationCostCE
    {
        public int CfcID { get; set; }
        public byte CfcNotSap { get; set; }
        public string CfcArtCode { get; set; }
        public string CfcArtCodeName { get; set; }
        public string CfcArtName { get; set; }
        public byte? TypeService { get; set; }
        public string TypeServiceName { get; set; }
        public decimal CfcCost { get; set; }
        public byte CfcStatus { get; set; }
        public string CfcStatusName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
