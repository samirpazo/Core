using System.Collections.Generic;

namespace Sunexpert.Treasury.Domain.Entity
{
    public class TrsPaymentScheduling
    {
        public int PsgId { get; set; }
        public string PsgDate { get; set; }
        public int PsgAmount { get; set; }
        public string PsgAccount { get; set; }
        public int PsgWeek { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual List<TrsPaymentSchedulingDetail> itemsDetail { get; set; }
    }
}
