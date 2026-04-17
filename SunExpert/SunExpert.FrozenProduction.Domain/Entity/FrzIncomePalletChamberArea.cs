namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzIncomePalletChamberArea
    {
        public int PacID { get; set; }
        public int PapID { get; set; }
        public int CumID { get; set; }
        public int NumberBoxes { get; set; }
        public int PlpID { get; set; }
        public int TypePacking { get; set; }
        public decimal WeightNetBoxes { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        /* public int UsrUpdateID { get; set; }*/
        public int UsrUpdateID { get; set; }
    }
}
