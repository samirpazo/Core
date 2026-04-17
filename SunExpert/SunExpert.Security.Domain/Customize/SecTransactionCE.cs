using System;

namespace SunExpert.Security.Domain.Customize
{
    public class SecTransactionCE
    {
        public int? TrsID { get; set; }
        public string TrsName { get; set; }
        public string TrsComponentName { get; set; }
        public string TrsTableName { get; set; }
        public byte? TrsPropStatus { get; set; }
        public string TrsPropStatusName { get; set; }
        public string TrsColorAlert { get; set; }

        public string TrsAbbrAlert { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public int? PstID { get; set; }

    }
}
