using System;

namespace SunExpert.Management.Domain
{
    public class MngAuthorizedExitEquipment
    {
        public int? AtqID { get; set; }
        public int? NtpID { get; set; }
        public int? PstID { get; set; }
        public byte? TypeEquipment { get; set; }
        public byte? TypeBrand { get; set; }
        public byte? TypeModel { get; set; }
        public string NumSeries { get; set; }
        public DateTime? MngBeginDate { get; set; }
        public DateTime? MngEndDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? permanent { get; set; }

    }
}


