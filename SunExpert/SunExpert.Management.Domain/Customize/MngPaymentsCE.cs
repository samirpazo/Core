using System;

namespace SunExpert.Management.Domain.Customize
{
    public class MngPaymentsCE
    {
        public Byte TypeError { get; set; }
        public string PmtParameter { get; set; }
        public string PmtMessage { get; set; }
        public string PmtTypeInvoice { get; set; }
        public int? DocNum { get; set; }
        public int? TransID { get; set; }
        public string PacthFile { get; set; }
    }
}
