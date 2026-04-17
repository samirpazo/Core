namespace SunExpert.Security.Domain
{
    public class SecApprovalLevelsCE
    {
        public int AlvID { get; set; }
        public int AccID { get; set; }
        public int PstID { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public byte TypeLevel { get; set; }
        public string TypeLevelText { get; set; }
        public string PstName { get; set; }
        public string AtsStatusName { get; set; }
        public byte? AtsStatus { get; set; }
        public string AtsObservation { get; set; }
        public string AtsAttach1 { get; set; }
    }
}
