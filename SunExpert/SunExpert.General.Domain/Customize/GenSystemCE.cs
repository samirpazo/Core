using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenSystemCE
    {
        public int SysID { get; set; }
        public string SysCode { get; set; }
        public string SysName { get; set; }
        public int? ZncID { get; set; }
        public byte? SysStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
