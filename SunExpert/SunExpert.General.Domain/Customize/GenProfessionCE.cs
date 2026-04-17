using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenProfessionCE
    {
        public int PrnID { get; set; }
        public string PrnDescription { get; set; }
        public byte? PrnStatus { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
