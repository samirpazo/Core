using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfReceptionFreshUnloadStop
    {
        public int RfsID { get; set; }
        public int AtaID { get; set; }
        public int RstID { get; set; }
        public DateTime RfsDateBegin { get; set; }
        public DateTime RfsDateEnd { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
