using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfTurnStop
    {
        public PrfTurnStop()
        {
            this.SecUpdate = DateTime.Now;
        }
        public int StoID { get; set; }
        public int TrnID { get; set; }
        public DateTime? StoBeginDate { get; set; }
        public DateTime? StoEndDate { get; set; }
        public int RstID { get; set; }
        public byte StoStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
