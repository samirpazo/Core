using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLoss
    {
        public int FplID { get; set; }
        public int TypeCultive { get; set; }
        public int VrtID { get; set; }
        public int TypeCut { get; set; }
        public int CecID { get; set; }
        public int CumID { get; set; }
        public int CbdId { get; set; }
        public decimal WeightLost { get; set; }
        public byte FplStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public int TrnID { get; set; }
        public int FprID { get; set; } //ID de reempaque camara
    }
}
