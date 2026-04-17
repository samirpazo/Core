using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenZoneCompany
    {
        public int ZncID { get; set; }
        public int CceID { get; set; }

        public string ZncCode { get; set; }
        public string ZncName { get; set; }
        public byte ZncStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
