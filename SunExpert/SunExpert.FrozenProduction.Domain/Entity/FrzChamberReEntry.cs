namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberReEntry
    {
        public int CreID { get; set; }
        public int RepID { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCut { get; set; }
        public int VrtID { get; set; }
        public int CumID { get; set; }
        public int NumberBoxes { get; set; }
        public decimal WeightNetBoxes { get; set; }
        public int TypePacking { get; set; }
        public int TypeCrop { get; set; }
        public byte CreStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public string TraceabilityID { get; set; }
        public int IsObserved { get; set; }
        public int CbdID { get; set; }
        public int TypeObservation { get; set; }
        public string CreObservation { get; set; }
    }
}
