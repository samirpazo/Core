namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnResponsibleStopDetail
    {
        public int RsdID { get; set; }
        public int CrpID { get; set; }
        public string RsdReason { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual FrzCtnResponsibleStop FrzCtnResponsibleStop { get; set; }
    }
}
