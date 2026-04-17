using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnLinesProcessResponsibleDetailCE
    {
        public int? LprID { get; set; }
        public int ClpID { get; set; }
        public string LprName { get; set; }
        public string LprLastName { get; set; }
        public string LprDocumentNumber { get; set; }
        public int? NtpID { get; set; }
        public int? PrsID { get; set; }
        public byte? LprState { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
