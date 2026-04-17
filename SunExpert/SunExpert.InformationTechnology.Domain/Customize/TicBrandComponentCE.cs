using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicBrandComponentCE
    {
        public int TbcID { get; set; }
        public byte? TypeComponent { get; set; }
        public string TypeComponentName { get; set; }
        public byte? TypeBrand { get; set; }
        public string TypeBrandName { get; set; }
        public byte SecStatus { get; set; }
        public byte TbcStatus { get; set; }
        public string TbcStatusName { get; set; }
        public string TbcStatusColor { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
