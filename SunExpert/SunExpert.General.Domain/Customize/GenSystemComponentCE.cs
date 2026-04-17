using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenSystemComponentCE
    {
        public int ComID { get; set; }
        public string ComCode { get; set; }
        public string ComName { get; set; }
        public int? SysID { get; set; }
        public byte? ComStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
