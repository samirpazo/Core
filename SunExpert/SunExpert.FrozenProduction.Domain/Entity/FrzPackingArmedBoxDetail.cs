namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingArmedBoxDetail
    {
        public int PxdID { get; set; }
        public int PaxID { get; set; }
        public int PssID { get; set; }
        public int bagutilizadas { get; set; }
        public string TraceabilityID { get; set; }
        public FrzPackingArmedBox armedBox { get; set; }
        public decimal BagWeight { get; set; }
        public int BoxBag { get; set; }
        public int TypePacking { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int PklByp { get; set; }
        public int typeArmed { get; set; }
        public int VrtID { get; set; }
        public int isRepacking { get; set; }
        public int CumID { get; set; }
        public int TypeCut { get; set; }
        public int CecID { get; set; }
        public string RcfIDs { get; set; }
        public string Observation { get; set; }
        public int TypeVariant { get; set; }
        public int TypeProduction { get; set; }
        public int StateFinal { get; set; }
        public int PipID { get; set; }
        public int SecStatus { get; set; }
        public int PxdStatus { get; set; }
        public int typeLine { get; set; }
        public int CbdID { get; set; }
        public int FprID { get; set; }
        public int TypeObservation { get; set; }
        public byte ReturnBox { get; set; }
        public int TypePeriod { get; set; }//Cuando es un reempaque le asignamos una hora de periodo
        public int TypeGroup { get; set; }
        public int TypeSubGroup { get; set; }
    }
}
