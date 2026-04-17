using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtProvisionalNotes
    {
        public string Code { get; set; }
        public string NumInvoice { get; set; }
        public float Amount { get; set; }
        public string Currency { get; set; }
        public string TypeDocument { get; set; }
        public string NumProvisionalNotes { get; set; }
        public string NumDocument { get; set; }
        public DateTime DateDocument { get; set; }
    }
}
