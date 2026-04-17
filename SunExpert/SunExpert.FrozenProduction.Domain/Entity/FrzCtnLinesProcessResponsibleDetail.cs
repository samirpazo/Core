namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnLinesProcessResponsibleDetail
    {
        public int LprID { get; set; }
        public int ClpID { get; set; }
        public string LprName { get; set; }
        public string LprLastName { get; set; }
        public string LprDocumentNumber { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        //public byte? LprState { get; set; }


        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }


        public virtual FrzCtnLinesProcess FrzCtnLinesProcess { get; set; }
    }
}
