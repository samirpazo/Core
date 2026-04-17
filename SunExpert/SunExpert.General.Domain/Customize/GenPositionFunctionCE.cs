namespace SunExpert.General.Domain
{
    public class GenPositionFunctionCE
    {
        public int PfnID { get; set; }
        public int PstID { get; set; }
        public int order { get; set; }
        public string PfnDescription { get; set; }
        public byte SecStatus { get; set; }
        public byte? PfnIsPrimary { get; set; }
        public byte? PfnStatus { get; set; }
        public int HasObservation { get; set; }
        public string PfnStatusDescription { get; set; }
    }
}
