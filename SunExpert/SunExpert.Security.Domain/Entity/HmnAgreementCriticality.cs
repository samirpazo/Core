using System;

namespace SunExpert.Security.Domain.Entity
{
    public class HmnAgreementCriticality
    {

        public int AcyID { get; set; }
        public int? AgtID { get; set; }
        public int? NtpID { get; set; }
        public int? PrsID { get; set; }
        public string NumDocument { get; set; }
        public byte? TypeCriticality { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
