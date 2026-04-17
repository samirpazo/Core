using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentUp
    {
        public int cPaymentID { get; set; }
        public string cNumberInvoice { get; set; }
        public DateTime? cDateInvoice { get; set; }
        public DateTime? cDatePayment { get; set; }
        public int UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }
        public byte cFlag { get; set; }
    }
}
