using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSubGroupCE
    {
        public int? FsgID { get; set; }
        public int? TypeGroup { get; set; }
        public string FsgName { get; set; }
        public byte? FsgStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string FsgStatusColor { get; set; }
        public string FsgStatusName { get; set; }
    }
}
