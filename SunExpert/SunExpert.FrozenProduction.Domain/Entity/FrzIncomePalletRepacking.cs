namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzIncomePalletRepacking
    {
        public int FprID { get; set; }
        public int PapID { get; set; }
        public int CumID { get; set; }
        public int NumberBoxes { get; set; }
        public int TypePacking { get; set; }
        public decimal WeightNetBoxes { get; set; }
        public byte FprStatus { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        /* public int UsrUpdateID { get; set; }*/
        public int UsrUpdateID { get; set; }
    }
}
